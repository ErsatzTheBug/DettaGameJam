using Godot;
using System;
using System.Collections.Generic;

public partial class World : Node2D
{
	[Export] public LogicGrid grid;
	
	List<Unit> units = new();

	Dictionary<Faction, Texture2D> textures = new();
	Camera2D camera;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		textures[Faction.Neutral] = MakeTexture(new Color(0.6f, 0.6f, 0.6f), grid.cellSize);
		textures[Faction.Player]  = MakeTexture(new Color(0.2f, 0.5f, 1.0f), grid.cellSize);
		textures[Faction.Enemy]   = MakeTexture(new Color(1.0f, 0.3f, 0.3f), grid.cellSize);

		for(int i = 0; i < 1500;i++)
		{
			SpawnUnit(Faction.Neutral);
		}
		SpawnUnit(Faction.Player);
		SpawnUnit(Faction.Enemy);

		/*camera = new Camera2D
		{
			Position = new Vector2(gridWidth * cellSize/2f, gridHeiht * cellSize /2f),
			Zoom = new Vector2(0.15f,0.15f)
		};
		AddChild(camera); */
	}

	//temp. create placeholder image
	 static Texture2D MakeTexture(Color color, int cellSize)
	{
		var img = Image.CreateEmpty(cellSize,cellSize ,false, Image.Format.Rgba8);
		img.FillRect(new Rect2I(2, 2, cellSize - 4, cellSize- 4), color);
		return ImageTexture.CreateFromImage(img);
	}

	void SpawnUnit(Faction faction)
	{
		int x,y, cell;
		do
		{
			x = GD.RandRange(0, grid.width - 1);
			y = GD.RandRange(0, grid.height - 1);
			cell = grid.convertIndex(x,y);
		} while(grid.unitPosition[cell] != -1);

		var sprite = new Sprite2D
		{
			Texture = textures[faction],
			Centered = false,
			Position = new Vector2(x* grid.cellSize, y * grid.cellSize)
			
		};
		AddChild(sprite);

		var unit = new Unit
		{
			Cell = cell, faction = faction, Sprite = sprite
		};
		units.Add(unit);
		grid.unitPosition[cell] = units.Count - 1;

	}
	// camera control placeholder the previous frame.
	public override void _Process(double delta)
	{

	}
}
