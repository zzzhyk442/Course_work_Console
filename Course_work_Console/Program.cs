using System; // базові класи (Console, типи даних)
using System.Collections.Generic; // колекції (List)
using System.IO; // робота з файлами
using System.Linq; // LINQ (Where, OrderBy, FirstOrDefault)
using System.Globalization; // для коректного парсингу чисел (крапка/кома)

namespace ComputerShop // простір імен
{
    class Program // головний клас програми
    {
        static List<PC> pcs = new List<PC>(); // список ПК
        static List<Laptop> laptops = new List<Laptop>(); // список ноутбуків

        static void Main() // точка входу в програму
        {
            LoadData(); // завантаження даних з файлів
            Menu(); // запуск меню
        }

        static void LoadData() // метод для завантаження даних
        {
            // ПК
            foreach (var line in File.ReadAllLines("PK.txt").Skip(1)) // читаємо всі рядки файлу, пропускаючи заголовок
            {
                var p = line.Split('|'); // розбиваємо рядок по символу |

                pcs.Add(new PC( // додаємо новий ПК у список
                    int.Parse(p[0]), // ID
                    p[1], // модель
                    p[2], // виробник
                    p[3], // корпус
                    int.Parse(p[4]), // RAM
                    int.Parse(p[5]), // диск
                    int.Parse(p[6]), // ядра
                    double.Parse(p[7]), // ціна
                    bool.Parse(p[8]) // наявність
                ));
            }

            // Ноутбуки
            foreach (var line in File.ReadAllLines("Laptops.txt").Skip(1)) // читаємо файл ноутбуків
            {
                var p = line.Split('|'); // розбиваємо рядок

                laptops.Add(new Laptop( // додаємо ноутбук у список
                    int.Parse(p[0]), // ID
                    p[1], // виробник
                    double.Parse(p[2], CultureInfo.InvariantCulture), // екран (важливо для крапки)
                    int.Parse(p[3]), // RAM
                    int.Parse(p[4]), // диск
                    int.Parse(p[5]), // ядра
                    "Standard", // динаміки (бо в файлі немає)
                    double.Parse(p[6]), // ціна
                    bool.Parse(p[7]) // наявність
                ));
            }
        }

        static void Menu() // метод меню
        {
            while (true) // нескінченний цикл
            {
                Console.WriteLine("\n=== МЕНЮ ==="); // вивід меню
                Console.WriteLine("1. Додати техніку");
                Console.WriteLine("2. Видалити техніку");
                Console.WriteLine("3. Редагувати ціну");
                Console.WriteLine("4. Перегляд ПК (за зростанням ціни)");
                Console.WriteLine("5. Показати ноутбуки");
                Console.WriteLine("6. Ноутбуки певної фірми");
                Console.WriteLine("7. Пошук ПК за диском");
                Console.WriteLine("8. Ноутбуки на складі");
                Console.WriteLine("9. Ціна ноутбука зі знижкою");
                Console.WriteLine("10. Перевірка ПК (подарунок)");
                Console.WriteLine("0. Вихід");

                int choice = int.Parse(Console.ReadLine()); // зчитуємо вибір користувача

                switch (choice) // обробка вибору
                {
                    case 1: AddTech(); break; // додати техніку
                    case 2: RemoveTech(); break; // видалити
                    case 3: EditPrice(); break; // змінити ціну
                    case 4: ViewPCs(); break; // показати ПК
                    case 5: laptops.ForEach(l => l.Show()); break; // показати всі ноутбуки
                    case 6: FilterByManufacturer(); break; // фільтр по фірмі
                    case 7: SearchByDisk(); break; // пошук по диску
                    case 8: laptops.Where(l => l.InStock).ToList().ForEach(l => l.Show()); break; // ноутбуки в наявності
                    case 9: LaptopDiscount(); break; // ціна зі знижкою
                    case 10: CheckPC(); break; // перевірка подарунку
                    case 0: return; // вихід з програми
                }
            }
        }

        static void AddTech() // додавання техніки
        {
            Console.WriteLine("1 - ПК, 2 - Ноутбук:"); // вибір типу
            int type = int.Parse(Console.ReadLine()); // зчитування

            if (type == 1) // якщо ПК
            {
                Console.Write("ID: "); int id = int.Parse(Console.ReadLine()); // введення ID
                Console.Write("Модель: "); string model = Console.ReadLine(); // модель
                Console.Write("Виробник: "); string man = Console.ReadLine(); // виробник
                Console.Write("Корпус: "); string form = Console.ReadLine(); // корпус
                Console.Write("RAM: "); int ram = int.Parse(Console.ReadLine()); // RAM
                Console.Write("Диск: "); int disk = int.Parse(Console.ReadLine()); // диск
                Console.Write("Ядра: "); int cores = int.Parse(Console.ReadLine()); // ядра
                Console.Write("Ціна: "); double price = double.Parse(Console.ReadLine()); // ціна
                Console.Write("Наявність: "); bool stock = bool.Parse(Console.ReadLine()); // наявність

                pcs.Add(new PC(id, model, man, form, ram, disk, cores, price, stock)); // додаємо ПК
            }
            else // якщо ноутбук
            {
                Console.Write("ID: "); int id = int.Parse(Console.ReadLine());
                Console.Write("Виробник: "); string man = Console.ReadLine();
                Console.Write("Діагональ: "); double screen = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("RAM: "); int ram = int.Parse(Console.ReadLine());
                Console.Write("Диск: "); int disk = int.Parse(Console.ReadLine());
                Console.Write("Ядра: "); int cores = int.Parse(Console.ReadLine());
                Console.Write("Ціна: "); double price = double.Parse(Console.ReadLine());
                Console.Write("Наявність: "); bool stock = bool.Parse(Console.ReadLine());

                laptops.Add(new Laptop(id, man, screen, ram, disk, cores, "Standard", price, stock)); // додаємо ноутбук
            }
        }

        static void RemoveTech() // видалення техніки
        {
            Console.WriteLine("1 - ПК, 2 - Ноутбук:");
            int type = int.Parse(Console.ReadLine());

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            if (type == 1)
                pcs.RemoveAll(p => p.Id == id); // видаляємо ПК по ID
            else
                laptops.RemoveAll(l => l.Id == id); // видаляємо ноутбук
        }

        static void EditPrice() // редагування ціни
        {
            Console.WriteLine("1 - ПК, 2 - Ноутбук:");
            int type = int.Parse(Console.ReadLine());

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Нова ціна: ");
            double price = double.Parse(Console.ReadLine());

            if (type == 1)
                pcs.FirstOrDefault(p => p.Id == id).Price = price; // змінюємо ціну ПК
            else
                laptops.FirstOrDefault(l => l.Id == id).Price = price; // змінюємо ціну ноутбука
        }

        static void ViewPCs() // перегляд ПК
        {
            foreach (var pc in pcs.OrderBy(p => p.Price)) // сортуємо за ціною
                pc.Show(); // виводимо
        }

        static void FilterByManufacturer() // фільтр по виробнику
        {
            Console.Write("Виробник: ");
            string m = Console.ReadLine();

            laptops.Where(l => l.Manufacturer == m) // шукаємо по виробнику
                   .ToList()
                   .ForEach(l => l.Show()); // виводимо
        }

        static void SearchByDisk() // пошук ПК по диску
        {
            Console.Write("Введіть диск: ");
            int d = int.Parse(Console.ReadLine());

            pcs.Where(p => p.Disk == d) // фільтр по диску
               .ToList()
               .ForEach(p => p.Show()); // вивід
        }

        static void LaptopDiscount() // показ ціни зі знижкою
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            var l = laptops.FirstOrDefault(x => x.Id == id); // шукаємо ноутбук

            Console.WriteLine($"Ціна зі знижкою: {l.GetFinalPrice()} грн"); // викликаємо метод зі знижкою
        }

        static void CheckPC() // перевірка ПК (подарунок)
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            var pc = pcs.FirstOrDefault(p => p.Id == id); // знаходимо ПК
            pc.GetFinalPrice(); // викликаємо метод (виведе подарунок якщо потрібно)
        }
    }
}