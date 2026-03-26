## CellList - ステージのセルの種類を定義するENUM
class_name CellList
extends RefCounted

enum Type {
	INVALID_CELL = 0,  ## 無効なセル
	NORMAL_FIELD = 1,  ## 通常地面 - 全てのセルと隣接可能。移動可能。
	SHIELD_BLOCK = 2,  ## シールドブロック - 通常地面と隣接する。移動不可能。
	SWAMP = 3,         ## 沼地 - 通常地面、沼地と隣接可能。移動可能。
}
