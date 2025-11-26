using System;

public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone → Brand: {Brand}, Price: Rs. {Price}");
    }

    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} camera enabled.");
    }
}
