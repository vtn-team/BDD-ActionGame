using Godot;

/// <summary>
/// HitPointGauge - 対象のIHitTargetのHitPointを可視化する
/// </summary>
public partial class HitPointGauge : Control
{
    /// <summary>HPバーの背景</summary>
    private ColorRect _bg;

    /// <summary>HPバーの前景（FillAmount相当）</summary>
    private ColorRect _fill;

    /// <summary>追跡対象</summary>
    private Node3D _target = null;

    /// <summary>カメラ参照</summary>
    private Camera3D _camera = null;

    /// <summary>ゲージの幅</summary>
    private float _gaugeWidth = 60.0f;

    /// <summary>セットアップ：追跡対象を設定する</summary>
    public void Setup(Node3D target)
    {
        _target = target;
    }

    public override void _Ready()
    {
        // カメラをキャッシュ
        _camera = GetViewport().GetCamera3D();

        // サイズ設定
        CustomMinimumSize = new Vector2(_gaugeWidth, 8);
        Size = new Vector2(_gaugeWidth, 8);

        _bg = GetNodeOrNull<ColorRect>("Background");
        _fill = GetNodeOrNull<ColorRect>("Background/Fill");
    }

    public override void _Process(double delta)
    {
        if (_target == null)
            return;

        // 対象のオブジェクトが非活性化している場合、自分自身も非活性化する
        if (!_target.Visible)
        {
            Visible = false;
            return;
        }

        // カメラ更新
        if (_camera == null)
        {
            _camera = GetViewport().GetCamera3D();
            if (_camera == null)
                return;
        }

        // 対象のHeadPosを取得し、射影変換して2D座標にし、自分の位置をそれに合わせる
        Vector3 headPos;
        if (_target is IHitTarget hitTarget)
            headPos = hitTarget.GetHeadPos();
        else
            headPos = _target.GlobalPosition + new Vector3(0, 1.2f, 0);

        // カメラの背面にいる場合は非表示
        if (!_camera.IsPositionBehind(headPos))
        {
            var screenPos = _camera.UnprojectPosition(headPos);
            GlobalPosition = screenPos - new Vector2(_gaugeWidth / 2.0f, 0);
            Visible = true;
        }
        else
        {
            Visible = false;
        }

        // HPバーのFillAmountを更新
        if (_target is IHitTarget target)
        {
            int maxHp = target.GetMaxHitPoint();
            int currentHp = target.GetHitPoint();
            float fillRatio = maxHp > 0 ? (float)currentHp / maxHp : 0.0f;
            if (_fill != null)
                _fill.Size = new Vector2(_gaugeWidth * fillRatio, 6);
        }
    }
}
