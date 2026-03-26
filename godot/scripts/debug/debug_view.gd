## DebugView - 各種デバッグパラメータをOnGUIで表示する
class_name DebugView
extends Control

## デバッグラベル
var _label: Label


func _ready() -> void:
	# 画面左上にラベルを作成
	_label = Label.new()
	_label.position = Vector2(10, 10)
	_label.add_theme_color_override("font_color", Color.WHITE)
	add_child(_label)


func _process(_delta: float) -> void:
	# 現在のシーン名を表示
	var scene_name := ""
	if get_tree().current_scene != null:
		scene_name = get_tree().current_scene.name
	_label.text = "Scene: %s" % scene_name
