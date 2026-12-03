namespace InTheTime.Services;

/// <summary>Guarda puntos por jugador con una relación clave-valor (Dictionary).</summary>
public sealed class ScoreBoard
{
    private readonly Dictionary<string, int> _scores = new(StringComparer.OrdinalIgnoreCase);

    public void SetScore(string playerName, int score) => _scores[playerName] = score;

    public void Show()
    {
        Console.WriteLine("\n--- PUNTUACIONES ---");
        if (_scores.Count == 0)
        {
            Console.WriteLine("Todavía no hay puntuaciones.");
            return;
        }

        foreach (var entry in _scores.OrderByDescending(x => x.Value))
            Console.WriteLine($"{entry.Key}: {entry.Value} puntos");
    }
}
