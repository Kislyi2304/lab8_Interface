namespace Lab8;

 public class CollectionManager
    {
        private List<IToolItem> items;

        public CollectionManager()
        {
            items = new List<IToolItem>();
        }
        
        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    return int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка! Введите целое число.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
        
        public static double ReadDouble(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    return double.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка! Введите число.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
        
        public void AddItem()
        {
            Console.WriteLine("\nВыберите тип объекта:");

            Console.WriteLine("1. Отвертка");

            Console.WriteLine("2. Электродрель");

            Console.WriteLine("3. Ящик для инструментов");

            int type = ReadInt("Ваш выбор: ");

            try
            {
                switch (type)
                {
                    case 1:

                        Console.Write("Название: ");

                        string sName = Console.ReadLine();

                        double sWeight = ReadDouble("Вес: ");

                        double sPrice = ReadDouble("Цена: ");

                        Console.Write("Материал рукоятки: ");

                        string material = Console.ReadLine();

                        bool insulated = ReadInt("Есть изоляция? (1-Да, 0-Нет): ") == 1;

                        Console.Write("Тип шлица: ");

                        string bit = Console.ReadLine();

                        double length = ReadDouble("Длина: ");

                        items.Add(new Screwdriver(sName, sWeight, sPrice, material, insulated, bit, length));

                        Console.WriteLine("\nОтвертка добавлена.");

                        break;

                    case 2:

                        Console.Write("Название: ");

                        string dName = Console.ReadLine();

                        double dWeight = ReadDouble("Вес: ");

                        double dPrice = ReadDouble("Цена: ");

                        double power = ReadDouble("Мощность: ");

                        double voltage = ReadDouble("Напряжение: ");

                        double diameter = ReadDouble("Диаметр сверла: ");

                        bool hammer = ReadInt("Есть ударный режим? (1-Да, 0-Нет): ") == 1;

                        items.Add(
                            new PowerDrill(dName, dWeight, dPrice, power, voltage, diameter, hammer));

                        Console.WriteLine("\nЭлектродрель добавлена.");
                        break;

                    case 3:

                        Console.Write("Название ящика: ");

                        string boxName = Console.ReadLine();

                        int capacity = ReadInt("Вместимость: ");

                        items.Add(new Toolbox(boxName, capacity));

                        Console.WriteLine("\nЯщик добавлен.");

                        break;

                    default:

                        Console.WriteLine("\nНеверный выбор.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
        public void PrintAll()
        {
            try
            {
                if (items.Count == 0)
                {
                    Console.WriteLine("\nКоллекция пуста.");
                    return;
                }

                Console.WriteLine("\nСОДЕРЖИМОЕ КОЛЛЕКЦИИ");

                for (int i = 0; i < items.Count; i++)
                {
                    Console.Write($"[{i}] ");

                    items[i].DisplayInfo();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
        
        public void ReverseNames()
        {
            try
            {
                if (items.Count == 0)
                {
                    Console.WriteLine("\nКоллекция пуста.");
                    return;
                }

                foreach (var item in items)
                {
                    item.ReverseName();
                }

                Console.WriteLine("\nНазвания успешно перевернуты.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
        
        public void DeleteItem()
        {
            try
            {
                if (items.Count == 0)
                {
                    Console.WriteLine("\nКоллекция пуста.");
                    return;
                }

                PrintAll();

                int index = ReadInt("\nВведите индекс элемента: ");

                items.RemoveAt(index);

                Console.WriteLine("\nЭлемент удален.");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("\nЭлемента с таким индексом нет.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }