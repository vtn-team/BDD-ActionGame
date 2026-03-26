/// <summary>
/// CellList - ステージのセルの種類を定義するENUM
/// </summary>
public enum CellType
{
    /// <summary>無効なセル</summary>
    InvalidCell = 0,
    /// <summary>通常地面 - 全てのセルと隣接可能。移動可能。</summary>
    NormalField = 1,
    /// <summary>シールドブロック - 通常地面と隣接する。移動不可能。</summary>
    ShieldBlock = 2,
    /// <summary>沼地 - 通常地面、沼地と隣接可能。移動可能。</summary>
    Swamp = 3,
}
