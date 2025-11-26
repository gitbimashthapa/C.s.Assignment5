using System;

public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop → Brand: {Brand}, Price: Rs. {Price}");
    }

    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery is now on.");
    }
}
