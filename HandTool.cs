namespace Lab8;

public abstract class HandTool : Tool
{
    public string HandleMaterial { get; set; }

    public bool IsInsulated { get; set; }

    public HandTool(string name, double weight, double price, string handleMaterial, bool isInsulated)
        : base(name, weight, price)
    {
        HandleMaterial = handleMaterial;
        IsInsulated = isInsulated;
    }

    public override double CalculateEfficiency()
    {
        double factor =
            IsInsulated ? 1.2 : 1.0;

        return (1.0 / Weight) * factor;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Ручной инструмент");

        ShowBasicInfo();

        Console.WriteLine($"Материал рукоятки: {HandleMaterial}");

        Console.WriteLine($"Изоляция: {(IsInsulated ? "Да" : "Нет")}");

        Console.WriteLine($"Эффективность: {CalculateEfficiency():F2}");
    }
}