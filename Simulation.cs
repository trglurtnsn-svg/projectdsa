using System;

/// <summary>
/// Core step-based traffic simulation.
/// Each step = 1 second.
/// </summary>
public class Simulation
{
    public const int NumDirections = 4;
    public static readonly string[] DirNames = { "North", "East", "South", "West" };

    private CircularQueue<Car>[] queues;
    private TrafficLight light;
    private Statistics stats;
    private Random rnd;
    private int nextCarId = 1;
    private int currentStep = 0;

    public double[] ArrivalProb { get; set; } = { 0.3, 0.3, 0.3, 0.3 };
    public int Seed { get; private set; }
    public int CarsPerStep { get; set; } = 1;

    public Simulation(int seed = 42, int capacity = 300)
    {
        Seed = seed;
        rnd = new Random(seed);
        queues = new CircularQueue<Car>[NumDirections];
        for (int i = 0; i < NumDirections; i++)
            queues[i] = new CircularQueue<Car>(capacity);

        light = new TrafficLight(10, 3);
        stats = new Statistics();
    }

    public void EnableSmart(bool enable = true) => light.SmartMode = enable;
    public void SetTimings(int green, int yellow) => light.SetTimings(green, yellow);

    public void SetProbabilities(double n, double e, double s, double w)
    {
        ArrivalProb[0] = n;
        ArrivalProb[1] = e;
        ArrivalProb[2] = s;
        ArrivalProb[3] = w;
    }

    public void Run(int totalSteps, bool verbose = true)
    {
        for (int t = 1; t <= totalSteps; t++)
        {
            currentStep = t;

            // 1. Arrive new cars
            for (int d = 0; d < NumDirections; d++)
            {
                if (rnd.NextDouble() < ArrivalProb[d] && !queues[d].IsFull)
                    queues[d].Enqueue(new Car(nextCarId++, t, d));
            }

            // 2. Tick light (pass queue lengths for smart mode)
            int nsLen = queues[0].Count + queues[2].Count;
            int ewLen = queues[1].Count + queues[3].Count;
            light.Tick(nsLen, ewLen);

            // 3. Pass cars on green
            for (int d = 0; d < NumDirections; d++)
            {
                if (light.IsGreen(d))
                {
                    for (int k = 0; k < CarsPerStep; k++)
                    {
                        if (!queues[d].IsEmpty)
                        {
                            Car car = queues[d].Dequeue();
                            car.ExitTime = t;
                            stats.RecordPassed(car);
                        }
                    }
                }
            }

            // 4. Update waiting counts
            int[] waiting = new int[4];
            for (int i = 0; i < 4; i++) waiting[i] = queues[i].Count;
            stats.UpdateWaiting(waiting);

            if (verbose && (t % 10 == 0 || t <= 5))
                PrintStatus();
        }

        if (verbose)
        {
            Console.WriteLine("\n=== Simulation finished ===");
            stats.PrintReport();
        }
    }

    private void PrintStatus()
    {
        Console.WriteLine(
            $"Step {currentStep,4} | {light.GetStateString()} (rem {light.RemainingTime,2}) | " +
            $"Q: N={queues[0].Count} E={queues[1].Count} S={queues[2].Count} W={queues[3].Count} | " +
            $"Passed: {stats.TotalPassed}");
    }

    public void Reset(int newSeed = -1)
    {
        if (newSeed >= 0)
        {
            Seed = newSeed;
            rnd = new Random(newSeed);
        }
        else
            rnd = new Random(Seed);

        nextCarId = 1;
        currentStep = 0;
        for (int i = 0; i < NumDirections; i++)
            queues[i].Clear();
        light.Reset();
        stats.Reset();
    }

    public Statistics GetStats() => stats;
    public TrafficLight GetLight() => light;
}
