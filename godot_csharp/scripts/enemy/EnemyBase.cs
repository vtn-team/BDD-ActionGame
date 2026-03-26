using Godot;

/// <summary>
/// EnemyBase - 敵の行動制御をするベースクラス
/// IHitTargetを実装する。派生させてエネミーを表現する。
/// </summary>
public partial class EnemyBase : CharacterBody3D, IHitTarget
{
    /// <summary>最大HP</summary>
    [Export] private int _maxHitPoint = 100;

    /// <summary>生成者ID</summary>
    [Export] private int _generatorId = 0;

    /// <summary>現在HP。_Readyでmax_hit_pointが代入される。</summary>
    private int _hitPoint = 0;

    public override void _Ready()
    {
        _hitPoint = _maxHitPoint;
    }

    // --- IHitTarget 実装 ---

    /// <summary>ダメージ処理</summary>
    public bool Damage(int amount)
    {
        _hitPoint -= amount;
        if (_hitPoint < 0)
            _hitPoint = 0;
        return true;
    }

    /// <summary>生成者IDを返す</summary>
    public int GetGeneratorId() => _generatorId;

    /// <summary>最大HitPointを返す</summary>
    public int GetMaxHitPoint() => _maxHitPoint;

    /// <summary>現在HitPointを返す</summary>
    public int GetHitPoint() => _hitPoint;

    /// <summary>頭の位置を返す</summary>
    public Vector3 GetHeadPos() => GlobalPosition + new Vector3(0, 1.2f, 0);

    /// <summary>死亡判定。hitPointが0以下の場合trueを返す。</summary>
    public bool CheckDead() => _hitPoint <= 0;
}
