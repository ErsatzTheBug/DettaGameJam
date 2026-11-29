extends Node2D
@onready var label: Label = $MenuBackground/Title
@onready var start: Button = $MenuBackground/Start
@onready var close: Button = $MenuBackground/Close
@onready var options: Button = $MenuBackground/Options
@onready var options2: Control = $Options2
@onready var op_label: Label = $Options2/op_label

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass

func _on_start_pressed() -> void:
	print("Start was pressed")
	get_tree().change_scene_to_file("res://src/core/mainGame/MainGame.tscn") #pls change later
	


func _on_options_pressed() -> void:
	print("Options was pressed")
	label.visible = false
	start.visible = false
	options.visible = false
	close.visible = false
	options2.visible = true
	


func _on_close_pressed() -> void:
	print("Close was pressed")
	get_tree().quit()


func _on_back_pressed() -> void:
	label.visible = true
	start.visible = true
	options.visible = true
	close.visible = true
	options2.visible = false
