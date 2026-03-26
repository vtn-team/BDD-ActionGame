using Godot;

/// <summary>
/// SkillBase - スキルの基本制御をするベースクラス
/// Pure Class（Node継承なし）。派生させてスキルを表現する。
/// </summary>
[GlobalClass]
public partial class SkillBase : Resource
{
    /// <summary>次の行動までの行動制限時間</summary>
    [Export] private float _actionInterval = 0.5f;

    /// <summary>スキル再使用までのクールタイム</summary>
    [Export] private float _coolTime = 1.0f;

    /// <summary>クールタイムのカウント変数</summary>
    private float _coolTimeTimer = 0.0f;

    /// <summary>行動制限時間を返す</summary>
    public float NextActionInterval() => _actionInterval;

    /// <summary>クールタイム中の場合、再使用までの時間を返す</summary>
    public float CoolTime() => _coolTimeTimer;

    /// <summary>クールタイムを更新する（毎フレーム呼び出す）</summary>
    public void UpdateCoolTime(double delta)
    {
        if (_coolTimeTimer > 0.0f)
        {
            _coolTimeTimer -= (float)delta;
            if (_coolTimeTimer < 0.0f)
                _coolTimeTimer = 0.0f;
        }
    }

    /// <summary>スキルが実行可能かを確認する</summary>
    public bool CheckExecute() => _coolTimeTimer <= 0.0f;

    /// <summary>スキルを実行する。処理するNodeを引数に渡す。</summary>
    public virtual void Execute(Node3D executor)
    {
        GD.PushError("SkillBase.Execute() must be overridden");
    }

    /// <summary>クールタイムを開始する</summary>
    public void StartCooldown()
    {
        _coolTimeTimer = _coolTime;
    }

    // 派生クラスから行動制限時間・クールタイムを設定するためのアクセサ
    protected void SetActionInterval(float value) => _actionInterval = value;
    protected void SetCoolTime(float value) => _coolTime = value;
}
