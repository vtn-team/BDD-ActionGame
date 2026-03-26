## ShieldField - シールドクラス
## Start時に自分の位置のy=0.5にShieldBlockを生成する。
class_name ShieldField
extends GroundBase


func _ready() -> void:
	# ShieldBlockを生成する
	var shield_scene: PackedScene = load("res://scenes/shield_block.tscn")
	if shield_scene != null:
		var shield: Node3D = shield_scene.instantiate()
		shield.global_position = Vector3(global_position.x, 0.5, global_position.z)
		get_parent().add_child(shield)


## プレイヤーはこのセルに移動できない
func is_movable() -> bool:
	return false


## 地形効果：特になし（移動不可なので到達しない）
func apply_effect(_player: Node3D) -> void:
	pass
