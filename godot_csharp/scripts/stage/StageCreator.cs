using Godot;
using System.Collections.Generic;

/// <summary>
/// StageCreator - ステージの生成を行う
/// Wave Function Collapseによりステージを生成する。
/// </summary>
public partial class StageCreator : Node3D
{
    /// <summary>敵の方向ENUM</summary>
    public enum EnemyDir
    {
        Random,
        Player,
        Left,
        Up,
        Down,
        Right,
    }

    [Export] private int _stageWidth = 8;
    [Export] private int _stageHeight = 8;

    /// <summary>セルのPrefabリスト（セルIDのENUM順に指定）</summary>
    [Export] private Godot.Collections.Array<PackedScene> _cellPrefabList = new();

    /// <summary>プレイヤー位置</summary>
    [Export] private Vector2I _playerPos = new(0, 0);

    /// <summary>敵生成データ</summary>
    [Export] private Godot.Collections.Array<Resource> _enemyList = new();

    /// <summary>アイテム生成データ</summary>
    [Export] private Godot.Collections.Array<Resource> _itemList = new();

    /// <summary>セル生成ルール</summary>
    [Export] private Godot.Collections.Array<Resource> _cellRuleList = new();

    /// <summary>プレイヤーの参照</summary>
    private Player _playerRef = null;

    /// <summary>生成されたグラウンドの2D配列</summary>
    private GroundBase[,] _groundMap;

    /// <summary>生成されたセルIDの2D配列</summary>
    private int[,] _cellMap;

    public override void _Ready()
    {
        AddToGroup("stage_creator");
        GenerateStage();

        // アイテム配置
        PlaceItems();

        // プレイヤー参照設定
        _playerRef = GetTree().GetFirstNodeInGroup("player") as Player;
        if (_playerRef != null)
            _playerRef.SetStageCreator(this);
    }

    /// <summary>ステージの幅と高さを返す</summary>
    public Vector2I GetStageSize() => new(_stageWidth, _stageHeight);

    /// <summary>指定位置のGroundを取得する</summary>
    public GroundBase GetGroundAt(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.X);
        int z = Mathf.RoundToInt(worldPos.Z);
        if (x < 0 || x >= _stageWidth || z < 0 || z >= _stageHeight)
            return null;
        if (_groundMap == null)
            return null;
        return _groundMap[z, x];
    }

    /// <summary>ステージ生成（Wave Function Collapse）</summary>
    private void GenerateStage()
    {
        int maxRetries = 3;
        for (int attempt = 0; attempt < maxRetries; attempt++)
        {
            if (TryGenerate())
                return;

            // 失敗した場合はクリアして再試行
            ClearStage();
            GD.PushWarning($"Stage generation failed, retrying... ({attempt + 1}/{maxRetries})");
        }
        GD.PushError($"Stage generation failed after {maxRetries} retries");
    }

    private bool TryGenerate()
    {
        // セルマップ初期化
        _cellMap = new int[_stageHeight, _stageWidth];
        _groundMap = new GroundBase[_stageHeight, _stageWidth];

        // WFCによるセル配置
        if (!WaveFunctionCollapse())
            return false;

        // セルIDに基づいてグラウンドを生成
        for (int z = 0; z < _stageHeight; z++)
        {
            for (int x = 0; x < _stageWidth; x++)
            {
                int cellId = _cellMap[z, x];
                if (cellId > 0 && cellId < _cellPrefabList.Count)
                {
                    var prefab = _cellPrefabList[cellId];
                    if (prefab != null)
                    {
                        var ground = prefab.Instantiate<Node3D>();
                        ground.GlobalPosition = new Vector3(x, 0, z);
                        AddChild(ground);
                        _groundMap[z, x] = ground as GroundBase;
                    }
                }
                else if (cellId == 0 || _cellPrefabList.Count == 0)
                {
                    // デフォルトでNormalFieldを配置（Prefabリストが空の場合）
                    var ground = new NormalField();
                    var mesh = new MeshInstance3D();
                    var boxMesh = new BoxMesh();
                    boxMesh.Size = new Vector3(1, 0.1f, 1);
                    mesh.Mesh = boxMesh;
                    ground.AddChild(mesh);
                    ground.GlobalPosition = new Vector3(x, 0, z);
                    AddChild(ground);
                    _groundMap[z, x] = ground;
                }
            }
        }
        return true;
    }

    /// <summary>WFCアルゴリズム</summary>
    private bool WaveFunctionCollapse()
    {
        // 各セルの候補リスト
        var candidates = new List<CellType>[_stageHeight, _stageWidth];
        for (int z = 0; z < _stageHeight; z++)
        {
            for (int x = 0; x < _stageWidth; x++)
            {
                candidates[z, x] = new List<CellType>
                {
                    CellType.NormalField,
                    CellType.ShieldBlock,
                    CellType.Swamp
                };
            }
        }

        // プレイヤー位置は必ず通常地面
        if (_playerPos.X >= 0 && _playerPos.X < _stageWidth &&
            _playerPos.Y >= 0 && _playerPos.Y < _stageHeight)
        {
            candidates[_playerPos.Y, _playerPos.X] = new List<CellType> { CellType.NormalField };
            _cellMap[_playerPos.Y, _playerPos.X] = (int)CellType.NormalField;
        }

        // セル生成ルールの必要数を集計
        var requiredCounts = new Dictionary<int, int>();
        foreach (var rule in _cellRuleList)
        {
            if (rule != null && rule.HasMethod("GetCellId") && rule.HasMethod("GetNeedNum"))
            {
                int cellId = (int)rule.Call("GetCellId");
                int needNum = (int)rule.Call("GetNeedNum");
                requiredCounts[cellId] = needNum;
            }
        }

        // WFCメインループ
        int maxIterations = _stageWidth * _stageHeight * 10;
        for (int iter = 0; iter < maxIterations; iter++)
        {
            // 未確定セルのうちエントロピーが最小のものを選ぶ
            int minEntropy = 999;
            var minPos = new Vector2I(-1, -1);

            for (int z = 0; z < _stageHeight; z++)
            {
                for (int x = 0; x < _stageWidth; x++)
                {
                    if (_cellMap[z, x] != 0)
                        continue;
                    int entropy = candidates[z, x].Count;
                    if (entropy < minEntropy && entropy > 0)
                    {
                        minEntropy = entropy;
                        minPos = new Vector2I(x, z);
                    }
                }
            }

            // 全て確定済み
            if (minPos == new Vector2I(-1, -1))
                break;

            // 候補がない場合は失敗
            if (minEntropy <= 0)
                return false;

            // ランダムに候補を選択
            var cellCandidates = candidates[minPos.Y, minPos.X];
            int chosen = (int)cellCandidates[GD.RandRange(0, cellCandidates.Count - 1)];
            _cellMap[minPos.Y, minPos.X] = chosen;

            // 隣接セルの候補を制約に基づいて更新
            Propagate(minPos, candidates);
        }

        // 必要数チェック
        foreach (var kvp in requiredCounts)
        {
            int count = 0;
            for (int z = 0; z < _stageHeight; z++)
                for (int x = 0; x < _stageWidth; x++)
                    if (_cellMap[z, x] == kvp.Key)
                        count++;
            if (count < kvp.Value)
                return false;
        }

        return true;
    }

    /// <summary>制約伝播</summary>
    private void Propagate(Vector2I pos, List<CellType>[,] candidates)
    {
        var neighbors = new Vector2I[]
        {
            new(pos.X - 1, pos.Y),
            new(pos.X + 1, pos.Y),
            new(pos.X, pos.Y - 1),
            new(pos.X, pos.Y + 1),
        };

        int currentCell = _cellMap[pos.Y, pos.X];

        foreach (var neighbor in neighbors)
        {
            if (neighbor.X < 0 || neighbor.X >= _stageWidth ||
                neighbor.Y < 0 || neighbor.Y >= _stageHeight)
                continue;
            if (_cellMap[neighbor.Y, neighbor.X] != 0)
                continue;

            // 隣接ルールに基づいてフィルタリング
            var valid = new List<CellType>();
            foreach (var candidate in candidates[neighbor.Y, neighbor.X])
            {
                if (IsAdjacentValid(currentCell, (int)candidate))
                    valid.Add(candidate);
            }
            candidates[neighbor.Y, neighbor.X] = valid;
        }
    }

    /// <summary>
    /// 隣接ルールの検証
    /// - 通常地面(1): 全てのセルと隣接可能
    /// - シールドブロック(2): 通常地面のみと隣接可能
    /// - 沼地(3): 通常地面、沼地と隣接可能
    /// </summary>
    private bool IsAdjacentValid(int cellA, int cellB)
    {
        return cellA switch
        {
            (int)CellType.NormalField => true, // 全てと隣接可能
            (int)CellType.ShieldBlock => cellB == (int)CellType.NormalField,
            (int)CellType.Swamp => cellB == (int)CellType.NormalField || cellB == (int)CellType.Swamp,
            _ => false
        };
    }

    /// <summary>ステージクリア</summary>
    private void ClearStage()
    {
        foreach (var child in GetChildren())
        {
            if (child is Node node)
                node.QueueFree();
        }
        _groundMap = null;
        _cellMap = null;
    }

    /// <summary>アイテム配置</summary>
    private void PlaceItems()
    {
        foreach (var itemData in _itemList)
        {
            if (itemData == null || !itemData.HasMethod("GetPrefab"))
                continue;

            var prefab = itemData.Call("GetPrefab").As<PackedScene>();
            if (prefab == null)
                continue;

            // 敵がいない通常セルにのみ配置
            var validPositions = GetValidItemPositions();
            if (validPositions.Count == 0)
                continue;

            var pos = validPositions[(int)GD.RandRange(0, validPositions.Count - 1)];
            var item = prefab.Instantiate<Node3D>();
            item.GlobalPosition = new Vector3(pos.X, 0.5f, pos.Y);
            AddChild(item);
        }
    }

    /// <summary>アイテム配置可能な位置を取得</summary>
    private List<Vector2I> GetValidItemPositions()
    {
        var positions = new List<Vector2I>();
        for (int z = 0; z < _stageHeight; z++)
        {
            for (int x = 0; x < _stageWidth; x++)
            {
                if (_cellMap[z, x] == (int)CellType.NormalField)
                {
                    // プレイヤー位置は除外
                    if (new Vector2I(x, z) == _playerPos)
                        continue;
                    positions.Add(new Vector2I(x, z));
                }
            }
        }
        return positions;
    }
}
