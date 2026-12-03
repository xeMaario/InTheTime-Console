
using System.Text.Json;

namespace InTheTime.Services;

/// <summary>
/// Guarda y organiza las puntuaciones de los jugadores
/// mediante un Dictionary y un archivo JSON.
/// </summary>
public sealed class ScoreBoard
{
    private readonly Dictionary<string, int> _scores =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly string _filePath =
        Path.Combine(Environment.CurrentDirectory, "scores.json");

    public int Count => _scores.Count;

    public ScoreBoard()
    {
        LoadScores();
    }

    public void SetScore(string playerName, int score)
    {
        if (string.IsNullOrWhiteSpace(playerName) || score < 0)
            return;

        string name = playerName.Trim();

        if (_scores.TryGetValue(name, out int previousScore))
            _scores[name] = Math.Max(previousScore, score);
        else
            _scores[name] = score;

        SaveScores();
    }

    private void LoadScores()
    {
        if (!File.Exists(_filePath))
            return;

        try
        {
            string json = File.ReadAllText(_filePath);

            var savedScores =
                JsonSerializer.Deserialize<Dictionary<string, int>>(json);

            if (savedScores is null)
                return;

            foreach (var entry in savedScores)
            {
                if (!string.IsNullOrWhiteSpace(entry.Key) && entry.Value >= 0)
                    _scores[entry.Key.Trim()] = entry.Value;
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("No se pudieron leer las puntuaciones guardadas.");
        }
        catch (IOException)
        {
            Console.WriteLine("No se pudo acceder al archivo de puntuaciones.");
        }
    }

    private void SaveScores()
    {
        try
        {
            string json = JsonSerializer.Serialize(
                _scores,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_filePath, json);
        }
        catch (IOException)
        {
            Console.WriteLine("No se pudieron guardar las puntuaciones.");
        }
    }

    public void Show()
    {
        Console.WriteLine("\n--- PUNTUACIONES ---");
        Console.WriteLine($"Jugadores registrados: {Count}");

        if (_scores.Count == 0)
        {
            Console.WriteLine("Todavía no hay puntuaciones.");
            return;
        }

        var ranking = _scores
            .OrderByDescending(x => x.Value)
            .ThenBy(x => x.Key)
            .ToList();

        Console.WriteLine("\n--- RANKING ---");

        for (int i = 0; i < ranking.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {ranking[i].Key}: {ranking[i].Value} puntos");
        }

        var winner = ranking.First();

        Console.WriteLine(
            $"\nMejor puntuación: {winner.Key} con {winner.Value} puntos.");
    }
}

