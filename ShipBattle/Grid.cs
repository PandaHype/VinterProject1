public class Grid
{
    public int Size = 64;
    public int Width;
    public int Height;

    public Vector2 offset;

    public int[,] tiles;

    public Grid(int w, int h, int width = 10, int height = 10)
    {
        Width = width;
        Height = height;
        tiles = new int[width, height];

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                tiles[x, y] = -1;
            }
        }

        offset = new Vector2(
        w / 2 - Size * Width / 2,
        h / 2 - Size * Height / 2
    );
    }

    public Vector2 GridToWorld(int x, int y)
    {
        return new Vector2(x * Size, y * Size) + offset;
    }

    public Vector2 GridToWorld(Vector2 gridPos)
    {
        return GridToWorld((int)gridPos.X, (int)gridPos.Y);
    }

    public Vector2? WorldToGrid(int x, int y)
    {
        x -= (int)offset.X;
        y -= (int)offset.Y;
        if (x < 0 || y < 0) return null;
        return new Vector2(x / Size, y / Size);
    }

    public Vector2? WorldToGrid(Vector2 worldPos)
    {
        return WorldToGrid((int)worldPos.X, (int)worldPos.Y);
    }

    public int GetTileType(Vector2 mousePos)
    {
        Vector2? gridPos = WorldToGrid(mousePos);
        if (gridPos is null) return -2;

        int x = (int)gridPos.Value.X;
        int y = (int)gridPos.Value.Y;

        // Console.WriteLine("X:" + x);
        // Console.WriteLine("Y:" + y);

        if (0 <= x && x < Width)
        {
            if (0 <= y && y < Height)
            {
                return tiles[x, y];
            }
            else
            {  
                return -2;
            }
        }
        else
        { 
            return -2;
        }
    }

    public int GetFileType(int x, int y)
    {
        if (0 <= x && x < Width)
        {
            if (0 <= y && y < Height)
            {
                return tiles[x, y];
            }
            else
            {
                return -2;
            }
        }
        else
        {
            return -2;
        }
    }

    public int GetRemainingTiles(int shipId)
    {
        int remainingTiles = 0;
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (tiles[x, y] == shipId)
                {
                    remainingTiles += 1;
                }
            }
        }
        return remainingTiles;
    }

    public void DrawGrid()
    {
        for (int x = 0; x <= Width; x++)
        {

            Raylib.DrawLineEx(
                new Vector2(x * Size, 0) + offset,
                new Vector2(x * Size, Width * Size) + offset,
                1, Color.White
            );

            for (int y = 0; y <= Height; y++)
            {
                Raylib.DrawLineEx(
                new Vector2(0, y * Size) + offset,
                new Vector2(Height * Size, y * Size) + offset,
                1, Color.White
                );
            }
        }
    }

    public void DrawShips()
    {
        for (int x = 0; x < tiles.GetLength(0); x++)
        {
            for (int y = 0; y < tiles.GetLength(1); y++)
            {
                if (tiles[x, y] >= 0)
                    Raylib.DrawRectangleV(GridToWorld(x, y), new Vector2(Size - 1, Size - 1), Color.Blue);
                    Raylib.DrawText($"{tiles[x, y]}", (int)GridToWorld(x, y).X + (Size / 2), (int)GridToWorld(x, y).Y + (Size / 2), 12, Color.Yellow);
            }
        }
    }
}
