## ShootBullet - シンプルに直線状に進む弾を射出するスキル
class_name ShootBullet
extends SkillBase

## 攻撃力
@export var _attack_power: int = 10

## 弾の速度（speed秒で1セル進む）
@export var _bullet_speed: float = 0.5

func _init() -> void:
	_action_interval = 0.5
	_cool_time = 1.0


## スキルを実行する
func execute(executor: Node3D) -> void:
	Bullet.builder(
		_attack_power,
		_bullet_speed,
		executor.get_generator_id(),
		executor.global_position,
		-executor.global_transform.basis.z.normalized(),
		executor.get_tree()
	)
