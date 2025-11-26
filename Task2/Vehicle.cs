using System;

public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public void Start()
    {
        Console.WriteLine("Vehicle is starting...");
    }

    public void Stop()
    {
        Console.WriteLine("Vehicle is stopping...");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
    }
}
