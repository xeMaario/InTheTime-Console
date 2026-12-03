
namespace InTheTime.Services;

/// <summary>
/// Procesa sucesos narrativos en orden FIFO (primero en entrar, primero en salir).
/// </summary>
public sealed class EventQueue
{
    private readonly Queue<string> _events = new();

    public int Count => _events.Count;

    public void Enqueue(string gameEvent)
    {
        if (string.IsNullOrWhiteSpace(gameEvent))
            return;

        _events.Enqueue(gameEvent);
    }

    public void ProcessNext()
    {
        if (_events.Count == 0)
        {
            Console.WriteLine("No hay eventos pendientes.");
            return;
        }

        Console.WriteLine($"\n[EVENTO] {_events.Dequeue()}");
        Console.WriteLine($"Eventos pendientes: {Count}");
    }

    public void ProcessAll()
    {
        if (_events.Count == 0)
        {
            Console.WriteLine("No hay eventos pendientes.");
            return;
        }

        int processed = 0;

        while (_events.Count > 0)
        {
            ProcessNext();
            processed++;
        }

        Console.WriteLine($"\nTotal de eventos procesados: {processed}");
    }
}

