namespace Kontenery;
using System;

public abstract class Container
{
    private static int counter = 1;
    public string SerialNumber { get; }
    public double LoadMass { get; protected set; }
    public double MaxLoadMass { get; }
    public double Height { get; }
    public double Depth { get; }
    public double SelfWeight { get; }

    protected Container(char type, double maxLoadMass, double height, double depth, double selfWeight)
    {
        SerialNumber = $"KON-{type}-{counter++}";
        MaxLoadMass = maxLoadMass;
        Height = height;
        Depth = depth;
        SelfWeight = selfWeight;
    }

    public abstract void Load(double mass);
    public abstract void Unload();
}