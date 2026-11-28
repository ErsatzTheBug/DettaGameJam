using Godot;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public class DistanceField
{
	readonly LogicGrid grid;
	public readonly int[] distance;
	readonly int[] queue;
	static readonly (int x,int y)[] dirs = { (-1,0), (-1,0), (0,1), (0, -1) };

	public DistanceField(LogicGrid grid)
	{
		this.grid = grid;
		distance = new int[grid.width * grid.height];
		queue = new int[grid.width * grid.height];
	}

	public void Compute(List<int> sources)
	{
		Array.Fill(distance, int.MaxValue);
		int head = 0, tail = 0;

		foreach( int s in sources)
		{
			distance[s] = 0;
			queue[tail++] = s;
		}

		while(head < tail)
		{
			int current = queue[head++];
			int x = current % grid.width;
			int y = current / grid.width;

			foreach(var d in dirs)
			{
				int nx = x + d.x, ny = y + d.y;
				if(!grid.InBounds(nx,ny)) continue;

				int n = grid.convertIndex(nx,ny);
				if (grid.wallPosition[n] || distance[n] != int.MaxValue) continue;

				distance[n] = distance[current] + 1;
				queue[tail++] = n;
			}
		}

		
	}

	public int BestNeighbor(int cell)
	{
		int x = cell % grid.width;
		int y = cell / grid.width;
		int best = -1;
		int bestVal = distance[cell];

		foreach(var d in dirs)
		{
			int nx = x + d.x, ny = y + d.y;
			if(!grid.InBounds(nx,ny)) continue;

			int n = grid.convertIndex(nx,ny);
			if (distance[n] < bestVal)
			{
				bestVal = distance[n];
				best = n;
			}
		}
		return best;
	}

	
}
