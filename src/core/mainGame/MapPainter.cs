using Godot;
using System;
using System.Collections;

public partial class MapPainter : Node2D
{
    [Export] public LogicGrid grid;
    [Export] public TileMapLayer ground;
    [Export] public TileMapLayer enemyOverlay;
    [Export] public int groundSourceId = 0;
    [Export] public int enemySourceId = 1;
    [Export] public Vector2I neutralGroundTile = new(0, 0);
    [Export] public Vector2I playerGroundTile  = new(0, 0);  // gleich = Spieler sieht aus wie neutral
    [Export] public Vector2I enemyTile         = new(0, 0);  // das einfarbige Violett-Tile

public override void _Ready()
{
    for (int y = 0; y < grid.height; y++)
        for (int x = 0; x < grid.width; x++)
            ground.SetCell(new Vector2I(x, y), groundSourceId, neutralGroundTile);
}

public void PaintTile(int cell, Faction faction)
{
    var pos = new Vector2I(cell % grid.width, cell / grid.width);
    switch (faction)
    {
        case Faction.Enemy:
        case Faction.EnemyShield:
            enemyOverlay.SetCell(pos, enemySourceId, enemyTile);
            break;
        case Faction.Player:
        case Faction.PlayerShield:
            enemyOverlay.EraseCell(pos);
            ground.SetCell(pos, groundSourceId, playerGroundTile);
            break;
        default:
            enemyOverlay.EraseCell(pos);
            ground.SetCell(pos, groundSourceId, neutralGroundTile);
            break;
    }
}
}
