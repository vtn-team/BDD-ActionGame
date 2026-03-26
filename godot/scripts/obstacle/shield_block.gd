## ShieldBlock - ステージ上に置かれる弾が当たる障害物
## IHitTargetを実装する。ShieldFieldによって配置される。
class_name ShieldBlock
extends StaticBody3D

## シールドのHP
@export var _hit_point: int = 5

## 生成者ID（障害物なので0固定）
var _generator_id: int = 0


# --- IHitTarget 実装 ---

## ダメージ処理
func damage(amount: int) -> bool:
	_hit_point -= amount
	if _hit_point < 0:
		_hit_point = 0
	if check_dead():
		queue_free()
	return true


## 生成者IDを返す
func get_generator_id() -> int:
	return _generator_id


## 最大HitPointを返す
func get_max_hit_point() -> int:
	return 5


## 現在HitPointを返す
func get_hit_point() -> int:
	return _hit_point


## 頭の位置を返す
func get_head_pos() -> Vector3:
	return global_position + Vector3(0, 0.5, 0)


## 死亡判定。hitPointが0以下の場合trueを返す。
func check_dead() -> bool:
	return _hit_point <= 0
