## ThreeLineShoot - 3列直線状に進む弾を射出するスキル
class_name ThreeLineShoot
extends SkillBase

## 攻撃力
@export var _attack_power: int = 10

## 弾の速度（speed秒で1セル進む）
@export var _bullet_speed: float = 0.5

func _init() -> void:
	_action_interval = 1.0
	_cool_time = 5.0


## スキルを実行する
func execute(executor: Node3D) -> void:
	var forward := -executor.global_transform.basis.z.normalized()
	var pos := executor.global_position
	var gen_id: int = executor.get_generator_id()
	var tree: SceneTree = executor.get_tree()

	# スキル発動者の位置から射出
	Bullet.builder(_attack_power, _bullet_speed, gen_id, pos, forward, tree)

	# ひとつ上（Z-方向 = Godotの座標系でX+方向の横）から射出
	# 上下は横方向（X軸）で表現
	Bullet.builder(_attack_power, _bullet_speed, gen_id, pos + Vector3(0, 0, -1), forward, tree)

	# ひとつ下から射出
	Bullet.builder(_attack_power, _bullet_speed, gen_id, pos + Vector3(0, 0, 1), forward, tree)
