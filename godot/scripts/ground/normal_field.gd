## NormalField - 通常地面クラス
## 特に何もしない。
class_name NormalField
extends GroundBase


## 地形効果：特に何もしない
func apply_effect(_player: Node3D) -> void:
	pass


## 移動可能
func is_movable() -> bool:
	return true
