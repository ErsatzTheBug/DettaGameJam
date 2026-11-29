using Godot;
using System;
using System.Collections.Generic;
using System.Runtime;

public partial class World : Node2D
{
    [Export] public LogicGrid grid;

    [Export] public Texture2D neutralTexture;
    [Export] public Texture2D playerTexture;
    [Export] public Texture2D enemyTexture;

    [Export] public float playerSpeed = 0.8f;
    [Export] public float enemySpeed = 1f;

    [Export] public float enemyAggression = 2f;
    [Export] public float playerAggression = 1f;

    [Export] public int neutralPercent = 50;

    [Export] public DistanceField neutralField;
    [Export] public DistanceField playerField;
    [Export] public DistanceField enemyField;
    [Export] public Label endLabel;
    [Signal] public delegate void EndscreenEventHandler();

    //win/lose condition
    public int playerCount, enemyCount;

    public bool gameOver;
    float timeLeft;


    public List<Unit> units = new();

    Dictionary<Faction, Texture2D> textures = new();

    //new
    static readonly (int x, int y)[] directions = { (1, 0), (-1, 0), (0, 1), (0, -1) };
    const double tickLength = 0.125; // 8 ticks per sec
    double tickTimer;
    int tick;
    bool neutralDirty = true; //recalc neutral field

    List<int> sources = new();
    List<int> order = new();
    Random rng = new();
    //end

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {

        textures[Faction.Neutral] = MakeTexture(new Color(0.6f, 0.6f, 0.6f), grid.cellSize);
        //textures[Faction.Player] = MakeTexture(new Color(0.2f, 0.5f, 1.0f), grid.cellSize);
        textures[Faction.Enemy] = MakeTexture(new Color(1.0f, 0.3f, 0.3f), grid.cellSize);
        //textures[Faction.PlayerShield] = MakeTexture(new Color(0.2f, 0.5f, 0.5f), grid.cellSize);
        textures[Faction.EnemyShield] = MakeTexture(new Color(1.0f, 0.3f, 0.7f), grid.cellSize);
        textures[Faction.Player] = Cut(playerTexture,0);
        textures[Faction.PlayerShield] = Cut(playerTexture,1);
        textures[Faction.Enemy] = Cut(enemyTexture,0);
        textures[Faction.EnemyShield] = Cut(enemyTexture,1);
        int neutralAmount = (int)((grid.width * grid.height) * (neutralPercent / 100f));
        for (int i = 0; i < neutralAmount; i++)
        {
            SpawnUnit(Faction.Neutral);
        }
        SpawnUnit(Faction.Player);
        SpawnUnit(Faction.Enemy);


        for (int i = 0; i < units.Count; i++)
        {
            order.Add(i);
        }

        //win/lose
        
    }

    //temp. create placeholder image
    static Texture2D MakeTexture(Color color, int cellSize)
    {
        var img = Image.CreateEmpty(cellSize, cellSize, false, Image.Format.Rgba8);
        img.FillRect(new Rect2I(2, 2, cellSize - 4, cellSize - 4), color);
        return ImageTexture.CreateFromImage(img);
    }

    void SpawnUnit(Faction faction)
    {
        int x, y, cell;
        do
        {
            x = GD.RandRange(0, grid.width - 1);
            y = GD.RandRange(0, grid.height - 1);
            cell = grid.convertIndex(x, y);
        } while (grid.unitPosition[cell] != -1);

        var sprite = new Sprite2D
        {
            Texture = textures[faction],
            Centered = false,
            Position = new Vector2(x * grid.cellSize, y * grid.cellSize)

        };
        AddChild(sprite);

        var unit = new Unit
        {
            id = units.Count,
            cell = cell,
            faction = faction,
            Sprite = sprite
        };
        units.Add(unit);
        grid.unitPosition[cell] = unit.id;
        
        addUnitCount(unit.faction, 1);
        if(faction != Faction.Neutral)
        {
            //grid.mapPainter.PaintTile(cell,faction);
        }

    }

    public void SpawnUnitAtPos(int x, int y)
    {
        
        int index = grid.convertIndex(x,y);
        if (grid.unitPosition[index]!=-1)
        {
            return;
        }
        Sprite2D sprite = new Sprite2D
        {
            Texture = textures[Faction.Neutral],
            Centered = false,
            Position = new Vector2(x*grid.cellSize, y*grid.cellSize)
        };
        AddChild(sprite);
        Unit unit = new Unit
        {
            id = units.Count,
            cell = index,
            faction = Faction.Neutral,
            Sprite = sprite
        };
        units.Add(unit);
        order.Add(unit.id);
        grid.unitPosition[index] = unit.id; 

        neutralDirty = true;
        addUnitCount(unit.faction,1);
    }

    public override void _Process(double delta)
    {



        tickTimer += delta;
        while (tickTimer >= tickLength)
        {
            tickTimer -= tickLength;
            Tick();
        }

        //smooth sprite movement
        float step = (float)(grid.cellSize / tickLength * 1.2 * delta);
        foreach (var unit in units)
        {
            if (!unit.Alive) continue;
            var target = new Vector2((unit.cell % grid.width) * grid.cellSize, (unit.cell / grid.width) * grid.cellSize);
            unit.Sprite.Position = unit.Sprite.Position.MoveToward(target, step);
        }
    }

    void Tick()
    {
        if(gameOver) return;

        tick++;

        if (neutralDirty)
        {
            RebuildField(neutralField, Faction.Neutral);
            neutralDirty = false;
        }
        RebuildField(playerField, Faction.Player);
        RebuildField(enemyField, Faction.Enemy);

        for (int i = order.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (order[i], order[j]) = (order[j], order[i]);

        }

        foreach (int i in order)
        {
            var unit = units[i];
            if (!unit.Alive || unit.faction == Faction.Neutral || tick < unit.ActiveFromTick)
            {
                continue;
            }

            unit.Charge += SpeedOf(unit.faction);
            if (unit.Charge < 1f) continue;
            unit.Charge -= 1f;

            Act(unit);
        }
        CheckEnd();
        
    }

    void RebuildField(DistanceField field, Faction faction)
    {
        sources.Clear();
        foreach (var unit in units)
        {
            if (unit.Alive && unit.faction == faction) sources.Add(unit.cell);
        }
        field.Compute(sources);
    }

    //choose what action to perform
    void Act(Unit unit)
    {
        int x = unit.cell % grid.width, y = unit.cell / grid.width;
        int neutralTarget = -1;

        //check the (neighbor)hood
        foreach (var direction in directions)
        {
            int nx = x + direction.x, ny = y + direction.y;
            if (!grid.InBounds(nx, ny)) continue;

            int id = grid.unitPosition[grid.convertIndex(nx, ny)];
            if (id == -1) continue;

            var other = units[id];
            if (other.faction == Faction.Neutral)
            {
                neutralTarget = id;
            }
            else if (other.faction != unit.faction)
            {
                Kill(unit);
                Kill(other);
                return;
            }
        }

        //infect
        if (neutralTarget != -1)
        {
            Infect(units[neutralTarget], unit.faction);
            return;
        }

        //move

        DistanceField enemyTargetField = (unit.faction == Faction.Player) ? enemyField : playerField;

        int distanceNeutral = neutralField.distance[unit.cell];
        int distanceEnemy = enemyTargetField.distance[unit.cell];

        bool neutralReachable = distanceNeutral != int.MaxValue;
        bool enemyReachable = distanceEnemy != int.MaxValue;

        if (!neutralReachable && !enemyReachable) return;

        bool chaseEnemy = !neutralReachable || (enemyReachable && distanceEnemy <= distanceNeutral * AggressionOf(unit.faction));


        if (chaseEnemy | unit.isRampaged)
        {
            MoveDownhill(unit, enemyTargetField);
        }
        else
        {
            MoveDownhill(unit, neutralField);
        }

    }

    void MoveDownhill(Unit unit, DistanceField field)
    {
        int x = unit.cell % grid.width, y = unit.cell / grid.width;
        int best = -1;
        int bestVal = field.distance[unit.cell];
        int ties = 0;

        foreach (var direction in directions)
        {
            int nx = x + direction.x, ny = y + direction.y;
            if (!grid.InBounds(nx, ny)) continue;

            int n = grid.convertIndex(nx, ny);
            if (grid.wallPosition[n] || grid.unitPosition[n] != -1) continue;

            int v = field.distance[n];
            if (v < bestVal)
            {
                bestVal = v;
                best = n;
                ties = 1;
            }
            else if (v == bestVal && best != -1)
            {
                ties++;
                if (rng.Next(ties) == 0) best = n;
            }
        }
        if (best != -1) MoveUnit(unit, best);
    }
    //make sure this is added everywhere where units are created or destroyed
    //ie kill, infect
    void addUnitCount(Faction f, int amount)
    {
        if(f == Faction.Player) playerCount += amount;
        else if(f == Faction.PlayerShield) playerCount += amount;
        else if(f == Faction.Enemy) enemyCount += amount;
        else if(f == Faction.EnemyShield) enemyCount += amount;
    }

    public void Kill(Unit unit)
    {
        if(!unit.Alive)
        {
            return;
        }
        if (unit.hasShield)
        {
            unit.hasShield = false;
            unit.Sprite.Texture = textures[unit.faction];
            return;
        }

        unit.Alive = false;
        grid.unitPosition[unit.cell] = -1;
        unit.Sprite.QueueFree();
        addUnitCount(unit.faction, -1);

    }

    public void _onUnitGainsShield(Unit unit)
    {
        unit.hasShield = true;
        if (unit.faction==Faction.Player)
        {
            unit.Sprite.Texture = textures[Faction.PlayerShield];
        }
        else if(unit.faction==Faction.Enemy)
        {
            unit.Sprite.Texture = textures[Faction.EnemyShield];
        }
    }

    public void RampageUnit(Unit unit)
    {
        unit.isRampaged = true;
    }

    void Infect(Unit target, Faction faction)
    {
        target.faction = faction;
        target.Sprite.Texture = textures[faction];
        target.ActiveFromTick = tick + 1;
        neutralDirty = true;
        addUnitCount(faction,1);
        //grid.mapPainter.PaintTile(target.cell, faction);
    }

    void MoveUnit(Unit unit, int newCell)
    {
        grid.unitPosition[unit.cell] = -1;
        grid.unitPosition[newCell] = unit.id;
        unit.cell = newCell;
        //grid.mapPainter.PaintTile(newCell, unit.faction);
    }

    float AggressionOf(Faction faction)
    {
        if (faction == Faction.Enemy)
        {
            return enemyAggression;
        }
        else
        {
            return playerAggression;
        }
    }

    float SpeedOf(Faction f)
    {
        if (f == Faction.Enemy)
        {
            return enemySpeed;
        }
        else
        {
            return playerSpeed;
        }
    }

    void CheckEnd()
    {
        if(playerCount == 0)
        {
            endLabel.Visible = true;
            gameOver = true;
        } 
        else if(enemyCount == 0)
        {
          //EmitSignal(SignalName.Endscreen); 
          endLabel.Visible = true;
          gameOver = true;
        } 
    
    }

    Texture2D Cut(Texture2D sheet, int index) => new AtlasTexture
    {
        Atlas = sheet,
        Region = new Rect2(index * grid.cellSize, 0, grid.cellSize, grid.cellSize)
    };






    
}
