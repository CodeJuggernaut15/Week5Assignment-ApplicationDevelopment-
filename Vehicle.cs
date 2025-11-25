namespace vehicle;

class Vehicle
{
    private int speed;
    private string brand;

    public void Start()
    {
        Console.WriteLine("Veichle started");
    }

    public void Stop()
    {
        Console.WriteLine("Vechicle stopped:");
    }
    
    public void DisplayInfo(int speed, string brand)
    {
        Console.WriteLine($"Brand: {brand}, Speed: {speed}");
    }
    
}
