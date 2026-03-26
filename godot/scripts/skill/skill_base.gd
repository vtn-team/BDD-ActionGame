## SkillBase - スキルの基本制御をするベースクラス
## Pure Class（Node継承なし）。派生させてスキルを表現する。
class_name SkillBase
extends Resource

## 次の行動までの行動制限時間
@export var _action_interval: float = 0.5

## スキル再使用までのクールタイム
@export var _cool_time: float = 1.0

## クールタイムのカウント変数
var _cool_time_timer: float = 0.0


## 行動制限時間を返す
func next_action_interval() -> float:
	return _action_interval


## クールタイム中の場合、再使用までの時間を返す
func cool_time() -> float:
	return _cool_time_timer


## クールタイムを更新する（毎フレーム呼び出す）
func update_cool_time(delta: float) -> void:
	if _cool_time_timer > 0.0:
		_cool_time_timer -= delta
		if _cool_time_timer < 0.0:
			_cool_time_timer = 0.0


## スキルが実行可能かを確認する
func check_execute() -> bool:
	return _cool_time_timer <= 0.0


## スキルを実行する。処理するNodeを引数に渡す。
func execute(_executor: Node3D) -> void:
	push_error("SkillBase.execute() must be overridden")


## クールタイムを開始する
func start_cooldown() -> void:
	_cool_time_timer = _cool_time
