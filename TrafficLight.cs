using System;

/// <summary>
/// Manages 4-way intersection traffic light.
/// Phases: NS_Green → NS_Yellow → EW_Green → EW_Yellow → repeat
/// Supports Smart Mode (extra feature #1).
/// </summary>
public enum LightPhase
{
    NS_Green,
    NS_Yellow,
    EW_Green,
    EW_Yellow
}

public class TrafficLight
{
    public LightPhase Phase { get; private set; }
    public int RemainingTime { get; private set; }

    public int GreenDuration { get; set; } = 10;
    public int YellowDuration { get; set; } = 3;

    // Smart mode settings
    public bool SmartMode { get; set; } = false;
    public int MinGreen { get; set; } = 5;
    public int MaxGreen { get; set; } = 20;

    public TrafficLight(int green = 10, int yellow = 3)
    {
        GreenDuration = green;
        YellowDuration = yellow;
        Phase = LightPhase.NS_Green;
        RemainingTime = GreenDuration;
    }

    public bool IsGreen(int direction)
    {
        if (Phase == LightPhase.NS_Green)
            return direction == 0 || direction == 2;
        if (Phase == LightPhase.EW_Green)
            return direction == 1 || direction == 3;
        return false;
    }

    public string GetStateString()
    {
        return Phase switch
        {
            LightPhase.NS_Green  => "NS GREEN ",
            LightPhase.NS_Yellow => "NS YELLOW",
            LightPhase.EW_Green  => "EW GREEN ",
            LightPhase.EW_Yellow => "EW YELLOW",
            _ => "UNKNOWN"
        };
    }

    /// <summary>
    /// Advance one second. Pass current queue lengths for smart adjustment.
    /// </summary>
    public void Tick(int nsQueueLen = 0, int ewQueueLen = 0)
    {
        RemainingTime--;
        if (RemainingTime > 0) return;

        switch (Phase)
        {
            case LightPhase.NS_Green:
                Phase = LightPhase.NS_Yellow;
                RemainingTime = YellowDuration;
                break;
            case LightPhase.NS_Yellow:
                Phase = LightPhase.EW_Green;
                RemainingTime = ComputeGreen(ewQueueLen, nsQueueLen);
                break;
            case LightPhase.EW_Green:
                Phase = LightPhase.EW_Yellow;
                RemainingTime = YellowDuration;
                break;
            case LightPhase.EW_Yellow:
                Phase = LightPhase.NS_Green;
                RemainingTime = ComputeGreen(nsQueueLen, ewQueueLen);
                break;
        }
    }

    private int ComputeGreen(int activeLen, int oppositeLen)
    {
        if (!SmartMode)
            return GreenDuration;

        int g = GreenDuration;
        if (activeLen > oppositeLen + 3)
            g = Math.Min(MaxGreen, GreenDuration + (activeLen - oppositeLen));
        else if (activeLen < oppositeLen - 3)
            g = Math.Max(MinGreen, GreenDuration - (oppositeLen - activeLen));

        return Math.Clamp(g, MinGreen, MaxGreen);
    }

    public void Reset()
    {
        Phase = LightPhase.NS_Green;
        RemainingTime = GreenDuration;
    }

    public void SetTimings(int green, int yellow)
    {
        GreenDuration = green;
        YellowDuration = yellow;
    }
}
