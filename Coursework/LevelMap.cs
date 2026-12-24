using System.Collections.Generic;
using MGGameLibrary;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework;

public class LevelMap
{

    public const int TileSize = 64;
    
    public Tile.TileType[,] Tiles;
    public List<Obstacle> Obstacles = new ();
    public List<Vector2> ZombieSpawns = new();
    public List<Barricade> Barricades = new();
    public Vector2 PlayerSpawn;
    public List<Vector2> PatrolPoints = new();
    public NavMesh NavMesh { get; set; }
    private NavMeshNode[,] _nodes;
    public Rectangle Bounds => new Rectangle(0, 0, Columns * TileSize, Rows * TileSize);
    
    public int Columns => Tiles.GetLength(0);
    public int Rows => Tiles.GetLength(1);

    public LevelMap(string[] layout)
    {
        Tiles = new Tile.TileType[layout[0].Length, layout.Length];
        
        for (int row = 0; row < layout.Length; row++)
        {
            for (int col = 0; col < layout[row].Length; col++)
            {
                char symbol = layout[row][col];
                Vector2 topLeft = new Vector2(col * TileSize, row * TileSize);
                Vector2 centre = topLeft + new Vector2(TileSize / 2, TileSize / 2);

                switch (symbol)
                {
                    case '#':
                    
                        Tiles[col, row] = Tile.TileType.WALL;
                        Obstacles.Add(new Obstacle(new Square(topLeft, TileSize)));
                        break;
                        
                    case 'L':
                        PatrolPoints.Add(centre);
                        break;
                    case 'P':
                        PlayerSpawn = centre;
                        break;
                    case 'Z':
                        ZombieSpawns.Add(centre);
                        break;
                    case 'B':
                        Barricades.Add((new Barricade(topLeft,new Point(TileSize, TileSize))));
                        break;
                }
            }
        }

        BuildNavMesh();
    }

    public void Draw(SpriteBatch sb, Texture2D wall, Texture2D floor)
    {
        
        for (int c = 0; c < Columns; c++)
        {
            for (int r = 0; r < Rows; r++)
            {
                Color tint = Tiles[c, r] == Tile.TileType.EMPTY ? Color.DarkOliveGreen : Color.White;
                var rect = new Rectangle(c * TileSize, r * TileSize, TileSize, TileSize);
                sb.Draw(Tiles[c, r] == Tile.TileType.WALL ? wall : floor, rect, tint);
            }
        }

        foreach (Barricade b in Barricades)
        {
            if (b.isBroken) continue;
            float t = b.Health / b.MaxHealth;
            sb.Draw(wall, b.Bounds, Color.Lerp(Color.Black, Color.SaddleBrown, t));
        }
    }
    
    private void BuildNavMesh()
    {
        NavMesh = new NavMesh();
        _nodes = new NavMeshNode[Columns, Rows];

        // Pass 1: a node for every tile that isn't a wall
        for (int c = 0; c < Columns; c++)
        {
            for (int r = 0; r < Rows; r++)
            {
                if (Tiles[c, r] == Tile.TileType.WALL) continue;

                _nodes[c, r] = new NavMeshNode(
                    new Rectangle(c * TileSize, r * TileSize, TileSize, TileSize), Color.White);
                NavMesh.Graph.AddNode(_nodes[c, r]);
            }
        }

        // Pass 2: connect each node to its neighbours (4 straight + 4 diagonal)
        int[] dx = { 1, -1, 0, 0, 1, 1, -1, -1 };
        int[] dy = { 0, 0, 1, -1, 1, -1, 1, -1 };

        for (int c = 0; c < Columns; c++)
        {
            for (int r = 0; r < Rows; r++)
            {
                if (_nodes[c, r] == null) continue;

                for (int d = 0; d < 8; d++)
                {
                    int nc = c + dx[d];
                    int nr = r + dy[d];
                    if (GetNode(nc, nr) == null) continue;

                    // Diagonal only if both side tiles are open – stops corner cutting through walls
                    bool diagonal = dx[d] != 0 && dy[d] != 0;
                    if (diagonal && (GetNode(nc, r) == null || GetNode(c, nr) == null)) continue;

                    float cost = diagonal ? 1.414f : 1f;   // diagonals are √2 longer
                    NavMesh.Graph.AddEdge(_nodes[c, r], new NavMeshEdge(cost), _nodes[nc, nr]);
                }
            }
        }
    }
    private NavMeshNode GetNode(int column, int row)
    {
        if (column < 0 || column >= Columns || row < 0 || row >= Rows) return null;
        return _nodes[column, row];
    }

    public bool IsWalkable(Vector2 position)
    {
        return GetNode((int)(position.X / TileSize), (int)(position.Y / TileSize)) != null;
    }

    public List<Vector2> FindPath(Vector2 from, Vector2 to)
    {
        if (!IsWalkable(from) || !IsWalkable(to)) return new List<Vector2>();
        return NavMesh.GetAStarPath((from, to));
    }

    public Barricade NearestBarricade(Vector2 from)
    {
        Barricade best = null;
        float bestDistance = float.MaxValue;
        foreach (Barricade b in Barricades)
        {
            if (b.isBroken) continue;
            float d = Vector2.DistanceSquared(from, b.Bounds.Center.ToVector2());
            if (d < bestDistance)
            {
                bestDistance = d;
                best = b;
            }
            
        }
        return best;

    }

    public bool HasLineOfSight(Vector2 from, Vector2 to)
    {
        int steps = (int)(Vector2.Distance(from, to) / (TileSize / 4f));
        for (int i = 1; i < steps; i++)
        {
            Vector2 p = Vector2.Lerp(from, to, i / (float)steps);
            int c = (int)(p.X / TileSize), r = (int)(p.Y / TileSize);
            if (c < 0 || c >= Columns || r < 0 || r >= Rows) return false;
            if (Tiles[c, r] == Tile.TileType.WALL) return false;
        }

        return true;
    }
}