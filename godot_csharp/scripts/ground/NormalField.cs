using Godot;

/// <summary>
/// NormalField - 通常地面クラス
/// 特に何もしない。
/// </summary>
public partial class NormalField : GroundBase
{
    /// <summary>地形効果：特に何もしない</summary>
    public override void ApplyEffect(Node3D player)
    {
    }

    /// <summary>移動可能</summary>
    public override bool IsMovable() => true;
}
