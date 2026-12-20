namespace Wpr.Lab10.Bestiary;

public class Player
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public Player(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(ConsoleKey key)
    {
        if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) Y--;
        if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) Y++;
        if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) X--;
        if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) X++;
        if (X < 1) X = 1;
        if (X > 10) X = 10;
        if (Y < 1) Y = 1;
        if (Y > 8) Y = 8;
    }
}
