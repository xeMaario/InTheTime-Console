
namespace InTheTime.Services;

/// <summary>
/// Conserva las últimas acciones usando una Stack (LIFO).
/// </summary>
public sealed class ActionHistory
{
    private readonly Stack<string> _actions = new();

    private const int MaxActions = 10;

    public int Count => _actions.Count;

    public void Record(string action)
    {
        if (string.IsNullOrWhiteSpace(action))
            return;

        _actions.Push(action);

        if (_actions.Count > MaxActions)
        {
            string[] recentActions = _actions
                .Take(MaxActions)
                .Reverse()
                .ToArray();

            _actions.Clear();

            foreach (string recentAction in recentActions)
                _actions.Push(recentAction);
        }
    }

    public void Show()
    {
        Console.WriteLine("\n--- HISTORIAL (más reciente primero) ---");
        Console.WriteLine($"Acciones registradas: {Count}");

        if (_actions.Count == 0)
        {
            Console.WriteLine("Todavía no hay acciones registradas.");
            return;
        }

        foreach (string action in _actions)
            Console.WriteLine($"- {action}");
    }
}
