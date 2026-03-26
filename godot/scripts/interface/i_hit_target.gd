## IHitTarget インターフェース
## Bulletの当たり判定を持つオブジェクトが実装するインターフェース。
## GDScriptにはインターフェースがないため、クラスとして定義し、
## 実装クラスはこのクラスを継承するか、同名メソッドをダックタイピングで実装する。
class_name IHitTarget
extends RefCounted


## ダメージ処理。攻撃が通ったらtrue、通らなかったらfalseを返す。
func damage(_amount: int) -> bool:
	push_error("IHitTarget.damage() must be overridden")
	return false


## 生成者IDを返す
func get_generator_id() -> int:
	push_error("IHitTarget.get_generator_id() must be overridden")
	return -1


## 最大HitPointを返す（読み取り専用）
func get_max_hit_point() -> int:
	push_error("IHitTarget.get_max_hit_point() must be overridden")
	return 0


## 現在HitPointを返す（読み取り専用）
func get_hit_point() -> int:
	push_error("IHitTarget.get_hit_point() must be overridden")
	return 0


## 頭の位置に該当するVector3の位置を返す
func get_head_pos() -> Vector3:
	push_error("IHitTarget.get_head_pos() must be overridden")
	return Vector3.ZERO
