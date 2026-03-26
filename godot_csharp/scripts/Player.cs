using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// Player - プレイヤーの挙動を統括する
/// IHitTargetを実装する。InputSystemで操作を管理する。
/// </summary>
public partial class Player : CharacterBody3D, IHitTarget
{
    /// <summary>移動できるかどうか</summary>
    [Export] private bool _canMove = true;

    /// <summary>生成者ID</summary>
    [Export] private int _generatorId = 1;

    /// <summary>最大HP</summary>
    [Export] private int _maxHitPoint = 100;

    /// <summary>移動アニメーションの速度（この秒数でアニメーションが完結する）</summary>
    [Export] private float _moveSpeed = 0.3f;

    /// <summary>移動インターバル</summary>
    [Export] private float _moveInterval = 0.2f;

    /// <summary>スキルリスト（4つ設定可能） Z=skill_01, X=skill_02, C=skill_03, V=skill_04</summary>
    [Export] private Godot.Collections.Array<SkillBase> _skillList = new();

    /// <summary>現在HP</summary>
    private int _hitPoint = 0;

    /// <summary>移動中フラグ（移動中は無敵）</summary>
    private bool _isMoving = false;

    /// <summary>行動制限タイマー</summary>
    private float _actionTimer = 0.0f;

    /// <summary>移動インターバルタイマー</summary>
    private float _moveIntervalTimer = 0.0f;

    /// <summary>入力キュー</summary>
    private List<Action> _inputQueue = new();

    /// <summary>ステージ参照</summary>
    private StageCreator _stageCreator = null;
    public StageCreator StageCreatorRef => _stageCreator;

    /// <summary>ポーズ状態</summary>
    private bool _isPaused = false;

    /// <summary>追加の移動インターバル（沼地効果など）</summary>
    private float _extraMoveInterval = 0.0f;

    public override void _Ready()
    {
        _hitPoint = _maxHitPoint;
        // スキルリストが4つ未満の場合はnullで埋める
        while (_skillList.Count < 4)
            _skillList.Add(null);
    }

    public override void _Process(double delta)
    {
        if (_isPaused)
            return;

        float dt = (float)delta;

        // タイマー更新
        if (_actionTimer > 0.0f)
            _actionTimer -= dt;
        if (_moveIntervalTimer > 0.0f)
            _moveIntervalTimer -= dt;

        // スキルのクールタイム更新
        foreach (var skill in _skillList)
        {
            skill?.UpdateCoolTime(delta);
        }

        // 入力キュー処理
        if (_actionTimer <= 0.0f && !_isMoving && _inputQueue.Count > 0)
        {
            var queuedAction = _inputQueue[0];
            _inputQueue.RemoveAt(0);
            queuedAction.Invoke();
            return;
        }

        // 入力処理
        HandleInput();
    }

    private void HandleInput()
    {
        // 移動入力（移動中でも受付、連続移動可能）
        var moveDir = Vector3.Zero;
        if (Input.IsActionPressed("move_right"))
            moveDir = new Vector3(1, 0, 0);
        else if (Input.IsActionPressed("move_left"))
            moveDir = new Vector3(-1, 0, 0);
        else if (Input.IsActionPressed("move_up"))
            moveDir = new Vector3(0, 0, -1);
        else if (Input.IsActionPressed("move_down"))
            moveDir = new Vector3(0, 0, 1);

        if (moveDir != Vector3.Zero && _canMove)
        {
            if (_moveIntervalTimer <= 0.0f && _actionTimer <= 0.0f && !_isMoving)
            {
                Move(moveDir);
            }
            else if (_isMoving || _actionTimer > 0.0f)
            {
                // アクション中なら入力をキューに積む
                var dir = moveDir;
                _inputQueue.Clear(); // 最新の入力のみ保持
                _inputQueue.Add(() => Move(dir));
            }
        }

        // スキル入力
        for (int i = 0; i < 4; i++)
        {
            var actionName = $"skill_{i + 1:D2}";
            if (Input.IsActionJustPressed(actionName))
            {
                if (_actionTimer <= 0.0f && !_isMoving)
                {
                    ExecuteSkill(i);
                }
                else
                {
                    var skillId = i;
                    _inputQueue.Clear();
                    _inputQueue.Add(() => ExecuteSkill(skillId));
                }
            }
        }
    }

    /// <summary>Move: 移動処理</summary>
    private void Move(Vector3 direction)
    {
        if (!_canMove)
            return;

        // ステージ範囲チェック
        if (_stageCreator != null)
        {
            var targetPos = GlobalPosition + direction;
            var stageSize = _stageCreator.GetStageSize();
            if (targetPos.X < 0 || targetPos.X >= stageSize.X ||
                targetPos.Z < 0 || targetPos.Z >= stageSize.Y)
                return;

            // 移動先のセルが移動可能かチェック
            var ground = _stageCreator.GetGroundAt(targetPos);
            if (ground != null && !ground.IsMovable())
                return;
        }

        // 向きを移動方向に合わせる
        LookAt(GlobalPosition + direction, Vector3.Up);

        // ダイスのように回転しながら1セル分移動
        _isMoving = true;
        var startPos = GlobalPosition;
        var endPos = startPos + direction;

        var tween = CreateTween();
        tween.SetParallel(true);
        tween.TweenProperty(this, "global_position", endPos, _moveSpeed);

        // ダイス回転（1回の移動で1回転）
        var rotationAxis = direction.Cross(Vector3.Up).Normalized();
        if (rotationAxis.Length() < 0.01f)
            rotationAxis = new Vector3(1, 0, 0);
        var startBasis = GlobalTransform.Basis;
        tween.TweenMethod(Callable.From<float>((float t) =>
        {
            var angle = t * Mathf.Tau; // 1回転 = 2π
            GlobalTransform = new Transform3D(startBasis.Rotated(rotationAxis, -angle), GlobalPosition);
        }), 0.0f, 1.0f, _moveSpeed);

        tween.SetParallel(false);
        tween.TweenCallback(Callable.From(() =>
        {
            _isMoving = false;
            _moveIntervalTimer = _moveInterval + _extraMoveInterval;
            _extraMoveInterval = 0.0f;

            // 移動後のセルの情報を取得し、地形効果を適用
            if (_stageCreator != null)
            {
                var ground = _stageCreator.GetGroundAt(GlobalPosition);
                ground?.ApplyEffect(this);
            }
        }));
    }

    /// <summary>Skill: スキル処理</summary>
    private void ExecuteSkill(int skillId)
    {
        if (skillId < 0 || skillId >= _skillList.Count)
            return;

        var skill = _skillList[skillId];
        if (skill == null)
            return;

        if (!skill.CheckExecute())
            return;

        skill.Execute(this);
        _actionTimer = skill.NextActionInterval();
        skill.StartCooldown();
    }

    // --- IHitTarget 実装 ---

    /// <summary>ダメージ処理。移動中は無敵でfalseを返す。</summary>
    public bool Damage(int amount)
    {
        if (_isMoving)
            return false;

        _hitPoint -= amount;
        // 負の値のダメージ（回復）でMaxHitPointを超えない
        if (_hitPoint > _maxHitPoint)
            _hitPoint = _maxHitPoint;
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

    /// <summary>沼地効果：追加の移動インターバルを設定する</summary>
    public void SetExtraMoveInterval(float time)
    {
        _extraMoveInterval = time;
    }

    /// <summary>ステージ参照を設定する</summary>
    public void SetStageCreator(StageCreator stage)
    {
        _stageCreator = stage;
    }

    /// <summary>ポーズ状態を設定する</summary>
    public void SetPaused(bool paused)
    {
        _isPaused = paused;
    }
}
