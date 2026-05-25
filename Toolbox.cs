namespace Lab8;

public class Toolbox : IToolItem
{
    public string Name { get; set; }

    public int Capacity { get; set; }

    public Toolbox(string name, int capacity)
    {
        Name = name;
        Capacity = capacity;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\nЯщик для инструментов: {Name}");

        Console.WriteLine($"Вместимость: {Capacity}");
    }
}