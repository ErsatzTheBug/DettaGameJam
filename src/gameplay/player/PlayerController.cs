using Godot;
using System;

public partial class PlayerController : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] Camera2D playerCamera;
	[Export] float speed;
	[Export] Ability[] abilities;
	int activeAbility;


	public override void _Ready()
	{
	}

	public override void _Input(InputEvent @event) {
		if (@event.IsActionPressed("UseAbility"))
		{
			handleAbility();
		}
		switch (@event.AsText())
		{
			case "SwapAbility1" : activeAbility = 1;
				break;
			case "SwapAbility2" : activeAbility = 2;
				break;
			case "SwapAbility3" : activeAbility = 3;
				break;
			case "SwapAbility4" : activeAbility = 4;
				break;
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

		HandleMovement(delta);

		
	}

    private void handleAbility()
    {
		Vector2 mousePosition = GetGlobalMousePosition();
        
    }


    private void HandleMovement(double delta)
    {

        Vector2 position = Position;

		// Get the input direction and handle the movement/deceleration.
		Vector2 direction = Input.GetVector("inputLeft", "inputRight", "inputUp", "inputDown");
		
		if (direction != Vector2.Zero)
		{
			position += direction * (float)(speed * delta);
		}

		Position = position;

    }

}
