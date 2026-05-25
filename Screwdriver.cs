namespace Lab8;

public class Screwdriver : HandTool, IToolItem
{
    public string BitType { get; set; }

    public double Length { get; set; }

    public Screwdriver(string name, double weight, double price, string handleMaterial,
        bool isInsulated, string bitType, double length)
        : base(name, weight, price, handleMaterial, isInsulated)
    {
        BitType = bitType;
        Length = length;
    }

    public override double CalculateEfficiency()
    {
        return base.CalculateEfficiency() *
               (Length / 15.0);
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("\nОТВЕРТКА");

        base.DisplayInfo();

        Console.WriteLine($"Тип шлица: {BitType}");

        Console.WriteLine($"Длина: {Length} см");

        Console.WriteLine($"Итоговая эффективность: " + $"{CalculateEfficiency():F2}");
    }
}