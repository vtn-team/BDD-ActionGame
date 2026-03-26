using Godot;

/// <summary>
/// Bullet - 直線状に移動する弾
/// </summary>
public partial class Bullet : Area3D
{
    /// <summary>攻撃力</summary>
    private int _attackPower = 0;

    /// <summary>移動速度（speed秒で1セル進む）</summary>
    private float _speed = 0.5f;

    /// <summary>生成者ID</summary>
    private int _generatorId = 0;
    public int GeneratorId => _generatorId;

    /// <summary>移動方向ベクトル</summary>
    private Vector3 _direction = Vector3.Zero;

    /// <summary>ステージ参照（範囲外判定用）</summary>
    private StageCreator _stageCreator = null;

    /// <summary>Builder関数：弾を生成する</summary>
    public static Bullet Builder(
        int attackPower,
        float speed,
        int generatorId,
        Vector3 originPos,
        Vector3 direction,
        SceneTree tree)
    {
        var bulletScene = GD.Load<PackedScene>("res://scenes/bullet.tscn");
        if (bulletScene == null)
        {
            GD.PushError("Bullet scene not found at res://scenes/bullet.tscn");
            return null;
        }

        var bullet = bulletScene.Instantiate<Bullet>();
        bullet._attackPower = attackPower;
        bullet._speed = speed;
        bullet._generatorId = generatorId;
        bullet._direction = direction.Normalized();

        // 射出元のpositionから、移動方向のベクトル方向1マス先にInstantiate
        bullet.GlobalPosition = originPos + direction.Normalized();

        // rotationを進行方向に向くように修正
        bullet.LookAtFromPosition(bullet.GlobalPosition, bullet.GlobalPosition + direction, Vector3.Up);

        tree.CurrentScene.AddChild(bullet);
        return bullet;
    }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        AreaEntered += OnAreaEntered;

        // StageCreator参照を探す
        var creators = GetTree().GetNodesInGroup("stage_creator");
        if (creators.Count > 0)
            _stageCreator = creators[0] as StageCreator;
    }

    public override void _Process(double delta)
    {
        // speed秒で1セル分進む
        float moveAmount = _speed > 0.0f ? (1.0f / _speed) * (float)delta : 0.0f;
        GlobalPosition += _direction * moveAmount;

        // ステージ外に出たら自分自身を消す
        if (_stageCreator != null)
        {
            var stageSize = _stageCreator.GetStageSize();
            if (GlobalPosition.X < -1.0f || GlobalPosition.X > stageSize.X + 1.0f ||
                GlobalPosition.Z < -1.0f || GlobalPosition.Z > stageSize.Y + 1.0f)
            {
                QueueFree();
            }
        }
        else
        {
            // StageCreatorがない場合は一定距離で消す
            if (GlobalPosition.Length() > 50.0f)
                QueueFree();
        }
    }

    /// <summary>当たり判定処理（IHitTargetを持つオブジェクトとの衝突）</summary>
    private void OnBodyEntered(Node3D body)
    {
        // IHitTargetインターフェースを持つか確認
        if (body is not IHitTarget target)
            return;

        // 生成者IDと異なるIDを持つオブジェクトに当たった場合
        if (target.GetGeneratorId() != _generatorId)
        {
            target.Damage(_attackPower);
            QueueFree();
        }
    }

    /// <summary>弾同士の衝突処理</summary>
    private void OnAreaEntered(Area3D area)
    {
        if (area is not Bullet otherBullet)
            return;

        // 生成者IDが同じ弾同士は衝突しない（味方の弾は通り抜ける）
        if (otherBullet._generatorId == _generatorId)
            return;

        // 生成者IDが異なる弾同士のみ衝突して消滅する
        otherBullet.QueueFree();
        QueueFree();
    }
}
