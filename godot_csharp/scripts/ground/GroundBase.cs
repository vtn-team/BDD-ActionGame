using Godot;

/// <summary>
/// GroundBase - 地面の行動制御をするベースクラス
/// 派生先で具体的な地形効果を実装する。
/// </summary>
public partial class GroundBase : Node3D
{
    /// <summary>地形効果を適用する（派生先でオーバーライド）</summary>
    public virtual void ApplyEffect(Node3D player)
    {
    }

    /// <summary>この地面が移動可能かどうか</summary>
    public virtual bool IsMovable()
    {
        return true;
    }
}
