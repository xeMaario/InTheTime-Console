using InTheTime.Models;

namespace InTheTime.Services;

/// <summary>Lógica principal de la aventura de consola In The Time.</summary>
public sealed class GameEngine
{
    private readonly Inventory _inventory = new();
    private readonly ActionHistory _history = new();
    private readonly EventQueue _events = new();
    private readonly ScoreBoard _scoreBoard = new();
    private Player? _player;
    private bool _hasPlayed;

    public void Run()
    {
        ShowTitle();
        Console.Write("Escribe tu nombre: ");
        _player = new Player(Console.ReadLine() ?? "Viajero");

        _events.Enqueue("Un reloj antiguo comienza a funcionar sin que nadie lo toque.");
        _events.Enqueue("Una voz susurra: cada decisión deja una marca en el tiempo.");
        _events.ProcessAll();

        bool running = true;
        while (running)
        {
            ShowMenu();
            Console.Write("Selecciona una opción: ");
            string option = Console.ReadLine()?.Trim() ?? "";

            switch (option)
            {
                case "1": Explore(); break;
                case "2": _inventory.Show(); break;
                case "3": _history.Show(); break;
                case "4": _events.ProcessNext(); break;
                case "5": _scoreBoard.Show(); break;
                case "6": ShowHelp(); break;
                case "0": Finish(); running = false; break;
                default: Console.WriteLine("Opción no válida. Intenta de nuevo."); break;
            }

            if (running) Pause();
        }
    }

    private void Explore()
    {
        Console.WriteLine("\nTe encuentras frente a una estación detenida en el tiempo.");
        Console.WriteLine("1. Revisar el andén");
        Console.WriteLine("2. Entrar a la sala del reloj");
        Console.WriteLine("3. Volver al menú");
        Console.Write("¿Qué decides? ");
        string choice = Console.ReadLine()?.Trim() ?? "";

        switch (choice)
        {
            case "1":
                if (_inventory.Add("Boleto antiguo"))
                {
                    _player!.AddPoints(10);
                    _history.Record("Encontró un boleto antiguo en el andén.");
                    _events.Enqueue("El boleto tiene una fecha que todavía no ha llegado.");
                    Console.WriteLine("Encontraste un boleto antiguo. +10 puntos.");
                }
                else Console.WriteLine("El andén está vacío; ya recogiste el boleto.");
                break;
            case "2":
                if (_inventory.Contains("Boleto antiguo"))
                {
                    if (_inventory.Add("Engranaje de cobre"))
                    {
                        _player!.AddPoints(20);
                        _history.Record("Abrió la sala del reloj y encontró un engranaje.");
                        _events.Enqueue("El reloj vuelve a moverse y una puerta se ilumina.");
                        Console.WriteLine("Usaste el boleto para entrar y encontraste un engranaje. +20 puntos.");
                    }
                    else Console.WriteLine("Ya exploraste la sala del reloj.");
                }
                else
                {
                    _history.Record("Intentó entrar a la sala del reloj sin boleto.");
                    Console.WriteLine("La puerta está cerrada. Primero necesitas encontrar el boleto del andén.");
                }
                break;
            case "3":
                _history.Record("Regresó al menú principal.");
                Console.WriteLine("Regresaste al menú.");
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }

        _scoreBoard.SetScore(_player!.Name, _player.Score);
        _hasPlayed = true;
    }

    private void Finish()
    {
        if (_player is null) return;
        _scoreBoard.SetScore(_player.Name, _player.Score);
        Console.WriteLine("\n--- FIN DE LA PARTIDA ---");
        Console.WriteLine($"Jugador: {_player.Name}");
        Console.WriteLine($"Puntuación: {_player.Score}");
        Console.WriteLine($"Objetos encontrados: {_inventory.Items.Count}");
        Console.WriteLine(_hasPlayed
            ? "Gracias por explorar los recuerdos de In The Time."
            : "Gracias por visitar In The Time.");
    }

    private static void ShowTitle()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("             IN THE TIME            ");
        Console.WriteLine("       Una aventura en el tiempo    ");
        Console.WriteLine("====================================\n");
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\n========== MENÚ PRINCIPAL ==========");
        Console.WriteLine("1. Explorar");
        Console.WriteLine("2. Ver inventario");
        Console.WriteLine("3. Ver historial de acciones");
        Console.WriteLine("4. Procesar siguiente evento");
        Console.WriteLine("5. Ver puntuaciones");
        Console.WriteLine("6. Ayuda");
        Console.WriteLine("0. Salir");
    }

    private static void ShowHelp()
    {
        Console.WriteLine("\nExplora la estación, encuentra objetos y descubre la sala del reloj.");
        Console.WriteLine("El boleto antiguo te permite entrar a la sala. Tus acciones y eventos se registran.");
    }

    private static void Pause()
    {
        Console.WriteLine("\nPresiona ENTER para continuar...");
        Console.ReadLine();
    }
}
