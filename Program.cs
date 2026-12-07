using System;

/// <summary>
/// DSA221 Traffic Flow Management and Traffic Light Simulation
/// Variant C  |  Student: B25FA1201 Tergel.U
/// Required structures: CircularQueue, BinarySearchTree, LinkedList
/// Mandatory extra: #9 Statistics & Report
/// Additional extra:  #1 Smart Traffic Light
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("================================================");
        Console.WriteLine("  DSA221 - Traffic Light Simulation");
        Console.WriteLine("  Variant C  |  B25FA1201 Tergel.U");
        Console.WriteLine("================================================\n");

        // Always run tests first
        Tests.RunAll();

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("----- MENU -----");
            Console.WriteLine("1. Run default simulation (seed=42, 100 steps)");
            Console.WriteLine("2. Custom simulation");
            Console.WriteLine("3. Run with Smart Lights");
            Console.WriteLine("4. Run tests only");
            Console.WriteLine("5. Exit");
            Console.Write("Choice: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    RunDefault();
                    break;
                case "2":
                    RunCustom();
                    break;
                case "3":
                    RunSmart();
                    break;
                case "4":
                    Tests.RunAll();
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.\n");
                    break;
            }
        }
        Console.WriteLine("Goodbye!");
    }

    static void RunDefault()
    {
        Console.WriteLine("\n=== Default (seed=42, 100 steps, p=0.3) ===\n");
        var sim = new Simulation(42);
        sim.SetProbabilities(0.3, 0.3, 0.3, 0.3);
        sim.SetTimings(10, 3);
        sim.EnableSmart(false);
        sim.Run(100, verbose: true);
    }

    static void RunSmart()
    {
        Console.WriteLine("\n=== Smart Lights (seed=42, 150 steps, uneven load) ===\n");
        var sim = new Simulation(42);
        sim.SetProbabilities(0.40, 0.20, 0.35, 0.25);
        sim.SetTimings(8, 2);
        sim.EnableSmart(true);
        Console.WriteLine("Smart mode is ON – green time adapts to queue length.\n");
        sim.Run(150, verbose: true);
    }

    static void RunCustom()
    {
        Console.Write("Seed (default 42): ");
        string s = Console.ReadLine();
        int seed = string.IsNullOrWhiteSpace(s) ? 42 : int.Parse(s);

        Console.Write("Steps (default 100): ");
        s = Console.ReadLine();
        int steps = string.IsNullOrWhiteSpace(s) ? 100 : int.Parse(s);

        Console.Write("Arrival probability 0.0-1.0 (default 0.3): ");
        s = Console.ReadLine();
        double p = string.IsNullOrWhiteSpace(s) ? 0.3 : double.Parse(s);
        p = Math.Clamp(p, 0.0, 1.0);

        Console.Write("Green duration (default 10): ");
        s = Console.ReadLine();
        int green = string.IsNullOrWhiteSpace(s) ? 10 : int.Parse(s);

        Console.Write("Enable Smart Lights? (y/n): ");
        bool smart = (Console.ReadLine() ?? "").Trim().ToLower().StartsWith("y");

        Console.WriteLine($"\nRunning seed={seed}, steps={steps}, p={p}, green={green}, smart={smart}\n");

        var sim = new Simulation(seed);
        sim.SetProbabilities(p, p, p, p);
        sim.SetTimings(green, 3);
        sim.EnableSmart(smart);
        sim.Run(steps, verbose: true);
    }
}
