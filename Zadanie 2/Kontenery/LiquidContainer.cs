namespace Kontenery;

using System;

public class LiquidContainer : Container, IHazardNotifier
{
    public bool IsHazardous { get; }

    public LiquidContainer(double maxLoadMass, double height, double depth, double selfWeight, bool isHazardous)
        : base('L', maxLoadMass, height, depth, selfWeight)
    {
        IsHazardous = isHazardous;
    }

    public override void Load(double mass)
    {
        double capacityLimit = IsHazardous ? MaxLoadMass * 0.5 : MaxLoadMass * 0.9;
        if (mass > capacityLimit)
        {
            NotifyHazard("Attempted to overfill the liquid container.");
            throw new OverfillException("Cannot load mass exceeding capacity limit.");
        }
        LoadMass += mass;
    }

    public override void Unload()
    {
        LoadMass = 0;
    }

    public void NotifyHazard(string message)
    {
        Console.WriteLine($"[Hazard] {message} Serial Number: {SerialNumber}");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"- {SerialNumber}: {GetType().Name}, Load Mass: {LoadMass} kg");
        Console.WriteLine($"  Hazardous: {IsHazardous}");
    }
}