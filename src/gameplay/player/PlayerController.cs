using Godot;
using System;

public partial class PlayerController : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] Camera2D playerCamera;
	[Export] float Speed;
	[Export] Ability[] abilities;


	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

		HandleMovement(delta);

		if (Input.IsActionJustPressed("useAbility"))
		{
			handleAbility();
		}

	}

    private void handleAbility()
    {
        throw new NotImplementedException();
    }


    private void HandleMovement(double delta)
    {

        Vector2 position = Position;

		// Get the input direction and handle the movement/deceleration.
		Vector2 direction = Input.GetVector("inputLeft", "inputRight", "inputUp", "inputDown");
		
		if (direction != Vector2.Zero)
		{
			position += direction * Speed;
		}

		Position = position;

    }

}
