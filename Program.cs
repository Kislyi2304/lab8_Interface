using System.Text;

namespace Lab8
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            bool exit = false;

            CollectionManager manager = new CollectionManager();

            while (!exit)
            {
                Console.WriteLine("\nМЕНЮ");
                Console.WriteLine("1. Добавить элемент");
                Console.WriteLine("2. Вывести коллекцию");
                Console.WriteLine("3. Сделать реверс названий");
                Console.WriteLine("4. Удалить элемент");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        manager.AddItem();
                        break;

                    case "2":
                        manager.PrintAll();
                        break;

                    case "3":
                        manager.ReverseNames();
                        manager.PrintAll();
                        break;

                    case "4":
                        manager.DeleteItem();
                        break;

                    case "0":
                        exit = true;
                        Console.WriteLine("\nВыход из программы.");
                        break;

                    default:
                        Console.WriteLine("\nНеверный выбор.");
                        break;
                }
            }
        }
    }
}