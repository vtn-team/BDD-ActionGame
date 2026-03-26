using Godot;

/// <summary>
/// Swamp - 沼地クラス
/// プレイヤー移動時にプレイヤーに行動阻害を与える。
/// </summary>
public partial class Swamp : GroundBase
{
    /// <summary>沼地移動時に動けなくなる時間</summary>
    [Export] private float _inhibitionTime = 2.0f;

    /// <summary>移動可能</summary>
    public override bool IsMovable() => true;

    /// <summary>地形効果：プレイヤーの移動インターバルを+inhibitionTime秒する</summary>
    public override void ApplyEffect(Node3D player)
    {
        if (player is Player p)
            p.SetExtraMoveInterval(_inhibitionTime);
    }
}
