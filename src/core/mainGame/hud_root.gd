extends Control

@onready var pausemenu = $"../../PawseLayer/PawseRoot/PauseMenu"

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pausemenu.visible = false
	
	
func _on_esc_pressed()-> void:
	var pauseState = not get_tree().paused
	get_tree().paused = pauseState
	pausemenu.visible = pauseState	

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass
