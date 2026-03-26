## Result - ゲームの結果表示をする
class_name Result
extends Control

## 結果テキスト
@onready var _label: Label = $Label


func _ready() -> void:
	# Awakeで非表示にしておく
	visible = false


## リザルトを表示する
func show_result(message: String) -> void:
	visible = true
	if _label != null:
		_label.text = message
