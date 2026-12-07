using System;

namespace TrainAdapterPattern
{
    // Цільовий інтерфейс (Target), який очікує ноутбук для зарядки
    public interface INewVagonSystem
    {
        void MatchSocket();
    }

    // Клас сучасного вагона, який вже підтримує потрібний інтерфейс
    public class NewVagonSystem : INewVagonSystem
    {
        public void MatchSocket()
        {
            Console.WriteLine(«Підключено до сучасної розетки.Ноутбук заряджається без проблем.»);
        }
    }

    // Адаптований клас (Adaptee) — старий вагон із несумісною вузькою розеткою
    public class OldVagonSystem
    {
        public void ThinSocket()
        {
            Console.WriteLine(«Отримання струму зі старої вузької радянської розетки.»);
        }
    }

    // Адаптер (Adapter), який робить OldVagonSystem сумісним з INewVagonSystem
    public class VagonAdapter : INewVagonSystem
    {
        private readonly OldVagonSystem _oldVagon;

        public VagonAdapter(OldVagonSystem oldVagon)
        {
            _oldVagon = oldVagon;
        }

        public void MatchSocket()
        {
            Console.Write(«Використовуємо перехідник(адаптер): «);
            _oldVagon.ThinSocket();
        }
    }

    // Клієнтський клас — Ноутбук
    public class Laptop
    {
        public void Charge(INewVagonSystem socket)
        {
            socket.MatchSocket();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Laptop myLaptop = new Laptop();

            // 1. Поїздка в новому вагоні
            Console.WriteLine(«— Новий вагон —«);
            INewVagonSystem newVagon = new NewVagonSystem();
            myLaptop.Charge(newVagon);

            // 2. Поїздка в старому вагоні з використанням адаптера
            Console.WriteLine(«\n— Старий вагон —«);
            OldVagonSystem oldVagon = new OldVagonSystem();
            INewVagonSystem adapter = new VagonAdapter(oldVagon);
            myLaptop.Charge(adapter);

            Console.ReadKey();
        }
    }
}