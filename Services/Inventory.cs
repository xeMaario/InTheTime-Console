
namespace InTheTime.Services;

/// <summary>
/// Administra los objetos encontrados por el jugador mediante una List.
/// </summary>
public sealed class Inventory
{
    private readonly List<string> _items = new();

    public IReadOnlyList<string> Items => _items;

    public int Count => _items.Count;

    public bool Add(string item)
    {
        if (string.IsNullOrWhiteSpace(item) ||
            _items.Contains(item, StringComparer.OrdinalIgnoreCase))
            return false;

        _items.Add(item);
        return true;
    }

    public bool Contains(string item) =>
        _items.Contains(item, StringComparer.OrdinalIgnoreCase);

    public string? GetItem(int position)
    {
        if (position < 1 || position > _items.Count)
            return null;

        return _items[position - 1];
    }

    public void Show()
    {
        Console.WriteLine("\n--- INVENTARIO ---");
        Console.WriteLine($"Objetos encontrados: {Count}");

        if (_items.Count == 0)
        {
            Console.WriteLine("Aún no has encontrado objetos.");
            return;
        }

        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_items[i]}");
        }

        Console.WriteLine("\nPuedes consultar un objeto mediante su número.");
    }
}
