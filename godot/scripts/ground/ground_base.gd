## GroundBase - 地面の行動制御をするベースクラス
## 派生先で具体的な地形効果を実装する。
class_name GroundBase
extends Node3D


## 地形効果を適用する（派生先でオーバーライド）
func apply_effect(_player: Node3D) -> void:
	pass


## この地面が移動可能かどうか
func is_movable() -> bool:
	return true
