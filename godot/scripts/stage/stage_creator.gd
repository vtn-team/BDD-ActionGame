## StageCreator - ステージの生成を行う
## Wave Function Collapseによりステージを生成する。
class_name StageCreator
extends Node3D

## 敵の方向ENUM
enum EnemyDir {
	RANDOM,
	PLAYER,
	LEFT,
	UP,
	DOWN,
	RIGHT,
}

## 敵生成構造体
@export var _stage_width: int = 8
@export var _stage_height: int = 8

## セルのPrefabリスト（セルIDのENUM順に指定）
@export var _cell_prefab_list: Array[PackedScene] = []

## プレイヤー位置
@export var _player_pos: Vector2i = Vector2i(0, 0)

## 敵生成データ
@export var _enemy_list: Array[Resource] = []

## アイテム生成データ
@export var _item_list: Array[Resource] = []

## セル生成ルール
@export var _cell_rule_list: Array[Resource] = []

## プレイヤーの参照
var _player_ref: Player = null

## 生成されたグラウンドの2D配列
var _ground_map: Array = []

## 生成されたセルIDの2D配列
var _cell_map: Array = []


func _ready() -> void:
	add_to_group("stage_creator")
	_generate_stage()

	# アイテム配置
	_place_items()

	# プレイヤー参照設定
	_player_ref = get_tree().get_first_node_in_group("player") as Player
	if _player_ref != null:
		_player_ref.set_stage_creator(self)


## ステージの幅と高さを返す
func get_stage_size() -> Vector2i:
	return Vector2i(_stage_width, _stage_height)


## 指定位置のGroundを取得する
func get_ground_at(world_pos: Vector3) -> GroundBase:
	var x := int(round(world_pos.x))
	var z := int(round(world_pos.z))
	if x < 0 or x >= _stage_width or z < 0 or z >= _stage_height:
		return null
	if _ground_map.size() <= z or _ground_map[z].size() <= x:
		return null
	return _ground_map[z][x] as GroundBase


## ステージ生成（Wave Function Collapse）
func _generate_stage() -> void:
	var max_retries := 3

	for attempt in range(max_retries):
		var success := _try_generate()
		if success:
			return

		# 失敗した場合はクリアして再試行
		_clear_stage()
		push_warning("Stage generation failed, retrying... (%d/%d)" % [attempt + 1, max_retries])

	push_error("Stage generation failed after %d retries" % max_retries)


func _try_generate() -> bool:
	# セルマップ初期化
	_cell_map = []
	_ground_map = []
	for z in range(_stage_height):
		var cell_row: Array[int] = []
		var ground_row: Array = []
		for x in range(_stage_width):
			cell_row.append(0)
			ground_row.append(null)
		_cell_map.append(cell_row)
		_ground_map.append(ground_row)

	# WFCによるセル配置
	if not _wave_function_collapse():
		return false

	# セルIDに基づいてグラウンドを生成
	for z in range(_stage_height):
		for x in range(_stage_width):
			var cell_id: int = _cell_map[z][x]
			if cell_id > 0 and cell_id < _cell_prefab_list.size():
				var prefab: PackedScene = _cell_prefab_list[cell_id]
				if prefab != null:
					var ground: Node3D = prefab.instantiate()
					ground.global_position = Vector3(x, 0, z)
					add_child(ground)
					_ground_map[z][x] = ground
			elif cell_id == 0 or _cell_prefab_list.size() == 0:
				# デフォルトでNormalFieldを配置（Prefabリストが空の場合）
				var ground := NormalField.new()
				var mesh := MeshInstance3D.new()
				mesh.mesh = BoxMesh.new()
				mesh.mesh.size = Vector3(1, 0.1, 1)
				ground.add_child(mesh)
				ground.global_position = Vector3(x, 0, z)
				add_child(ground)
				_ground_map[z][x] = ground

	return true


## WFCアルゴリズム
func _wave_function_collapse() -> bool:
	# 各セルの候補リスト
	var candidates: Array = []
	for z in range(_stage_height):
		var row: Array = []
		for x in range(_stage_width):
			row.append([CellList.Type.NORMAL_FIELD, CellList.Type.SHIELD_BLOCK, CellList.Type.SWAMP])
		candidates.append(row)

	# プレイヤー位置は必ず通常地面
	if _player_pos.x >= 0 and _player_pos.x < _stage_width and \
	   _player_pos.y >= 0 and _player_pos.y < _stage_height:
		candidates[_player_pos.y][_player_pos.x] = [CellList.Type.NORMAL_FIELD]
		_cell_map[_player_pos.y][_player_pos.x] = CellList.Type.NORMAL_FIELD

	# セル生成ルールの必要数を集計
	var required_counts: Dictionary = {}
	for rule in _cell_rule_list:
		if rule != null and rule.has_method("get_cell_id") and rule.has_method("get_need_num"):
			required_counts[rule.get_cell_id()] = rule.get_need_num()

	# WFCメインループ
	var max_iterations := _stage_width * _stage_height * 10
	for _iter in range(max_iterations):
		# 未確定セルのうちエントロピーが最小のものを選ぶ
		var min_entropy := 999
		var min_pos := Vector2i(-1, -1)

		for z in range(_stage_height):
			for x in range(_stage_width):
				if _cell_map[z][x] != 0:
					continue
				var entropy: int = candidates[z][x].size()
				if entropy < min_entropy and entropy > 0:
					min_entropy = entropy
					min_pos = Vector2i(x, z)

		# 全て確定済み
		if min_pos == Vector2i(-1, -1):
			break

		# 候補がない場合は失敗
		if min_entropy <= 0:
			return false

		# ランダムに候補を選択
		var cell_candidates: Array = candidates[min_pos.y][min_pos.x]
		var chosen: int = cell_candidates[randi() % cell_candidates.size()]
		_cell_map[min_pos.y][min_pos.x] = chosen

		# 隣接セルの候補を制約に基づいて更新
		_propagate(min_pos, candidates)

	# 必要数チェック
	for cell_id in required_counts:
		var count := 0
		for z in range(_stage_height):
			for x in range(_stage_width):
				if _cell_map[z][x] == cell_id:
					count += 1
		if count < required_counts[cell_id]:
			return false

	return true


## 制約伝播
func _propagate(pos: Vector2i, candidates: Array) -> void:
	var neighbors := [
		Vector2i(pos.x - 1, pos.y),
		Vector2i(pos.x + 1, pos.y),
		Vector2i(pos.x, pos.y - 1),
		Vector2i(pos.x, pos.y + 1),
	]

	var current_cell: int = _cell_map[pos.y][pos.x]

	for neighbor in neighbors:
		if neighbor.x < 0 or neighbor.x >= _stage_width or \
		   neighbor.y < 0 or neighbor.y >= _stage_height:
			continue
		if _cell_map[neighbor.y][neighbor.x] != 0:
			continue

		# 隣接ルールに基づいてフィルタリング
		var valid: Array = []
		for candidate in candidates[neighbor.y][neighbor.x]:
			if _is_adjacent_valid(current_cell, candidate):
				valid.append(candidate)

		candidates[neighbor.y][neighbor.x] = valid


## 隣接ルールの検証
## - 通常地面(1): 全てのセルと隣接可能
## - シールドブロック(2): 通常地面のみと隣接可能
## - 沼地(3): 通常地面、沼地と隣接可能
func _is_adjacent_valid(cell_a: int, cell_b: int) -> bool:
	match cell_a:
		CellList.Type.NORMAL_FIELD:
			return true  # 全てと隣接可能
		CellList.Type.SHIELD_BLOCK:
			return cell_b == CellList.Type.NORMAL_FIELD
		CellList.Type.SWAMP:
			return cell_b == CellList.Type.NORMAL_FIELD or cell_b == CellList.Type.SWAMP
	return false


## ステージクリア
func _clear_stage() -> void:
	for child in get_children():
		child.queue_free()
	_ground_map.clear()
	_cell_map.clear()


## アイテム配置
func _place_items() -> void:
	for item_data in _item_list:
		if item_data == null:
			continue
		if not item_data.has_method("get_prefab"):
			continue

		var prefab: PackedScene = item_data.get_prefab()
		if prefab == null:
			continue

		# 敵がいない通常セルにのみ配置
		var valid_positions := _get_valid_item_positions()
		if valid_positions.size() == 0:
			continue

		var pos: Vector2i = valid_positions[randi() % valid_positions.size()]
		var item: Node3D = prefab.instantiate()
		item.global_position = Vector3(pos.x, 0.5, pos.y)
		add_child(item)


## アイテム配置可能な位置を取得
func _get_valid_item_positions() -> Array[Vector2i]:
	var positions: Array[Vector2i] = []
	for z in range(_stage_height):
		for x in range(_stage_width):
			if _cell_map[z][x] == CellList.Type.NORMAL_FIELD:
				# プレイヤー位置は除外
				if Vector2i(x, z) == _player_pos:
					continue
				positions.append(Vector2i(x, z))
	return positions
