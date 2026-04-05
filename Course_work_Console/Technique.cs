using System; // базові класи .NET (Console, типи даних і т.д.)
using System.Collections.Generic; // для роботи з колекціями (List, LinkedList і т.д.)
using System.Diagnostics; // для роботи з процесами та дебагом
using System.IO; // для роботи з файлами (читання/запис)
using System.Linq; // для LINQ-запитів (Where, OrderBy і т.д.)

namespace ComputerShop // простір імен (логічна група класів)
{
    // ===== БАЗОВИЙ КЛАС =====
    public abstract class Technique // абстрактний клас (не можна створити об'єкт напряму)
    {
        public int Id; // унікальний ідентифікатор техніки
        public string Manufacturer; // виробник
        public int RAM; // оперативна пам'ять
        public int Disk; // обсяг диску
        public int Cores; // кількість ядер процесора
        public double Price; // ціна
        public bool InStock; // чи є в наявності

        public Technique(int id, string manufacturer, int ram, int disk, int cores, double price, bool inStock) // конструктор
        {
            Id = id; // присвоюємо значення Id
            Manufacturer = manufacturer; // присвоюємо виробника
            RAM = ram; // присвоюємо RAM
            Disk = disk; // присвоюємо диск
            Cores = cores; // присвоюємо ядра
            Price = price; // присвоюємо ціну
            InStock = inStock; // присвоюємо наявність
        }

        public abstract double GetFinalPrice(); // абстрактний метод (обов’язково реалізується в дочірніх класах)

        public virtual void Show() // віртуальний метод (можна перевизначити)
        {
            Console.WriteLine($"ID: {Id}, Виробник: {Manufacturer}, RAM: {RAM}, Disk: {Disk}, Cores: {Cores}, Price: {Price}, InStock: {InStock}"); // вивід інформації в консоль
        }
    }

    // ===== ПК =====
    public class PC : Technique // клас PC наслідується від Technique
    {
        public string Model; // модель ПК
        public string Case; // тип корпусу

        public PC(int id, string model, string manufacturer, string pcCase,
                  int ram, int disk, int cores, double price, bool inStock)
            : base(id, manufacturer, ram, disk, cores, price, inStock) // виклик конструктора базового класу
        {
            Model = model; // присвоюємо модель
            Case = pcCase; // присвоюємо корпус
        }

        public override double GetFinalPrice() // перевизначення методу
        {
            if (Price > 20000) // якщо ціна більше 20000
                Console.WriteLine("🎁 Мишка у подарунок!"); // виводимо повідомлення про подарунок
            return Price; // повертаємо ціну без змін
        }

        public override void Show() // перевизначення методу Show
        {
            Console.WriteLine($"ID: {Id}, Model: {Model}, Manufacturer: {Manufacturer}, Case: {Case}, RAM: {RAM}, Disk: {Disk}, Cores: {Cores}, Price: {Price}, InStock: {InStock}"); // вивід повної інформації про ПК
        }
    }

    // ===== Ноутбук =====
    public class Laptop : Technique // клас Laptop також наслідується від Technique
    {
        public double Screen; // розмір екрану
        public string Speakers; // тип/назва динаміків

        public Laptop(int id, string manufacturer, double screen,
                      int ram, int disk, int cores,
                      string speakers, double price, bool inStock)
            : base(id, manufacturer, ram, disk, cores, price, inStock) // виклик конструктора базового класу
        {
            Screen = screen; // присвоюємо екран
            Speakers = speakers; // присвоюємо динаміки
        }

        public override double GetFinalPrice() // перевизначення методу
        {
            return Price * 0.9; // повертає ціну зі знижкою 10%
        }

        public override void Show() // перевизначення методу Show
        {
            Console.WriteLine($"ID: {Id}, Manufacturer: {Manufacturer}, Screen: {Screen}, RAM: {RAM}, Disk: {Disk}, Cores: {Cores}, Speakers: {Speakers}, Price зі знижкою: {GetFinalPrice()}, InStock: {InStock}"); // вивід інформації з урахуванням знижки
        }
    }
}