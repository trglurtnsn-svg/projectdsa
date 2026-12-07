using System;

/// <summary>
/// Represents one vehicle in the simulation.
/// </summary>
public class Car : IComparable<Car>
{
    public int Id { get; }
    public int ArrivalTime { get; }
    public int Direction { get; }   // 0=North, 1=East, 2=South, 3=West
    public int ExitTime { get; set; } = -1;

    public int WaitTime => ExitTime >= 0 ? ExitTime - ArrivalTime : -1;

    public Car(int id, int arrivalTime, int direction)
    {
        Id = id;
        ArrivalTime = arrivalTime;
        Direction = direction;
    }

    // Used by BST – order by wait time, then by Id
    public int CompareTo(Car other)
    {
        if (other == null) return 1;
        int cmp = WaitTime.CompareTo(other.WaitTime);
        if (cmp != 0) return cmp;
        return Id.CompareTo(other.Id);
    }

    public override string ToString()
    {
        string dir = Direction switch
        {
            0 => "N",
            1 => "E",
            2 => "S",
            3 => "W",
            _ => "?"
        };
        return $"Car#{Id}[{dir} arr={ArrivalTime} wait={WaitTime}]";
    }
}
