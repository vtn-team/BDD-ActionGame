# GodotにおけるGDScript vs C# 比較

## 概要

Godot 4.x ではGDScript（独自スクリプト言語）とC#（.NET 6+）の2つの言語でゲームロジックを記述できます。本ドキュメントでは、このプロジェクトの実装を通じて得られた両言語の比較を整理します。

---

## 1. Unity → Godot GDScript → Godot C# 対応表

このプロジェクトの実コードに基づいた3言語の対応表です。

| Unity (C#) | Godot GDScript | Godot C# | 備考 |
|-------------|----------------|----------|------|
| `MonoBehaviour` | `extends Node3D` / `extends CharacterBody3D` | `: Node3D` / `: CharacterBody3D` | Godotは用途別に基底クラスが分かれる |
| `[SerializeField]` | `@export var` | `[Export] private` | Godot C#はprivateでもExport可能 |
| `Awake()` / `Start()` | `func _ready():` | `public override void _Ready()` | Godotは`_Ready()`に統合。Awake相当はなし |
| `Update()` | `func _process(delta):` | `public override void _Process(double delta)` | C#はdoubleで受けてfloatにキャスト |
| `FixedUpdate()` | `func _physics_process(delta):` | `public override void _PhysicsProcess(double delta)` | 物理更新用 |
| `InputSystem` | `Input.is_action_pressed()` | `Input.IsActionPressed()` | GodotはInput Mapで定義、言語問わず同じ仕組み |
| `Rigidbody` (trigger) | `extends Area3D` | `: Area3D` | トリガー用途はArea3D |
| `OnTriggerEnter` | `body_entered.connect(func)` | `BodyEntered += Method` | C#はイベント構文 |
| `interface` | ダックタイピング (`has_method`) | `interface` | **C#最大の利点：型安全なインターフェース** |
| `abstract class` | 基底クラス + `push_error()` | `abstract class` / `virtual` | C#は言語レベルでabstract対応 |
| `Resources.Load<T>()` | `load()` / `preload()` | `GD.Load<T>()` | C#はジェネリクスでキャスト不要 |
| `Prefab` | `PackedScene (.tscn)` | `PackedScene (.tscn)` | 同じ。`Instantiate<T>()`でキャスト |
| `Instantiate()` | `scene.instantiate()` | `scene.Instantiate<T>()` | C#はジェネリクスで型付き |
| `SubclassSelector` | `@export var skill: SkillBase` (Resource継承) | `[Export] SkillBase _skill` ([GlobalClass] Resource) | Godotはインスペクタで派生クラスを選択可能 |
| `ScriptableObject` | `extends Resource` | `: Resource` + `[GlobalClass]` | Godot C#は`[GlobalClass]`属性が必要 |
| `Destroy(gameObject)` | `queue_free()` | `QueueFree()` | 同じ仕組み |
| `gameObject.SetActive(false)` | `visible = false` + `set_process(false)` | `Visible = false` + `SetProcess(false)` | Godotは表示と処理を個別に制御 |
| `[RequireComponent]` | なし（シーンで設定） | なし（シーンで設定） | Godotはシーンツリーで担保 |
| `GetComponent<T>()` | `get_node()` / `$NodeName` | `GetNode<T>()` | Godotはノードパスベース |
| `FindObjectOfType<T>()` | `get_tree().get_nodes_in_group()` | `GetTree().GetNodesInGroup()` | Godotはグループで検索が主流 |
| `tag == "Player"` | `body is Player` / `is_in_group("player")` | `body is Player` | C#はパターンマッチングで型安全 |
| `DOTween` | `create_tween()` | `CreateTween()` | Godot内蔵Tweenエンジン |
| `Coroutine` | `await` / Tween callback | `await` / Tween + `Callable.From()` | C#はCallableラッパーが必要 |
| `LayerMask` | `collision_layer` / `collision_mask` | `CollisionLayer` / `CollisionMask` | Godotはビットマスクで管理 |

### 実コード比較：IHitTarget

```
┌─────────────────────────────────────────────────────────────────────┐
│ Unity C#                                                            │
├─────────────────────────────────────────────────────────────────────┤
│ public interface IHitTarget {                                       │
│     bool Damage(int amount);                                        │
│ }                                                                   │
│ // 利用側                                                            │
│ if (collision.TryGetComponent<IHitTarget>(out var target))           │
│     target.Damage(10);                                              │
├─────────────────────────────────────────────────────────────────────┤
│ Godot GDScript                                                      │
├─────────────────────────────────────────────────────────────────────┤
│ # インターフェースなし → 基底クラス + ダックタイピング                    │
│ class_name IHitTarget                                               │
│ extends RefCounted                                                  │
│ func damage(_amount: int) -> bool:                                  │
│     push_error("must be overridden")                                │
│ # 利用側                                                             │
│ if body.has_method("damage"):                                       │
│     body.damage(10)                                                 │
├─────────────────────────────────────────────────────────────────────┤
│ Godot C#                                                            │
├─────────────────────────────────────────────────────────────────────┤
│ public interface IHitTarget {                                       │
│     bool Damage(int amount);                                        │
│ }                                                                   │
│ // 利用側 → Unityとほぼ同じ！                                         │
│ if (body is IHitTarget target)                                      │
│     target.Damage(10);                                              │
└─────────────────────────────────────────────────────────────────────┘
```

### 実コード比較：スキルシステム（SubclassSelector相当）

```
┌─────────────────────────────────────────────────────────────────────┐
│ Unity C#                                                            │
├─────────────────────────────────────────────────────────────────────┤
│ [SerializeReference, SubclassSelector]                              │
│ private ISkill _skill;  // インスペクタで具象クラス選択                  │
├─────────────────────────────────────────────────────────────────────┤
│ Godot GDScript                                                      │
├─────────────────────────────────────────────────────────────────────┤
│ @export var _skill: SkillBase  # Resource継承でインスペクタ選択         │
├─────────────────────────────────────────────────────────────────────┤
│ Godot C#                                                            │
├─────────────────────────────────────────────────────────────────────┤
│ [Export] private SkillBase _skill;  // [GlobalClass] Resourceで選択   │
└─────────────────────────────────────────────────────────────────────┘
```

**ポイント**: Unity経験者にとって、Godot C#は**ほぼ同じ設計パターンがそのまま使える**。GDScriptの場合はダックタイピングやResourceベースの代替パターンに慣れる必要がある。

---

## 2. GDScript vs C# 詳細比較

### 2.1. 言語の基本特性

| 項目 | GDScript | C# |
|------|----------|-----|
| 型システム | 動的型付け（型ヒント任意） | 静的型付け（厳密） |
| パラダイム | スクリプト言語、ダックタイピング | オブジェクト指向、インターフェース |
| 実行速度 | インタプリタ（4.0でバイトコードコンパイル） | JIT/AOTコンパイル（高速） |
| IDE統合 | Godotエディタ内蔵エディタ | Visual Studio / Rider / VS Code |
| デバッグ | Godotエディタ内蔵デバッガ | Visual Studio等の本格デバッガ |

---

### 2.2. インターフェースの違い

### GDScript: ダックタイピングで疑似インターフェース
```gdscript
# インターフェースという概念がないため、基底クラスで代用
class_name IHitTarget
extends RefCounted

func damage(_amount: int) -> bool:
    push_error("IHitTarget.damage() must be overridden")
    return false

# 利用側はhas_method()でチェック
if body.has_method("damage"):
    body.damage(10)
```

### C#: 言語ネイティブのインターフェース
```csharp
public interface IHitTarget
{
    bool Damage(int amount);
    int GetGeneratorId();
    // ...コンパイル時に実装を強制
}

// 利用側は型チェック
if (body is IHitTarget target)
    target.Damage(10);
```

**ポイント**: C#では**コンパイル時に型安全性が保証**される。GDScriptのダックタイピングは柔軟だが、メソッド名のタイポが実行時まで検出できない。

---

### 2.3. Export変数とプロパティ

### GDScript
```gdscript
@export var _max_hit_point: int = 100
@export var _skill_list: Array[SkillBase] = []
```

### C#
```csharp
[Export] private int _maxHitPoint = 100;
[Export] private Godot.Collections.Array<SkillBase> _skillList = new();
```

**注意点**: C#ではGodotのコレクション型（`Godot.Collections.Array<T>`）を使う必要がある。`System.Collections.Generic.List<T>`はExportに対応しない。

---

### 2.4. シグナル接続

### GDScript
```gdscript
func _ready() -> void:
    body_entered.connect(_on_body_entered)

func _on_body_entered(body: Node3D) -> void:
    pass
```

### C#
```csharp
public override void _Ready()
{
    BodyEntered += OnBodyEntered;
}

private void OnBodyEntered(Node3D body)
{
}
```

**ポイント**: C#はC#イベント構文（`+=`）でシグナルに接続できる。タイプセーフで直感的。

---

### 2.5. Tween（アニメーション）

### GDScript
```gdscript
var tween := create_tween()
tween.tween_property(self, "global_position", end_pos, _move_speed)
tween.tween_method(
    func(t: float):
        var angle := t * TAU
        global_transform.basis = start_basis.rotated(rotation_axis, -angle),
    0.0, 1.0, _move_speed
)
tween.tween_callback(func():
    _is_moving = false
)
```

### C#
```csharp
var tween = CreateTween();
tween.TweenProperty(this, "global_position", endPos, _moveSpeed);
tween.TweenMethod(Callable.From<float>((float t) =>
{
    var angle = t * Mathf.Tau;
    GlobalTransform = new Transform3D(
        startBasis.Rotated(rotationAxis, -angle), GlobalPosition);
}), 0.0f, 1.0f, _moveSpeed);
tween.TweenCallback(Callable.From(() =>
{
    _isMoving = false;
}));
```

**ポイント**: C#ではラムダ式をCallableに変換する必要がある。GDScriptの方がラムダ記法がシンプル。

---

### 2.6. 静的関数（Builderパターン）

### GDScript
```gdscript
static func builder(attack_power: int, speed: float, ...) -> Bullet:
    var bullet_scene: PackedScene = load("res://scenes/bullet.tscn")
    var bullet: Bullet = bullet_scene.instantiate() as Bullet
    # ...
    return bullet
```

### C#
```csharp
public static Bullet Builder(int attackPower, float speed, ...)
{
    var bulletScene = GD.Load<PackedScene>("res://scenes/bullet.tscn");
    var bullet = bulletScene.Instantiate<Bullet>();
    // ...
    return bullet;
}
```

**ポイント**: ほぼ同じ構文。C#の`GD.Load<T>()`はジェネリクスでキャスト不要。

---

### 2.7. 物理空間クエリ

### GDScript
```gdscript
var space_state := executor.get_world_3d().direct_space_state
var query := PhysicsShapeQueryParameters3D.new()
var shape := SphereShape3D.new()
shape.radius = 0.3
query.shape = shape
query.exclude = [executor.get_rid()]
var results := space_state.intersect_shape(query)
```

### C#
```csharp
var spaceState = executor.GetWorld3D().DirectSpaceState;
var query = new PhysicsShapeQueryParameters3D();
var shape = new SphereShape3D();
shape.Radius = 0.3f;
query.Shape = shape;
query.Exclude = new Godot.Collections.Array<Rid> { executor.GetRid() };
var results = spaceState.IntersectShape(query);
```

**ポイント**: APIはほぼ1:1対応。C#ではExcludeに`Godot.Collections.Array<Rid>`が必要。

---

## 3. パフォーマンス比較

| 項目 | GDScript | C# |
|------|----------|-----|
| 起動時間 | 高速 | .NETランタイム初期化が必要 |
| 実行速度 | 遅い（インタプリタ） | 高速（JIT/AOT） |
| メモリ使用量 | 軽量 | .NETランタイム分多い |
| ビルドサイズ | 小さい | .NETランタイム含む（大きい） |
| ホットリロード | 対応 | 制限あり |

**結論**: 小規模プロジェクトやプロトタイプはGDScript、パフォーマンスが重要な大規模プロジェクトはC#が向いている。

---

## 4. エコシステムと開発体験

| 項目 | GDScript | C# |
|------|----------|-----|
| 学習コスト | 低い（Python風） | 中〜高（C#経験者は低い） |
| エディタ補完 | Godotエディタ内で完結 | 外部IDE推奨（Rider/VS） |
| NuGetパッケージ | 使えない | 使える |
| ユニットテスト | GdUnit4等 | NUnit/xUnit等 |
| コード共有 | Godot専用 | サーバーサイドと共有可能 |
| コミュニティ | 大きい（Godotデフォルト） | 成長中（Unity移行者） |

---

## 5. このプロジェクトでの所感

### GDScriptの良い点
- **ラムダ式がシンプル**：Tweenのコールバック等が簡潔に書ける
- **ダックタイピングが便利**：`has_method()`で柔軟に型チェックできる
- **ファイル数が少ない**：インターフェースファイル不要、enumも1ファイルで済む
- **学習コストが低い**：Godot初心者にとって取っ付きやすい

### C#の良い点
- **型安全性**：インターフェースにより**コンパイル時にエラー検出**
- **リファクタリングが安全**：IDEの支援でメソッド名変更等が確実
- **大規模開発に向く**：名前空間、アクセス修飾子による厳密な設計が可能
- **既存資産の活用**：NuGetパッケージ、サーバーとのコード共有
- **デバッグ体験**：Visual Studio/Riderの高度なデバッグ機能

### 推奨
- **プロトタイプ・小規模** → GDScript
- **チーム開発・大規模・パフォーマンス重視** → C#
- **Unity経験者** → C#（慣れた言語で即戦力）
