using System;
using System.Text;

namespace Sana04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            MyDate start = new MyDate(2024, 2, 25, 12, 0);
            MyDate finish = new MyDate(2024, 2, 25, 14, 30);

            Airplane flight = new Airplane("Kyiv", "Warsaw", start, finish);

            Console.WriteLine($"Рейс: {flight.StartCity} - {flight.FinishCity}");
            Console.WriteLine($"Час у польоті: {flight.GetTotalTime()} хв");
            Console.WriteLine($"Прибуває в той же день? {flight.IsArrivingToday()}");

            Console.WriteLine("----------------");

            Currency usd = new Currency("USD", 41.5);
            Product laptop = new Product("Laptop", 1000, usd, 5, "Dell", 1.5);

            Console.WriteLine($"Товар: {laptop.Name}");
            Console.WriteLine($"Ціна в грн за одиницю: {laptop.GetPriceInUAH()}");
            Console.WriteLine($"Загальна вартість складу (грн): {laptop.GetTotalPriceInUAH()}");
            Console.WriteLine($"Загальна вага: {laptop.GetTotalWeight()} кг");
        }
    }
}