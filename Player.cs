public class Player
{
    public string playerName;
    public int level;
    public int health;

    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }

    public Player(string n, int l, int h)
    {
        playerName = n;
        level = l;
        health = h;
    }
}
