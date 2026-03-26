## HitPointGauge - 対象のIHitTargetのHitPointを可視化する
class_name HitPointGauge
extends Control

## HPバーの背景
@onready var _bg: ColorRect = $Background
## HPバーの前景（FillAmount相当）
@onready var _fill: ColorRect = $Background/Fill

## 追跡対象
var _target: Node3D = null

## カメラ参照
var _camera: Camera3D = null

## ゲージの幅
var _gauge_width: float = 60.0


## セットアップ：追跡対象を設定する
func setup(target: Node3D) -> void:
	_target = target


func _ready() -> void:
	# カメラをキャッシュ
	_camera = get_viewport().get_camera_3d()

	# サイズ設定
	custom_minimum_size = Vector2(_gauge_width, 8)
	size = Vector2(_gauge_width, 8)


func _process(_delta: float) -> void:
	if _target == null:
		return

	# 対象のオブジェクトが非活性化している場合、自分自身も非活性化する
	if not _target.visible:
		visible = false
		return

	# カメラ更新
	if _camera == null:
		_camera = get_viewport().get_camera_3d()
		if _camera == null:
			return

	# 対象のHeadPosを取得し、射影変換して2D座標にし、自分の位置をそれに合わせる
	var head_pos: Vector3 = Vector3.ZERO
	if _target.has_method("get_head_pos"):
		head_pos = _target.get_head_pos()
	else:
		head_pos = _target.global_position + Vector3(0, 1.2, 0)

	# カメラの背面にいる場合は非表示
	if not _camera.is_position_behind(head_pos):
		var screen_pos := _camera.unproject_position(head_pos)
		global_position = screen_pos - Vector2(_gauge_width / 2.0, 0)
		visible = true
	else:
		visible = false

	# HPバーのFillAmountを更新
	if _target.has_method("get_hit_point") and _target.has_method("get_max_hit_point"):
		var max_hp: int = _target.get_max_hit_point()
		var current_hp: int = _target.get_hit_point()
		var fill_ratio := float(current_hp) / float(max_hp) if max_hp > 0 else 0.0
		if _fill != null:
			_fill.size = Vector2(_gauge_width * fill_ratio, 6)
