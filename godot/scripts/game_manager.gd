## GameManager - ゲームの進行管理
class_name GameManager
extends Node3D

## プレイヤー参照
@export var _player: Player

## リザルト表示
@export var _result: Result

## 敵リスト
var _enemies: Array[EnemyBase] = []

## ゲーム終了フラグ
var _is_game_over: bool = false

## HPゲージリスト
var _hp_gauges: Array[HitPointGauge] = []


func _ready() -> void:
	# PlayerとEnemyをシーンから検索する
	if _player == null:
		_player = _find_node_by_class("Player") as Player

	# Enemyは複数体いる
	_enemies = []
	for node in get_tree().get_nodes_in_group("enemy"):
		if node is EnemyBase:
			_enemies.append(node)

	# PlayerとEnemyそれぞれのHitPointGaugeを生成する
	var hp_gauge_scene: PackedScene = load("res://scenes/hit_point_gauge.tscn")
	if hp_gauge_scene != null:
		# Canvas（CanvasLayer）を取得
		var canvas: CanvasLayer = _find_node_by_class("CanvasLayer") as CanvasLayer
		if canvas == null:
			canvas = CanvasLayer.new()
			add_child(canvas)

		# プレイヤーのHPゲージ
		var player_gauge: HitPointGauge = hp_gauge_scene.instantiate() as HitPointGauge
		canvas.add_child(player_gauge)
		player_gauge.setup(_player)
		_hp_gauges.append(player_gauge)

		# 敵のHPゲージ
		for enemy in _enemies:
			var enemy_gauge: HitPointGauge = hp_gauge_scene.instantiate() as HitPointGauge
			canvas.add_child(enemy_gauge)
			enemy_gauge.setup(enemy)
			_hp_gauges.append(enemy_gauge)


func _process(_delta: float) -> void:
	if _is_game_over:
		return

	# 死亡チェック：Enemyを先にチェック
	var all_enemies_dead := true
	for enemy in _enemies:
		if enemy.visible and enemy.check_dead():
			enemy.visible = false
			enemy.set_process(false)
			enemy.set_physics_process(false)
		if enemy.visible:
			all_enemies_dead = false

	# Playerの死亡チェック
	var player_dead := false
	if _player != null and _player.check_dead():
		_player.visible = false
		_player.set_process(false)
		_player.set_physics_process(false)
		player_dead = true

	# 勝敗判定
	if all_enemies_dead and player_dead:
		# 引き分け
		_show_result("Draw")
	elif all_enemies_dead:
		# プレイヤーの勝ち
		_show_result("Player Wins!")
	elif player_dead:
		# ゲームオーバー
		_show_result("Game Over")


func _show_result(message: String) -> void:
	_is_game_over = true
	if _result != null:
		_result.show_result(message)


func _find_node_by_class(class_name_str: String) -> Node:
	return _find_node_recursive(get_tree().root, class_name_str)


func _find_node_recursive(node: Node, class_name_str: String) -> Node:
	if node.get_class() == class_name_str or (node.get_script() and node.get_script().get_global_name() == class_name_str):
		return node
	for child in node.get_children():
		var found := _find_node_recursive(child, class_name_str)
		if found != null:
			return found
	return null
