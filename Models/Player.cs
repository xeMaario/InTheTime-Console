namespace InTheTime.Models;

public sealed class Player
{
    public string Name { get; }
    public int Score { get; private set; }

    public Player(string name)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Viajero" : name.Trim();
    }

    public void AddPoints(int points)
    {
        if (points > 0) Score += points;
    }
}
