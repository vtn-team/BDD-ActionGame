## Bullet - 直線状に移動する弾
class_name Bullet
extends Area3D

## 攻撃力
var _attack_power: int = 0

## 移動速度（speed秒で1セル進む）
var _speed: float = 0.5

## 生成者ID
var _generator_id: int = 0

## 移動方向ベクトル
var _direction: Vector3 = Vector3.ZERO

## ステージ参照（範囲外判定用）
var _stage_creator: StageCreator = null


## Builder関数：弾を生成する
static func builder(
	attack_power: int,
	speed: float,
	generator_id: int,
	origin_pos: Vector3,
	direction: Vector3,
	tree: SceneTree
) -> Bullet:
	var bullet_scene: PackedScene = load("res://scenes/bullet.tscn")
	if bullet_scene == null:
		push_error("Bullet scene not found at res://scenes/bullet.tscn")
		return null

	var bullet: Bullet = bullet_scene.instantiate() as Bullet
	bullet._attack_power = attack_power
	bullet._speed = speed
	bullet._generator_id = generator_id
	bullet._direction = direction.normalized()

	# 射出元のpositionから、移動方向のベクトル方向1マス先にInstantiate
	bullet.global_position = origin_pos + direction.normalized()

	# rotationを進行方向に向くように修正
	bullet.look_at_from_position(bullet.global_position, bullet.global_position + direction, Vector3.UP)

	tree.current_scene.add_child(bullet)
	return bullet


func _ready() -> void:
	body_entered.connect(_on_body_entered)
	area_entered.connect(_on_area_entered)

	# StageCreator参照を探す
	var creators := get_tree().get_nodes_in_group("stage_creator")
	if creators.size() > 0:
		_stage_creator = creators[0] as StageCreator


func _process(delta: float) -> void:
	# speed秒で1セル分進む
	var move_amount := (1.0 / _speed) * delta if _speed > 0.0 else 0.0
	global_position += _direction * move_amount

	# ステージ外に出たら自分自身を消す
	if _stage_creator != null:
		var stage_size: Vector2i = _stage_creator.get_stage_size()
		if global_position.x < -1.0 or global_position.x > stage_size.x + 1.0 or \
		   global_position.z < -1.0 or global_position.z > stage_size.y + 1.0:
			queue_free()
	else:
		# StageCreatorがない場合は一定距離で消す
		if global_position.length() > 50.0:
			queue_free()


## 当たり判定処理（IHitTargetを持つオブジェクトとの衝突）
func _on_body_entered(body: Node3D) -> void:
	# IHitTargetのメソッドを持つか確認（ダックタイピング）
	if not body.has_method("damage") or not body.has_method("get_generator_id"):
		return

	# 生成者IDと異なるIDを持つオブジェクトに当たった場合
	var target_id: int = body.get_generator_id()
	if target_id != _generator_id:
		body.damage(_attack_power)
		queue_free()


## 弾同士の衝突処理
func _on_area_entered(area: Node) -> void:
	if area is Bullet:
		var other_bullet: Bullet = area as Bullet
		# 生成者IDが同じ弾同士は衝突しない（味方の弾は通り抜ける）
		if other_bullet._generator_id == _generator_id:
			return
		# 生成者IDが異なる弾同士のみ衝突して消滅する
		other_bullet.queue_free()
		queue_free()
