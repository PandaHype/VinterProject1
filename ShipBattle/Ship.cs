public class Ship(Grid grid, int size)
{
    public int shipSize = size;
    public string shipRotation = "Right";
    public bool validPlacement = true;

    readonly public Color outlineColor = new Color(255, 255, 255, 50);
    readonly public Grid g = grid;

    public bool PlaceShip(Vector2 mousePos, int shipId)
    {
        Vector2? gridPos = g.WorldToGrid(mousePos);

        if (gridPos == null)
        {
            return false;
        }

        Console.WriteLine(gridPos);
        if (shipRotation == "Right")
        {
            if (gridPos.Value.X < 0 ||
                gridPos.Value.X > g.Width - 1 ||
                gridPos.Value.X + (shipSize - 1) >= g.Width ||
                gridPos.Value.Y < 0 ||
                gridPos.Value.Y > g.Height - 1)
            {
                return false;
            }

            bool validPlacement = true;

            for (int i = 0; i < shipSize; i++)
            {
                System.Console.WriteLine("hi");
                if (g.tiles[(int)gridPos.Value.X + i, (int)gridPos.Value.Y] < -1)
                {
                    validPlacement = false;
                }
            }

            for (int i = 0; i < shipSize; i++)
            {
                if (!validPlacement)
                {
                    return false;
                }
                g.tiles[(int)gridPos.Value.X + i, (int)gridPos.Value.Y] = shipId;

            }

            if (validPlacement)
            {    
                return true;
            }
        }
        if (shipRotation == "Down")
        {
            if (gridPos.Value.X < 0 ||
                gridPos.Value.X > g.Width - 1 ||
                gridPos.Value.Y < 0 ||
                gridPos.Value.Y > g.Height - 1 ||
                gridPos.Value.Y + (shipSize - 1) >= g.Height)
            {
                return false;
            }

            bool validPlacement = true;

            for (int i = 0; i < shipSize; i++)
            {
                if (g.tiles[(int)gridPos.Value.X, (int)gridPos.Value.Y + i] < -1)
                {
                    validPlacement = false;
                }
            }

            for (int i = 0; i < shipSize; i++)
            {
                if (!validPlacement)
                {
                    return false;
                }
                g.tiles[(int)gridPos.Value.X, (int)gridPos.Value.Y + i] = shipId;
            }

            if (validPlacement)
            {   
                return true;
            }
        }
        return false;
    }

    public void RotateShip()
    {
        if (shipRotation == "Right")
        {
            shipRotation = "Down";
        }

        else if (shipRotation == "Down")
        {
            shipRotation = "Right";
        }
    }

    public void DrawShipOutline(Vector2 mousePos)
    {
        if (shipRotation == "Right")
        {
            Raylib.DrawRectangleV(mousePos - new Vector2(g.Size / 2, g.Size / 2), new Vector2(g.Size * shipSize, g.Size), outlineColor);
        }
    }
}