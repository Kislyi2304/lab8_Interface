namespace Lab8;

public abstract class Tool
{
    public string Name { get; set; }

    public double Weight { get; set; }

    public double Price { get; set; }

    public Tool(string name, double weight, double price)
    {
        Name = name;
        Weight = weight;
        Price = price;
    }

    public abstract double CalculateEfficiency();

    public abstract void DisplayInfo();

    public virtual void ShowBasicInfo()
    {
        Console.WriteLine(
            $"Название: {Name}, " +
            $"Вес: {Weight} кг, " +
            $"Цена: {Price} руб.");
    }
}