namespace Wpr.Lab10.Bestiary;

public class Monster
{
    public string Name { get; set; } = string.Empty;
    public char Symbol { get; set; }
    public int Health { get; set; }
    public string Threat { get; set; } = string.Empty;
    public int X { get; set; }
    public int Y { get; set; }
    public string ImageFile { get; set; } = string.Empty;

    public Monster()
    {
    }

    public Monster(string name, char symbol, int health, string threat, int x, int y, string imageFile)
    {
        Name = name;
        Symbol = symbol;
        Health = health;
        Threat = threat;
        X = x;
        Y = y;
        ImageFile = imageFile;
    }
}
//pozdro