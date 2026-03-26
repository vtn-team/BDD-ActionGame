using Godot;

/// <summary>
/// Result - ゲームの結果表示をする
/// </summary>
public partial class Result : Control
{
    /// <summary>結果テキスト</summary>
    private Label _label;

    public override void _Ready()
    {
        // Awakeで非表示にしておく
        Visible = false;
        _label = GetNodeOrNull<Label>("Label");
    }

    /// <summary>リザルトを表示する</summary>
    public void ShowResult(string message)
    {
        Visible = true;
        if (_label != null)
            _label.Text = message;
    }
}
