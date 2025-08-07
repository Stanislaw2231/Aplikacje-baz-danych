namespace Kontenery;

using System;

public class RefrigeratedContainer : Container
{
    public  string ProductType { get; set; }
    public double Temperature { get; }
    public double RequiredTemperature { get; set; }
    public Dictionary<string, double> Products = new Dictionary<string, double>
    {
        { "Bananas", 13.3 },
        { "Chocolate", 18 },
        { "Fish", 2 },
        { "Meat", -15 },
        { "Ice cream", -18 },
        { "Frozen pizza", -30 },
        { "Cheese", 7.2 },
        { "Sausages", 5 },
        { "Butter", 20.5 },
        { "Eggs", 19 }
    };

    public RefrigeratedContainer(double maxLoadMass, double height, double depth, double selfWeight,
        double temperature)
        : base('C', maxLoadMass, height, depth, selfWeight)
    {
        Temperature = temperature;

        
    }

    public void Load(double mass, string productType)
    {
        ProductType = productType;
        RequiredTemperature = Products.TryGetValue(productType, out var product) ? product : throw new Exception("Product type not found.");
        if (LoadMass > 0 && ProductType != productType)
        {
            throw new Exception("Cannot load different product types into the same container.");
        }

        if (mass > MaxLoadMass)
        {
            throw new OverfillException("Cannot load mass exceeding maximum load mass.");
        }
        
        if (Temperature > RequiredTemperature)
        {
            throw new Exception("Container temperature is higher than required for the product.");
        }

        LoadMass += mass;
    }

    public override void Unload()
    {
        LoadMass = 0;
    }

    public override void Load(double mass)
    {
        if (mass > MaxLoadMass)
        {
            throw new OverfillException("Cannot load mass exceeding maximum load mass.");
        }
    }

    public void PrintInfo()
    {
    Console.WriteLine($"- {SerialNumber}: {GetType().Name}, Load Mass: {LoadMass} kg");
    Console.WriteLine($"  Product: {ProductType}, Required Temperature: {RequiredTemperature} C");
    Console.WriteLine($"  Current Temperature: {Temperature} C");
    }
}