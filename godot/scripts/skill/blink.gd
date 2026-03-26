## Blink - 前方3マスに瞬間移動するスキル
class_name Blink
extends SkillBase

## 移動距離（マス数）
@export var _blink_distance: int = 3

func _init() -> void:
	_action_interval = 0.3
	_cool_time = 6.0


## スキルを実行する
func execute(executor: Node3D) -> void:
	var forward := -executor.global_transform.basis.z.normalized()
	# 整数方向に丸める
	forward = Vector3(roundf(forward.x), 0, roundf(forward.z)).normalized()

	var best_pos := executor.global_position

	# 段階的にチェック（1マス目→2マス目→3マス目）
	for i in range(1, _blink_distance + 1):
		var check_pos := executor.global_position + forward * float(i)

		# ステージ境界チェック
		var stage_creator: StageCreator = null
		if executor.has_method("set_stage_creator"):
			stage_creator = executor._stage_creator

		if stage_creator != null:
			var stage_size: Vector2i = stage_creator.get_stage_size()
			if check_pos.x < 0 or check_pos.x >= stage_size.x or \
			   check_pos.z < 0 or check_pos.z >= stage_size.y:
				break

		# 障害物チェック（物理空間のオーバーラップ）
		var space_state := executor.get_world_3d().direct_space_state
		var query := PhysicsShapeQueryParameters3D.new()
		var shape := SphereShape3D.new()
		shape.radius = 0.3
		query.shape = shape
		query.transform = Transform3D(Basis.IDENTITY, check_pos + Vector3(0, 0.5, 0))
		query.exclude = [executor.get_rid()]

		var results := space_state.intersect_shape(query)
		var blocked := false
		for result in results:
			var collider := result["collider"] as Node3D
			if collider is EnemyBase or collider is Player or collider.get_script() and collider.get_script().get_global_name() == "ShieldBlock":
				blocked = true
				break

		if blocked:
			break

		best_pos = check_pos

	# 瞬間移動実行
	executor.global_position = best_pos

	# 移動後の地形効果適用
	if executor.has_method("set_stage_creator") and executor._stage_creator != null:
		var ground := executor._stage_creator.get_ground_at(best_pos)
		if ground != null:
			ground.apply_effect(executor)
