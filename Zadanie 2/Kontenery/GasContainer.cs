namespace Kontenery;

using System;

public class GasContainer : Container, IHazardNotifier
{
    public double Pressure { get; }
    
    public GasContainer(double maxLoadMass, double height, double depth, double selfWeight, double pressure)
        : base('G', maxLoadMass, height, depth, selfWeight)
    {
        Pressure = pressure;
    }

    public override void Load(double mass)
    {
        if (mass > MaxLoadMass)
        {
            NotifyHazard("Attempted to overfill the gas container.");
            throw new OverfillException("Cannot load mass exceeding maximum load mass.");
        }
        LoadMass += mass;
    }

    public override void Unload()
    {
        LoadMass *= 0.05; // Retain 5% of the load
    }

    public void NotifyHazard(string message)
    {
        Console.WriteLine($"[Hazard] {message} Serial Number: {SerialNumber}");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"- {SerialNumber}: {GetType().Name}, Load Mass: {LoadMass} kg");
        Console.WriteLine($"  Pressure: {Pressure} bar");
    }
}