using Godot;
using System;
using System.Collections.Generic;
using System.Xml.XPath;

public partial class MainGame : Node
{
	static readonly (int x, int y)[] directions = { (1, 0), (-1,0), (0,1), (0, -1)};

	const double tickLength = 0.125; // 8 ticks per sec
	double tickTimer;
	int tick;
	bool neutralDirty = true;

	DistanceField neutralField, playerField, enemyField;
	List<int> sources = new();
	List<int> order = new();
	Random rng = new();

	static float SpeedOf(Faction f)
	{
		if(f == Faction.Enemy)
		{
			return 1.2f;
		}
		else
		{
			return 1f;
		}
	}
}
