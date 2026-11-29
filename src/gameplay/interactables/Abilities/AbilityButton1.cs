using Godot;
using System;

public partial class AbilityButton1 : TextureButton
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void _onToggled(bool isToggled)
	{
		Vector2 buttonOffset = new Vector2(0,30);

		if (isToggled)
		{
			OffsetTransformPosition -= buttonOffset;
		}
		else
		{
			OffsetTransformPosition += buttonOffset;
		}
		
	}
	public void _onButton1Disabled()
	{
		this.Disabled = true;
	}
	public void _onButton1Enabled()
	{
		this.Disabled = false;
	}
}
