## Player - プレイヤーの挙動を統括する
## IHitTargetを実装する。InputSystemで操作を管理する。
class_name Player
extends CharacterBody3D

## 移動できるかどうか
@export var _can_move: bool = true

## 生成者ID
@export var _generator_id: int = 1

## 最大HP
@export var _max_hit_point: int = 100

## 移動アニメーションの速度（この秒数でアニメーションが完結する）
@export var _move_speed: float = 0.3

## 移動インターバル
@export var _move_interval: float = 0.2

## スキルリスト（4つ設定可能）
## Z=skill_01, X=skill_02, C=skill_03, V=skill_04
@export var _skill_list: Array[SkillBase] = []

## 現在HP
var _hit_point: int = 0

## 移動中フラグ（移動中は無敵）
var _is_moving: bool = false

## 行動制限タイマー
var _action_timer: float = 0.0

## 移動インターバルタイマー
var _move_interval_timer: float = 0.0

## 入力キュー
var _input_queue: Array[Callable] = []

## ステージ参照
var _stage_creator: StageCreator = null

## ポーズ状態
var _is_paused: bool = false

## 追加の移動インターバル（沼地効果など）
var _extra_move_interval: float = 0.0


func _ready() -> void:
	_hit_point = _max_hit_point
	# スキルリストが4つ未満の場合はnullで埋める
	while _skill_list.size() < 4:
		_skill_list.append(null)


func _process(delta: float) -> void:
	if _is_paused:
		return

	# タイマー更新
	if _action_timer > 0.0:
		_action_timer -= delta
	if _move_interval_timer > 0.0:
		_move_interval_timer -= delta

	# スキルのクールタイム更新
	for skill in _skill_list:
		if skill != null:
			skill.update_cool_time(delta)

	# 入力キュー処理
	if _action_timer <= 0.0 and not _is_moving and _input_queue.size() > 0:
		var queued_action: Callable = _input_queue.pop_front()
		queued_action.call()
		return

	# 入力処理
	_handle_input()


func _handle_input() -> void:
	# 移動入力（移動中でも受付、連続移動可能）
	var move_dir := Vector3.ZERO
	if Input.is_action_pressed("move_right"):
		move_dir = Vector3(1, 0, 0)
	elif Input.is_action_pressed("move_left"):
		move_dir = Vector3(-1, 0, 0)
	elif Input.is_action_pressed("move_up"):
		move_dir = Vector3(0, 0, -1)
	elif Input.is_action_pressed("move_down"):
		move_dir = Vector3(0, 0, 1)

	if move_dir != Vector3.ZERO and _can_move:
		if _move_interval_timer <= 0.0 and _action_timer <= 0.0 and not _is_moving:
			_move(move_dir)
		elif _is_moving or _action_timer > 0.0:
			# アクション中なら入力をキューに積む
			var dir := move_dir
			_input_queue = []  # 最新の入力のみ保持
			_input_queue.append(func(): _move(dir))

	# スキル入力
	for i in range(4):
		var action_name := "skill_%02d" % (i + 1)
		if Input.is_action_just_pressed(action_name):
			if _action_timer <= 0.0 and not _is_moving:
				_execute_skill(i)
			else:
				var skill_id := i
				_input_queue = []
				_input_queue.append(func(): _execute_skill(skill_id))


## Move: 移動処理
func _move(direction: Vector3) -> void:
	if not _can_move:
		return

	# ステージ範囲チェック
	if _stage_creator != null:
		var target_pos := global_position + direction
		var stage_size: Vector2i = _stage_creator.get_stage_size()
		if target_pos.x < 0 or target_pos.x >= stage_size.x or \
		   target_pos.z < 0 or target_pos.z >= stage_size.y:
			return

		# 移動先のセルが移動可能かチェック
		var ground := _stage_creator.get_ground_at(target_pos)
		if ground != null and not ground.is_movable():
			return

	# 向きを移動方向に合わせる
	look_at(global_position + direction, Vector3.UP)

	# ダイスのように回転しながら1セル分移動
	_is_moving = true
	var start_pos := global_position
	var end_pos := start_pos + direction

	var tween := create_tween()
	tween.set_parallel(true)
	tween.tween_property(self, "global_position", end_pos, _move_speed)

	# ダイス回転（1回の移動で1回転）
	var rotation_axis := direction.cross(Vector3.UP).normalized()
	if rotation_axis.length() < 0.01:
		rotation_axis = Vector3(1, 0, 0)
	var start_basis := global_transform.basis
	tween.tween_method(
		func(t: float):
			var angle := t * TAU  # 1回転 = 2π
			global_transform.basis = start_basis.rotated(rotation_axis, -angle),
		0.0, 1.0, _move_speed
	)

	tween.set_parallel(false)
	tween.tween_callback(func():
		_is_moving = false
		_move_interval_timer = _move_interval + _extra_move_interval
		_extra_move_interval = 0.0

		# 移動後のセルの情報を取得し、地形効果を適用
		if _stage_creator != null:
			var ground := _stage_creator.get_ground_at(global_position)
			if ground != null:
				ground.apply_effect(self)
	)


## Skill: スキル処理
func _execute_skill(skill_id: int) -> void:
	if skill_id < 0 or skill_id >= _skill_list.size():
		return

	var skill: SkillBase = _skill_list[skill_id]
	if skill == null:
		return

	if not skill.check_execute():
		return

	skill.execute(self)
	_action_timer = skill.next_action_interval()
	skill.start_cooldown()


# --- IHitTarget 実装 ---

## ダメージ処理。移動中は無敵でfalseを返す。
func damage(amount: int) -> bool:
	if _is_moving:
		return false

	_hit_point -= amount
	# 負の値のダメージ（回復）でMaxHitPointを超えない
	if _hit_point > _max_hit_point:
		_hit_point = _max_hit_point
	if _hit_point < 0:
		_hit_point = 0
	return true


## 生成者IDを返す
func get_generator_id() -> int:
	return _generator_id


## 最大HitPointを返す
func get_max_hit_point() -> int:
	return _max_hit_point


## 現在HitPointを返す
func get_hit_point() -> int:
	return _hit_point


## 頭の位置を返す
func get_head_pos() -> Vector3:
	return global_position + Vector3(0, 1.2, 0)


## 死亡判定。hitPointが0以下の場合trueを返す。
func check_dead() -> bool:
	return _hit_point <= 0


## 沼地効果：追加の移動インターバルを設定する
func set_extra_move_interval(time: float) -> void:
	_extra_move_interval = time


## ステージ参照を設定する
func set_stage_creator(stage: StageCreator) -> void:
	_stage_creator = stage


## ポーズ状態を設定する
func set_paused(paused: bool) -> void:
	_is_paused = paused
