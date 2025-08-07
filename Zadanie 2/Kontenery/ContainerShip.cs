namespace Kontenery;

using System;
using System.Collections.Generic;
using System.Linq;

public class ContainerShip
{
    public List<Container> Containers { get; }
    public double MaxSpeed { get; }
    public int MaxContainerCount { get; }
    public double MaxLoadWeight { get; } // In tons

    public ContainerShip(double maxSpeed, int maxContainerCount, double maxLoadWeight)
    {
        MaxSpeed = maxSpeed;
        MaxContainerCount = maxContainerCount;
        MaxLoadWeight = maxLoadWeight;
        Containers = new List<Container>();
    }

    public void LoadContainer(Container container)
    {
        if (Containers.Count >= MaxContainerCount)
        {
            throw new Exception("Cannot load more containers; maximum capacity reached.");
        }
        if ((Containers.Sum(c => c.LoadMass) + container.LoadMass) / 1000 > MaxLoadWeight)
        {
            throw new Exception("Cannot load container; maximum load weight exceeded.");
        }
        Containers.Add(container);
    }

    public void LoadContainers(IEnumerable<Container> containers)
    {
        foreach (var container in containers)
        {
            LoadContainer(container);
        }
    }

    public void RemoveContainer(string serialNumber)
    {
        var container = Containers.FirstOrDefault(c => c.SerialNumber == serialNumber);
        if (container != null)
        {
            Containers.Remove(container);
        }
    }

    public void ReplaceContainer(string serialNumber, Container newContainer)
    {
        RemoveContainer(serialNumber);
        LoadContainer(newContainer);
    }

    public void TransferContainer(ContainerShip targetShip, string serialNumber)
    {
        var container = Containers.FirstOrDefault(c => c.SerialNumber == serialNumber);
        if (container != null)
        {
            Containers.Remove(container);
            targetShip.LoadContainer(container);
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Ship Max Speed: {MaxSpeed} knots");
        Console.WriteLine($"Containers on board: {Containers.Count}");
        foreach (var container in Containers)
        {
            Console.WriteLine($"- {container.SerialNumber}: {container.GetType().Name}, Load Mass: {container.LoadMass} kg");
        }
    }
}