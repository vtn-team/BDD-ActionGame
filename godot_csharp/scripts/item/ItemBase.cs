using Godot;

/// <summary>
/// ItemBase - アイテムの基本制御をするベースクラス
/// Box Colliderを使用する。派生させてアイテムを表現する。
/// </summary>
public partial class ItemBase : Area3D
{
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    /// <summary>当たり判定処理（派生先でオーバーライド）</summary>
    protected virtual void OnBodyEntered(Node3D body)
    {
    }
}
