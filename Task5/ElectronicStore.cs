using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> items = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        items.Add(device);
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        items.Remove(device);
    }

    public void ShowAllDeviceDetails()
    {
        foreach (var device in items)
        {
            device.ShowInfo();

            if (device is Laptop l)
                l.TurnOnBattery();

            if (device is Smartphone s)
                s.EnableCamera();

            Console.WriteLine();
        }
    }
}
