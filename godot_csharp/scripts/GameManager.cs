using Godot;
using System.Collections.Generic;

/// <summary>
/// GameManager - ゲームの進行管理
/// </summary>
public partial class GameManager : Node3D
{
    /// <summary>プレイヤー参照</summary>
    [Export] private Player _player;

    /// <summary>リザルト表示</summary>
    [Export] private Result _result;

    /// <summary>敵リスト</summary>
    private List<EnemyBase> _enemies = new();

    /// <summary>ゲーム終了フラグ</summary>
    private bool _isGameOver = false;

    /// <summary>HPゲージリスト</summary>
    private List<HitPointGauge> _hpGauges = new();

    public override void _Ready()
    {
        // PlayerとEnemyをシーンから検索する
        if (_player == null)
            _player = FindNodeByClass<Player>();

        // Enemyは複数体いる
        _enemies.Clear();
        foreach (var node in GetTree().GetNodesInGroup("enemy"))
        {
            if (node is EnemyBase enemy)
                _enemies.Add(enemy);
        }

        // PlayerとEnemyそれぞれのHitPointGaugeを生成する
        var hpGaugeScene = GD.Load<PackedScene>("res://scenes/hit_point_gauge.tscn");
        if (hpGaugeScene != null)
        {
            // Canvas（CanvasLayer）を取得
            var canvas = FindNodeByClass<CanvasLayer>();
            if (canvas == null)
            {
                canvas = new CanvasLayer();
                AddChild(canvas);
            }

            // プレイヤーのHPゲージ
            var playerGauge = hpGaugeScene.Instantiate<HitPointGauge>();
            canvas.AddChild(playerGauge);
            playerGauge.Setup(_player);
            _hpGauges.Add(playerGauge);

            // 敵のHPゲージ
            foreach (var enemy in _enemies)
            {
                var enemyGauge = hpGaugeScene.Instantiate<HitPointGauge>();
                canvas.AddChild(enemyGauge);
                enemyGauge.Setup(enemy);
                _hpGauges.Add(enemyGauge);
            }
        }
    }

    public override void _Process(double delta)
    {
        if (_isGameOver)
            return;

        // 死亡チェック：Enemyを先にチェック
        bool allEnemiesDead = true;
        foreach (var enemy in _enemies)
        {
            if (enemy.Visible && enemy.CheckDead())
            {
                enemy.Visible = false;
                enemy.SetProcess(false);
                enemy.SetPhysicsProcess(false);
            }
            if (enemy.Visible)
                allEnemiesDead = false;
        }

        // Playerの死亡チェック
        bool playerDead = false;
        if (_player != null && _player.CheckDead())
        {
            _player.Visible = false;
            _player.SetProcess(false);
            _player.SetPhysicsProcess(false);
            playerDead = true;
        }

        // 勝敗判定
        if (allEnemiesDead && playerDead)
            ShowResult("Draw");
        else if (allEnemiesDead)
            ShowResult("Player Wins!");
        else if (playerDead)
            ShowResult("Game Over");
    }

    private void ShowResult(string message)
    {
        _isGameOver = true;
        _result?.ShowResult(message);
    }

    private T FindNodeByClass<T>() where T : Node
    {
        return FindNodeRecursive<T>(GetTree().Root);
    }

    private T FindNodeRecursive<T>(Node node) where T : Node
    {
        if (node is T target)
            return target;
        foreach (var child in node.GetChildren())
        {
            var found = FindNodeRecursive<T>(child);
            if (found != null)
                return found;
        }
        return null;
    }
}
