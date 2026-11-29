using Godot;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

public partial class PlayerController : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export] Camera2D playerCamera;
	[Export] float speed = 200;
	[Export] Ability[] abilities;
	[Export] float scrollSpeed = 1.05f;
	[Export] World world;
	int activeAbility;

	

	public override void _Ready()
	{
		
	}

	public override void _Input(InputEvent @event) {
		String action = GetEventAction(@event);
		//GD.Print(action);
		switch (action)
		{
			case "UseAbility": HandleAbility();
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

	public void _onAbilityButton1Toggled(bool toggledOn)
	{
		if (toggledOn)
		{
			GD.Print("Button1 toggled on");
			activeAbility = 0;
		}
		else
		{
			GD.Print("Button1 Toggled off");
		}
		GD.Print(activeAbility);
	}
	public void _onAbilityButton2Toggled(bool toggledOn)
	{
		if (toggledOn)
		{
			GD.Print("Button2 toggled on");
			activeAbility = 1;
		}
		else
		{
			GD.Print("Button2 Toggled off");
		}
		GD.Print(activeAbility);
	}
	public void _onAbilityButton3Toggled(bool toggledOn)
	{
		if (toggledOn)
		{
			GD.Print("Button3 toggled on");
			activeAbility = 2;
		}
		else
		{
			GD.Print("Button3 Toggled off");
		}
		GD.Print(activeAbility);
	}
	public void _onAbilityButton4Toggled(bool toggledOn)
	{
		if (toggledOn)
		{
			GD.Print("Button4 toggled on");
			activeAbility = 3;
		}
		else
		{
			GD.Print("Button4 Toggled off");
		}
		GD.Print(activeAbility);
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
	}



    private void HandleAbility()
    {
    	Vector2 mouseIndex = GetMouseIndex();
		switch (abilities[activeAbility].abilityType)
		{
			case Ability.AbilityType.HURT : HandleHurt(mouseIndex);
			break;
			case Ability.AbilityType.SHIELD : handleShield(mouseIndex);
			break; 
			case Ability.AbilityType.SPAWN : HandleSpawn(mouseIndex);
			break; 
			case Ability.AbilityType.ORDER : HandleOrder(mouseIndex);
			break; 
		}
		
		
		
		
    }

    private void HandleOrder(Vector2 mouseIndex)
    {
        throw new NotImplementedException();
    }


    private void HandleSpawn(Vector2 mouseIndex)
    {
        throw new NotImplementedException();
    }


    private void handleShield(Vector2 mouseIndex)
    {
        throw new NotImplementedException();
    }


    private void HandleHurt(Vector2 mouseIndex)
    {
		int minY = Mathf.Clamp((int) mouseIndex.Y - (int) abilities[activeAbility].areaOfEffect,0,99);
		int maxY = Mathf.Clamp((int) mouseIndex.Y + (int) abilities[activeAbility].areaOfEffect,0,99);
		int minX = Mathf.Clamp((int) mouseIndex.X - (int) abilities[activeAbility].areaOfEffect,0,99);
		int maxX = Mathf.Clamp((int) mouseIndex.X + (int) abilities[activeAbility].areaOfEffect,0,99);
        for (int j = minY; j < maxY; j++)
		{
			for (int i = minX; i < maxX; i++)
			{
				int index = world.grid.convertIndex(i,j);
				if (world.grid.unitPosition[index]!=-1)
				{
					int unitIndex = world.grid.unitPosition[index];
					world.Kill(world.units[unitIndex]) ;
					GD.Print("killed cell at X: "+ i + "Y: "+ j);
				}
			}
		}
    }


    private Vector2 GetMouseIndex()
    {
        Vector2 clickposition = playerCamera.Position + GetGlobalMousePosition();
        clickposition.X = Mathf.Round(clickposition.X / 64);
        clickposition.Y = Mathf.Round(clickposition.Y / 64);
        GD.Print("ClickPosition: " + clickposition);
		return clickposition;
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
