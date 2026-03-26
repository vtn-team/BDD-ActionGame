## EnemyBase - 敵の行動制御をするベースクラス
## IHitTargetを実装する。派生させてエネミーを表現する。
class_name EnemyBase
extends CharacterBody3D

## 最大HP
@export var _max_hit_point: int = 100

## 生成者ID
@export var _generator_id: int = 0

## 現在HP。_readyでmax_hit_pointが代入される。
var _hit_point: int = 0


func _ready() -> void:
	_hit_point = _max_hit_point


# --- IHitTarget 実装 ---

## ダメージ処理
func damage(amount: int) -> bool:
	_hit_point -= amount
	if _hit_point < 0:
		_hit_point = 0
	return true


## 生成者IDを返す
func get_generator_id() -> int:
	return _generator_id


## 最大HitPointを返す
func get_max_hit_point() -> int:
	return _max_hit_point


## 現在HitPointを返す
func get_hit_point() -> int:
	return _hit_point


## 頭の位置を返す
func get_head_pos() -> Vector3:
	return global_position + Vector3(0, 1.2, 0)


## 死亡判定。hitPointが0以下の場合trueを返す。
func check_dead() -> bool:
	return _hit_point <= 0
