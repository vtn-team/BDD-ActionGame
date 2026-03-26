using Godot;

/// <summary>
/// ShootBullet - シンプルに直線状に進む弾を射出するスキル
/// </summary>
[GlobalClass]
public partial class ShootBullet : SkillBase
{
    /// <summary>攻撃力</summary>
    [Export] private int _attackPower = 10;

    /// <summary>弾の速度（speed秒で1セル進む）</summary>
    [Export] private float _bulletSpeed = 0.5f;

    public ShootBullet()
    {
        SetActionInterval(0.5f);
        SetCoolTime(1.0f);
    }

    /// <summary>スキルを実行する</summary>
    public override void Execute(Node3D executor)
    {
        var hitTarget = executor as IHitTarget;
        Bullet.Builder(
            _attackPower,
            _bulletSpeed,
            hitTarget?.GetGeneratorId() ?? 0,
            executor.GlobalPosition,
            -executor.GlobalTransform.Basis.Z.Normalized(),
            executor.GetTree()
        );
    }
}
