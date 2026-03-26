## Swamp - 沼地クラス
## プレイヤー移動時にプレイヤーに行動阻害を与える。
class_name Swamp
extends GroundBase

## 沼地移動時に動けなくなる時間
@export var _inhibition_time: float = 2.0


## 移動可能
func is_movable() -> bool:
	return true


## 地形効果：プレイヤーの移動インターバルを+inhibitionTime秒する
func apply_effect(player: Node3D) -> void:
	if player.has_method("set_extra_move_interval"):
		player.set_extra_move_interval(_inhibition_time)
