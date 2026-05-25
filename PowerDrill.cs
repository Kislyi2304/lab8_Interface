namespace Lab8;

public class PowerDrill : PowerTool, IToolItem
{
    public double DrillDiameter { get; set; }

    public bool HasHammerFunction { get; set; }

    public PowerDrill(string name, double weight, double price, double power,
        double voltage, double drillDiameter, bool hasHammerFunction)
        : base(name, weight, price, power, voltage)
    {
        DrillDiameter = drillDiameter;
        HasHammerFunction = hasHammerFunction;
    }

    public override double CalculateEfficiency()
    {
        double bonus = HasHammerFunction ? 1.5 : 1.0;

        return base.CalculateEfficiency() * bonus * (DrillDiameter / 10);
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("\nЭЛЕКТРОДРЕЛЬ");

        base.DisplayInfo();

        Console.WriteLine($"Максимальный диаметр сверла: " + $"{DrillDiameter} мм");

        Console.WriteLine($"Ударный режим: " + $"{(HasHammerFunction ? "Есть" : "Нет")}");

        Console.WriteLine($"Итоговая эффективность: " + $"{CalculateEfficiency():F2}");
    }
}