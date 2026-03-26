## HeartItem - 体力回復アイテム
## ItemBaseを継承。プレイヤーとの接触で回復する。
class_name HeartItem
extends ItemBase

## 回復力
@export var _heal_amount: int = 30


## プレイヤーとの当たり判定処理
func _on_body_entered(body: Node3D) -> void:
	# タグがPlayerでIHitTargetがあるかを確認
	if body is Player and body.has_method("damage"):
		_heal(body)
		queue_free()


## 対象にマイナスダメージ（回復）を渡す
func _heal(target: Node3D) -> void:
	# ダメージがマイナスなので回復という扱いになる
	target.damage(-_heal_amount)
