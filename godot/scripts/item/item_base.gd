## ItemBase - アイテムの基本制御をするベースクラス
## Box Colliderを使用する。派生させてアイテムを表現する。
class_name ItemBase
extends Area3D


func _ready() -> void:
	body_entered.connect(_on_body_entered)


## 当たり判定処理（派生先でオーバーライド）
func _on_body_entered(_body: Node3D) -> void:
	pass
