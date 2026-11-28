using Godot;
using System;
using System.Diagnostics;

public partial class PlayerController : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] Camera2D playerCamera;
	[Export] float speed = 200;
	[Export] Ability[] abilities;
	[Export] float scrollSpeed = 1.0f;
	int activeAbility;

	

	public override void _Ready()
	{
	}

	public override void _Input(InputEvent @event) {
		String action = GetEventAction(@event);
		GD.Print(action);
		switch (action)
		{
			case "SwapAbility1" : activeAbility = 1;
				break;
			case "SwapAbility2" : activeAbility = 2;
				break;
			case "SwapAbility3" : activeAbility = 3;
				break;
			case "SwapAbility4" : activeAbility = 4;
				break;
			case "ScrollIn" : playerCamera.Zoom = new Vector2(playerCamera.Zoom.X * (scrollSpeed), playerCamera.Zoom.Y * (scrollSpeed));
				GD.Print("Scrolledin, new zoom ist"+playerCamera.Zoom);
				break;
			case "ScrollOut" : playerCamera.Zoom = new Vector2(playerCamera.Zoom.X / (scrollSpeed), playerCamera.Zoom.Y / (scrollSpeed));
				GD.Print("Scrolledout, new zoom ist"+playerCamera.Zoom);
				break;
			default: 
			break;
		}
	}

    public string GetEventAction(InputEvent @event)
    {
        foreach (String action in InputMap.GetActions())
		{
			if (@event.IsActionPressed(action))
			{
				return action;
			}
		}
		return "you breathed wrong";
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{

		HandleMovement(delta);
		HandleInput();
		
	}

    private void HandleInput()
    {
        if (Input.IsActionJustPressed("UseAbility"))
		{
			handleAbility();
		}
		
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
