using System;

public class Cars : Vehicles
{
    public override void StartEngine()
    {
        Console.WriteLine("Cars engine started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Cars engine stopped.");
    }
}
