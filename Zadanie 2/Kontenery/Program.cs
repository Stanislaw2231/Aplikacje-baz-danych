namespace Kontenery;

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var liquidContainer = new LiquidContainer(10000, 250, 600, 2000, false);
            liquidContainer.Load(8000);
            liquidContainer.PrintInfo();

            var gasContainer = new GasContainer(5000, 220, 500, 1500, 2.5);
            gasContainer.Load(4500);
            gasContainer.PrintInfo();

            var refrigeratedContainer = new RefrigeratedContainer(12000, 300, 700, 2500,  5);
            //refrigeratedContainer.Load(10000, "Fish");
            refrigeratedContainer.Load(1000, "Bananas");
            refrigeratedContainer.PrintInfo();
            Console.WriteLine("\n\n");

            var ship = new ContainerShip(25, 100, 2000);
            ship.LoadContainers(new List<Container> { liquidContainer, gasContainer, refrigeratedContainer });

            ship.PrintInfo();

            ship.RemoveContainer(liquidContainer.SerialNumber);

            var anotherShip = new ContainerShip(30, 50, 1500);
            ship.TransferContainer(anotherShip, gasContainer.SerialNumber);

            ship.PrintInfo();
            anotherShip.PrintInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}