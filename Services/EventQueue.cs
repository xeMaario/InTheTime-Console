namespace InTheTime.Services;

/// <summary>Procesa sucesos narrativos en el orden en que fueron agregados (FIFO).</summary>
public sealed class EventQueue
{
    private readonly Queue<string> _events = new();

    public int Count => _events.Count;
    public void Enqueue(string gameEvent) => _events.Enqueue(gameEvent);

    public void ProcessNext()
    {
        if (_events.Count == 0)
        {
            Console.WriteLine("No hay eventos pendientes.");
            return;
        }

        Console.WriteLine($"\n[EVENTO] {_events.Dequeue()}");
    }

    public void ProcessAll()
    {
        while (_events.Count > 0)
            ProcessNext();
    }
}
