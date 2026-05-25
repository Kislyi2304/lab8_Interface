namespace Lab8;

public interface IToolItem
{
    string Name { get; set; }

    void DisplayInfo();
    
    void ReverseName()
    {
        if (!string.IsNullOrEmpty(Name))
        {
            char[] chars = Name.ToCharArray();

            Array.Reverse(chars);

            Name = new string(chars);
        }
    }
}