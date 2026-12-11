global using Raylib_cs;
global using System.Numerics;

int w = 1280;
int h = 960;
Raylib.InitWindow(w, h, "Test");
Raylib.SetTargetFPS(60);

Grid g = new(w, h);

int[] sizes = [2, 2, 3, 3, 4, 5];
List<Ship> ships = [];
int currentShip = 0;

foreach (int size in sizes)
{
    ships.Add(new(g, size));
}

while (!Raylib.WindowShouldClose())
{
    Vector2 mousePos = Raylib.GetMousePosition();

    if (ships.Count > 0)
    {
        ships[currentShip].DrawShipOutline(mousePos);

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            if (currentShip < ships.Count)
            {     
                if (ships[currentShip].PlaceShip(mousePos, currentShip) == true)
                {
                    ships[currentShip].PlaceShip(mousePos, currentShip);
                    currentShip += 1;
                }          
            }
        }
        if (Raylib.IsMouseButtonPressed(MouseButton.Right))
        {
            System.Console.WriteLine(g.GetRemainingTiles(g.tiles[(int)g.WorldToGrid(mousePos).Value.X, (int)g.WorldToGrid(mousePos).Value.Y]) - 1); 
            g.tiles[(int)g.WorldToGrid(mousePos).Value.X, (int)g.WorldToGrid(mousePos).Value.Y] = -1;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            ships[currentShip].RotateShip();
        }

    }
    // Console.WriteLine(g.GetTileType(mousePos));

    Raylib.BeginDrawing();

    Raylib.ClearBackground(Color.Black);

    g.DrawGrid();
    g.DrawShips();

    if (ships.Count > 0 && currentShip < sizes.Length)
    {
        Raylib.DrawText($"Rotation: {ships[currentShip].shipRotation}", 50, 50, 30, Color.White);
    }

    Raylib.EndDrawing();
}
