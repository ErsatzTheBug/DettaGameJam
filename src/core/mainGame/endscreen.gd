extends Sprite2D
@onready var Screen : Sprite2D = $"."


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
    Screen.visible = false


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
    pass
    
func _on_Win() -> void:
    Screen.visible    
