using Godot;

/// <summary>
/// HeartItem - 体力回復アイテム
/// ItemBaseを継承。プレイヤーとの接触で回復する。
/// </summary>
public partial class HeartItem : ItemBase
{
    /// <summary>回復力</summary>
    [Export] private int _healAmount = 30;

    /// <summary>プレイヤーとの当たり判定処理</summary>
    protected override void OnBodyEntered(Node3D body)
    {
        // タグがPlayerでIHitTargetがあるかを確認
        if (body is Player player && body is IHitTarget)
        {
            Heal(player);
            QueueFree();
        }
    }

    /// <summary>対象にマイナスダメージ（回復）を渡す</summary>
    private void Heal(IHitTarget target)
    {
        // ダメージがマイナスなので回復という扱いになる
        target.Damage(-_healAmount);
    }
}
