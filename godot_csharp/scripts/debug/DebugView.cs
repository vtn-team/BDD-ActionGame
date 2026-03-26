using Godot;

/// <summary>
/// DebugView - 各種デバッグパラメータをOnGUIで表示する
/// </summary>
public partial class DebugView : Control
{
    /// <summary>デバッグラベル</summary>
    private Label _label;

    public override void _Ready()
    {
        // 画面左上にラベルを作成
        _label = new Label();
        _label.Position = new Vector2(10, 10);
        _label.AddThemeColorOverride("font_color", Colors.White);
        AddChild(_label);
    }

    public override void _Process(double delta)
    {
        // 現在のシーン名を表示
        string sceneName = "";
        if (GetTree().CurrentScene != null)
            sceneName = GetTree().CurrentScene.Name;
        _label.Text = $"Scene: {sceneName}";
    }
}
