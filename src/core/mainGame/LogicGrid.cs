using Godot;
using System;

public enum Faction { Neutral, Player, Enemy, PlayerShield, EnemyShield}


public partial class LogicGrid : Node2D
{
    [Export] public int width, height, cellSize;
    [Export] public MapPainter mapPainter;

    public bool[] wallPosition;
    public int[] unitPosition;


    public override void _Ready()
    {
            
            wallPosition = new bool[width * height];
            unitPosition = new int[width * height];
            Array.Fill(unitPosition, -1);
    }

    public int convertIndex(int x, int y)
    {
        return y * width + x;
    }

    public bool InBounds(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

}
