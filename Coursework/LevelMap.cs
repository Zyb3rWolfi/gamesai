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
    public Vector2 PlayerSpawn;
    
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
                        
                    
                    case 'P':
                        PlayerSpawn = centre;
                        break;
                    case 'Z':
                        ZombieSpawns.Add(centre);
                        break;
                }
            }
        }
    }

    public void Draw(SpriteBatch sb, Texture2D wall, Texture2D floor)
    {
        for (int c = 0; c < Columns; c++)
        {
            for (int r = 0; r < Rows; r++)
            {
                var rect = new Rectangle(c * TileSize, r * TileSize, TileSize, TileSize);
                sb.Draw(Tiles[c, r] == Tile.TileType.WALL ? wall : floor, rect, Color.White);
            }
        }
    }
}