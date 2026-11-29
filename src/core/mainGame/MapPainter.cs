using Godot;
using System;
using System.Collections;

public partial class MapPainter : Node2D
{
    [Export] public LogicGrid grid;
    [Export] public TileMapLayer background;
    [Export] public int tileSourceId = 0;
    [Export] public Vector2I neutralTile = new(0, 0);
    [Export] public Vector2I playerTile  = new(1, 0);
    [Export] public Vector2I enemyTile   = new(2, 0);
    


    Vector2I Tilefor(Faction f)
    {
        switch(f)
        {
            case Faction.Player:
            return playerTile;
            case Faction.Enemy:
            return enemyTile;
            default:
            return neutralTile;
        }
    }

    public override void _Ready()
    {
        //paint initial map
        for(int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                background.SetCell(new Vector2I(x,y), tileSourceId, neutralTile);
            }
        }
    }

    public void PaintTile(int cell, Faction faction)
    {
        background.SetCell(new Vector2I(cell % grid.width, cell / grid.width), tileSourceId, Tilefor(faction));
    }
        


}
