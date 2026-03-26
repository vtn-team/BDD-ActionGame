using Godot;

/// <summary>
/// IHitTarget インターフェース
/// Bulletの当たり判定を持つオブジェクトが実装するインターフェース。
/// </summary>
public interface IHitTarget
{
    /// <summary>ダメージ処理。攻撃が通ったらtrue、通らなかったらfalseを返す。</summary>
    bool Damage(int amount);

    /// <summary>生成者IDを返す</summary>
    int GetGeneratorId();

    /// <summary>最大HitPointを返す（読み取り専用）</summary>
    int GetMaxHitPoint();

    /// <summary>現在HitPointを返す（読み取り専用）</summary>
    int GetHitPoint();

    /// <summary>頭の位置に該当するVector3の位置を返す</summary>
    Vector3 GetHeadPos();

    /// <summary>死亡判定。hitPointが0以下の場合trueを返す。</summary>
    bool CheckDead();
}
