using Godot;

/// <summary>
/// ShieldBlock - ステージ上に置かれる弾が当たる障害物
/// IHitTargetを実装する。ShieldFieldによって配置される。
/// </summary>
public partial class ShieldBlock : StaticBody3D, IHitTarget
{
    /// <summary>シールドのHP</summary>
    [Export] private int _hitPoint = 5;

    /// <summary>生成者ID（障害物なので0固定）</summary>
    private int _generatorId = 0;

    // --- IHitTarget 実装 ---

    /// <summary>ダメージ処理</summary>
    public bool Damage(int amount)
    {
        _hitPoint -= amount;
        if (_hitPoint < 0)
            _hitPoint = 0;
        if (CheckDead())
            QueueFree();
        return true;
    }

    /// <summary>生成者IDを返す</summary>
    public int GetGeneratorId() => _generatorId;

    /// <summary>最大HitPointを返す</summary>
    public int GetMaxHitPoint() => 5;

    /// <summary>現在HitPointを返す</summary>
    public int GetHitPoint() => _hitPoint;

    /// <summary>頭の位置を返す</summary>
    public Vector3 GetHeadPos() => GlobalPosition + new Vector3(0, 0.5f, 0);

    /// <summary>死亡判定。hitPointが0以下の場合trueを返す。</summary>
    public bool CheckDead() => _hitPoint <= 0;
}
