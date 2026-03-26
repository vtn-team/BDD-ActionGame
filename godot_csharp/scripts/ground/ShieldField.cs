using Godot;

/// <summary>
/// ShieldField - シールドクラス
/// Start時に自分の位置のy=0.5にShieldBlockを生成する。
/// </summary>
public partial class ShieldField : GroundBase
{
    public override void _Ready()
    {
        // ShieldBlockを生成する
        var shieldScene = GD.Load<PackedScene>("res://scenes/shield_block.tscn");
        if (shieldScene != null)
        {
            var shield = shieldScene.Instantiate<Node3D>();
            shield.GlobalPosition = new Vector3(GlobalPosition.X, 0.5f, GlobalPosition.Z);
            GetParent().AddChild(shield);
        }
    }

    /// <summary>プレイヤーはこのセルに移動できない</summary>
    public override bool IsMovable() => false;

    /// <summary>地形効果：特になし（移動不可なので到達しない）</summary>
    public override void ApplyEffect(Node3D player)
    {
    }
}
