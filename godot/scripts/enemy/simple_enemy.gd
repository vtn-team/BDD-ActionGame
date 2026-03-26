## SimpleEnemy - 一定間隔で攻撃する敵
class_name SimpleEnemy
extends EnemyBase

## 攻撃までの秒数
@export var _attack_interval: float = 2.0

## 実行するスキル
@export var _skill: SkillBase

## 攻撃タイマー
var _attack_timer: float = 0.0


func _ready() -> void:
	super._ready()
	_attack_timer = _attack_interval
	add_to_group("enemy")


func _process(delta: float) -> void:
	if check_dead():
		return

	# スキルのクールタイム更新
	if _skill != null:
		_skill.update_cool_time(delta)

	# attackInterval秒数待つ
	_attack_timer -= delta
	if _attack_timer <= 0.0:
		# スキルを実行する
		if _skill != null and _skill.check_execute():
			_skill.execute(self)
			_skill.start_cooldown()
		_attack_timer = _attack_interval
