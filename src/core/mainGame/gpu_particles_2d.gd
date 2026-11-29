extends GPUParticles2D
@onready var blim: AudioStreamPlayer2D =	$World/EffectRoot/GPUParticles2D/AudioStreamSparkle


# Called when the node enters the scene tree for the first time.
func _ready() -> void:
    pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
    pass

func _on_emmision_trigger(active: bool, area_position: Vector2 = Vector2.ZERO, area_size: Vector2 = Vector2(100, 100)) -> void:
    if not active:
        emitting = false
        return

    # Move the emitter to the target position
    global_position = area_position

    # Access and resize the emission shape
    var mat := process_material as ParticleProcessMaterial
    if mat:
        mat.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_BOX
        # Box extents use half-sizes (distance from center to edge)
        mat.emission_box_extents = Vector3(area_size.x / 2.0, area_size.y / 2.0, 0.0)

        emitting = true
        blim.play()
        
