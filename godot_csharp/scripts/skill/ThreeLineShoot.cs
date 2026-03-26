using Godot;

/// <summary>
/// ThreeLineShoot - 3列直線状に進む弾を射出するスキル
/// </summary>
[GlobalClass]
public partial class ThreeLineShoot : SkillBase
{
    /// <summary>攻撃力</summary>
    [Export] private int _attackPower = 10;

    /// <summary>弾の速度（speed秒で1セル進む）</summary>
    [Export] private float _bulletSpeed = 0.5f;

    public ThreeLineShoot()
    {
        SetActionInterval(1.0f);
        SetCoolTime(5.0f);
    }

    /// <summary>スキルを実行する</summary>
    public override void Execute(Node3D executor)
    {
        var forward = -executor.GlobalTransform.Basis.Z.Normalized();
        var pos = executor.GlobalPosition;
        var hitTarget = executor as IHitTarget;
        int genId = hitTarget?.GetGeneratorId() ?? 0;
        var tree = executor.GetTree();

        // スキル発動者の位置から射出
        Bullet.Builder(_attackPower, _bulletSpeed, genId, pos, forward, tree);

        // ひとつ上（Z-方向）から射出
        Bullet.Builder(_attackPower, _bulletSpeed, genId, pos + new Vector3(0, 0, -1), forward, tree);

        // ひとつ下から射出
        Bullet.Builder(_attackPower, _bulletSpeed, genId, pos + new Vector3(0, 0, 1), forward, tree);
    }
}
