using Godot;

/// <summary>
/// Blink - 前方3マスに瞬間移動するスキル
/// </summary>
[GlobalClass]
public partial class Blink : SkillBase
{
    /// <summary>移動距離（マス数）</summary>
    [Export] private int _blinkDistance = 3;

    public Blink()
    {
        SetActionInterval(0.3f);
        SetCoolTime(6.0f);
    }

    /// <summary>スキルを実行する</summary>
    public override void Execute(Node3D executor)
    {
        var forward = -executor.GlobalTransform.Basis.Z.Normalized();
        // 整数方向に丸める
        forward = new Vector3(Mathf.Round(forward.X), 0, Mathf.Round(forward.Z)).Normalized();

        var bestPos = executor.GlobalPosition;

        // 段階的にチェック（1マス目→2マス目→3マス目）
        for (int i = 1; i <= _blinkDistance; i++)
        {
            var checkPos = executor.GlobalPosition + forward * i;

            // ステージ境界チェック
            StageCreator stageCreator = null;
            if (executor is Player player)
                stageCreator = player.StageCreatorRef;

            if (stageCreator != null)
            {
                var stageSize = stageCreator.GetStageSize();
                if (checkPos.X < 0 || checkPos.X >= stageSize.X ||
                    checkPos.Z < 0 || checkPos.Z >= stageSize.Y)
                    break;
            }

            // 障害物チェック（物理空間のオーバーラップ）
            var spaceState = executor.GetWorld3D().DirectSpaceState;
            var query = new PhysicsShapeQueryParameters3D();
            var shape = new SphereShape3D();
            shape.Radius = 0.3f;
            query.Shape = shape;
            query.Transform = new Transform3D(Basis.Identity, checkPos + new Vector3(0, 0.5f, 0));
            query.Exclude = new Godot.Collections.Array<Rid> { executor.GetRid() };

            var results = spaceState.IntersectShape(query);
            bool blocked = false;
            foreach (var result in results)
            {
                var collider = result["collider"].As<Node3D>();
                if (collider is EnemyBase || collider is Player || collider is ShieldBlock)
                {
                    blocked = true;
                    break;
                }
            }

            if (blocked)
                break;

            bestPos = checkPos;
        }

        // 瞬間移動実行
        executor.GlobalPosition = bestPos;

        // 移動後の地形効果適用
        if (executor is Player playerRef && playerRef.StageCreatorRef != null)
        {
            var ground = playerRef.StageCreatorRef.GetGroundAt(bestPos);
            ground?.ApplyEffect(executor);
        }
    }
}
