using Godot;

/// <summary>
/// SimpleEnemy - 一定間隔で攻撃する敵
/// </summary>
public partial class SimpleEnemy : EnemyBase
{
    /// <summary>攻撃までの秒数</summary>
    [Export] private float _attackInterval = 2.0f;

    /// <summary>実行するスキル</summary>
    [Export] private SkillBase _skill;

    /// <summary>攻撃タイマー</summary>
    private float _attackTimer = 0.0f;

    public override void _Ready()
    {
        base._Ready();
        _attackTimer = _attackInterval;
        AddToGroup("enemy");
    }

    public override void _Process(double delta)
    {
        if (CheckDead())
            return;

        // スキルのクールタイム更新
        _skill?.UpdateCoolTime(delta);

        // attackInterval秒数待つ
        _attackTimer -= (float)delta;
        if (_attackTimer <= 0.0f)
        {
            // スキルを実行する
            if (_skill != null && _skill.CheckExecute())
            {
                _skill.Execute(this);
                _skill.StartCooldown();
            }
            _attackTimer = _attackInterval;
        }
    }
}
