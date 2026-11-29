extends AudioStreamPlayer2D

@export var min_pitch: float = 0.80
@export var max_pitch: float = 1.20

func _ready() -> void:
	finished.connect(_on_finished)
	play_randomized()

func play_randomized() -> void:
	# Ensure the node is still in the active scene before playing
	if not is_inside_tree():
		return
		
	pitch_scale = randf_range(min_pitch, max_pitch)
	play()

func _on_finished() -> void:
	play_randomized()

func _exit_tree() -> void:
	# Disconnect the signal first so stopping doesn't trigger anything unexpected
	if finished.is_connected(_on_finished):
		finished.disconnect(_on_finished)
	stop()
