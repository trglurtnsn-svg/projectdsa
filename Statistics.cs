using System;

/// <summary>
/// Collects traffic statistics (Mandatory extra #9).
/// Uses BinarySearchTree for ordered wait times
/// and LinkedList for recent history.
/// </summary>
public class Statistics
{
    public int[] PassedCount { get; private set; } = new int[4];
    public int[] WaitingCount { get; private set; } = new int[4];
    public long[] TotalWaitTime { get; private set; } = new long[4];

    private BinarySearchTree<Car> waitTree = new BinarySearchTree<Car>();
    private LinkedList<Car> history = new LinkedList<Car>();
    private const int MaxHistory = 40;

    public int TotalPassed
    {
        get
        {
            int sum = 0;
            for (int i = 0; i < 4; i++) sum += PassedCount[i];
            return sum;
        }
    }

    public void RecordPassed(Car car)
    {
        if (car.ExitTime < 0) return;

        int d = car.Direction;
        PassedCount[d]++;
        TotalWaitTime[d] += car.WaitTime;

        waitTree.Insert(car);

        history.AddLast(car);
        if (history.Count > MaxHistory)
            history.RemoveFirst();
    }

    public void UpdateWaiting(int[] current)
    {
        for (int i = 0; i < 4; i++)
            WaitingCount[i] = current[i];
    }

    public double AverageWait(int dir)
    {
        if (PassedCount[dir] == 0) return 0;
        return (double)TotalWaitTime[dir] / PassedCount[dir];
    }

    public double OverallAverageWait()
    {
        long totalW = 0;
        int totalP = 0;
        for (int i = 0; i < 4; i++)
        {
            totalW += TotalWaitTime[i];
            totalP += PassedCount[i];
        }
        return totalP == 0 ? 0 : (double)totalW / totalP;
    }

    public int BusiestDirection()
    {
        int best = 0;
        for (int i = 1; i < 4; i++)
            if (PassedCount[i] > PassedCount[best]) best = i;
        return best;
    }

    public string DirName(int d) => d switch
    {
        0 => "North",
        1 => "East",
        2 => "South",
        3 => "West",
        _ => "?"
    };

    public void PrintReport()
    {
        Console.WriteLine("\n================= TRAFFIC STATISTICS REPORT =================");
        Console.WriteLine($"Total cars passed     : {TotalPassed}");
        Console.WriteLine($"Overall average wait  : {OverallAverageWait():F2} seconds");
        Console.WriteLine($"Busiest direction     : {DirName(BusiestDirection())} ({PassedCount[BusiestDirection()]} cars)");
        Console.WriteLine();
        Console.WriteLine("Dir      | Passed | Waiting | Avg Wait");
        Console.WriteLine("---------|--------|---------|---------");
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"{DirName(i),-8} | {PassedCount[i],6} | {WaitingCount[i],7} | {AverageWait(i),7:F2}");
        }

        if (!waitTree.IsEmpty)
        {
            Console.WriteLine();
            Console.WriteLine($"Longest wait  (from BST) : {waitTree.Max()}");
            Console.WriteLine($"Shortest wait (from BST) : {waitTree.Min()}");
        }

        Console.WriteLine();
        Console.WriteLine($"Recent passed cars (LinkedList, last {history.Count}):");
        int shown = 0;
        history.ForEach(c =>
        {
            if (shown < 10)
            {
                Console.WriteLine("  " + c);
                shown++;
            }
        });
        Console.WriteLine("==============================================================\n");
    }

    public void Reset()
    {
        for (int i = 0; i < 4; i++)
        {
            PassedCount[i] = 0;
            WaitingCount[i] = 0;
            TotalWaitTime[i] = 0;
        }
        waitTree.Clear();
        history.Clear();
    }
}
