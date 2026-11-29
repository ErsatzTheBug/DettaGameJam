using Godot;
using System;


//last minute AI slop, not used



// Zeichnet den Hintergrund: Gras als Boden, darüber Sand (Spieler) und Violett (Gegner).
// Autotiling per "Dual Grid": Die Overlay-Tiles sitzen um eine halbe Zelle versetzt auf den
// Zellecken. Jedes Overlay-Tile schaut auf die 4 Zellen um seine Ecke und wählt daraus das
// passende Tile aus dem 4x4-Atlas (Bitmaske: TL=1, TR=2, BL=4, BR=8 -> Tile (m % 4, m / 4)).
public partial class MapPainter : Node2D
{
    [Export] public LogicGrid grid;

    [Export] public Texture2D groundTexture;         // ground.png         (4x1, Variante 0 = schlicht)
    [Export] public Texture2D playerOverlayTexture;  // player_overlay.png (4x4)
    [Export] public Texture2D enemyOverlayTexture;   // enemy_overlay.png  (4x4)

    const int TilePx = 64;       // Kantenlänge der Tiles in den PNGs
    const int GroundVariants = 4;

    TileMapLayer groundLayer, playerLayer, enemyLayer;
    byte[] owner;                // pro Zelle: 0 = neutral, 1 = Spieler, 2 = Gegner

    public override void _Ready()
    {
        owner = new byte[grid.width * grid.height];

        float scale = (float)grid.cellSize / TilePx;
        var half = new Vector2(-grid.cellSize / 2f, -grid.cellSize / 2f);

        groundLayer = MakeLayer(groundTexture, GroundVariants, 1, Vector2.Zero, scale, -30);
        playerLayer = MakeLayer(playerOverlayTexture, 4, 4, half, scale, -20);
        enemyLayer  = MakeLayer(enemyOverlayTexture, 4, 4, half, scale, -10);

        // Boden: meistens das schlichte Tile, ab und zu eine Deko-Variante (feste Zufallsverteilung)
        for (int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                uint h = (uint)(y * grid.width + x) * 2654435761u;
                int variant = ((h >> 8) % 6 == 0) ? 1 + (int)((h >> 12) % (uint)(GroundVariants - 1)) : 0;
                groundLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(variant, 0));
            }
        }
    }

    TileMapLayer MakeLayer(Texture2D tex, int cols, int rows, Vector2 offset, float scale, int z)
    {
        var source = new TileSetAtlasSource
        {
            Texture = tex,
            TextureRegionSize = new Vector2I(TilePx, TilePx)
        };
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
                source.CreateTile(new Vector2I(x, y));

        var tileSet = new TileSet { TileSize = new Vector2I(TilePx, TilePx) };
        tileSet.AddSource(source, 0);

        var layer = new TileMapLayer
        {
            TileSet = tileSet,
            Position = offset,
            Scale = new Vector2(scale, scale),
            ZIndex = z
        };
        AddChild(layer);
        return layer;
    }

    // Wird von World bei Infektion, Bewegung und Spawn aufgerufen (Signatur unverändert)
    public void PaintTile(int cell, Faction faction)
    {
        byte o = faction switch
        {
            Faction.Player or Faction.PlayerShield => (byte)1,
            Faction.Enemy or Faction.EnemyShield => (byte)2,
            _ => (byte)0
        };
        if (owner[cell] == o) return;   // nichts geändert -> nichts neu zeichnen
        owner[cell] = o;

        int x = cell % grid.width, y = cell / grid.width;
        // die 4 Eck-Tiles, die diese Zelle berühren
        for (int j = y; j <= y + 1; j++)
            for (int i = x; i <= x + 1; i++)
                UpdateCorner(i, j);
    }

    int OwnerAt(int x, int y)
    {
        // außerhalb des Felds zählt die nächstgelegene Randzelle, damit Gebiete sauber am Rand enden
        x = Math.Clamp(x, 0, grid.width - 1);
        y = Math.Clamp(y, 0, grid.height - 1);
        return owner[y * grid.width + x];
    }

    void UpdateCorner(int i, int j)
    {
        int pm = 0, em = 0;
        AddBit(OwnerAt(i - 1, j - 1), 1, ref pm, ref em);   // oben links
        AddBit(OwnerAt(i,     j - 1), 2, ref pm, ref em);   // oben rechts
        AddBit(OwnerAt(i - 1, j),     4, ref pm, ref em);   // unten links
        AddBit(OwnerAt(i,     j),     8, ref pm, ref em);   // unten rechts

        SetMask(playerLayer, i, j, pm);
        SetMask(enemyLayer, i, j, em);
    }

    static void AddBit(int who, int bit, ref int playerMask, ref int enemyMask)
    {
        if (who == 1) playerMask |= bit;
        else if (who == 2) enemyMask |= bit;
    }

    static void SetMask(TileMapLayer layer, int i, int j, int mask)
    {
        var pos = new Vector2I(i, j);
        if (mask == 0) layer.EraseCell(pos);
        else layer.SetCell(pos, 0, new Vector2I(mask % 4, mask / 4));
    }
}
