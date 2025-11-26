using System;

public class Motorcycle : Vehicle
{
    public string Type { get; set; } // Sports, Cruiser, Normal

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Motorcycle Type: " + Type);
    }
}
