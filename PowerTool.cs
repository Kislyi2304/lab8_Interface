namespace Lab8;

public abstract class PowerTool : Tool
{
    public double Power { get; set; }

    public double Voltage { get; set; }

    public PowerTool(string name, double weight, double price, double power, double voltage)
        : base(name, weight, price)
    {
        Power = power;
        Voltage = voltage;
    }

    public override double CalculateEfficiency()
    {
        return Power / (Weight * 100);
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Электроинструмент");

        ShowBasicInfo();

        Console.WriteLine($"Мощность: {Power} Вт");

        Console.WriteLine($"Напряжение: {Voltage} В");

        Console.WriteLine($"Эффективность: {CalculateEfficiency():F2}");
    }
}