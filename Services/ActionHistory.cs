namespace InTheTime.Services;

/// <summary>Conserva las acciones recientes usando una Stack (LIFO).</summary>
public sealed class ActionHistory
{
    private readonly Stack<string> _actions = new();

    public void Record(string action) => _actions.Push(action);

    public void Show()
    {
        Console.WriteLine("\n--- HISTORIAL (más reciente primero) ---");
        if (_actions.Count == 0)
        {
            Console.WriteLine("Todavía no hay acciones registradas.");
            return;
        }

        foreach (string action in _actions)
            Console.WriteLine($"- {action}");
    }
}
