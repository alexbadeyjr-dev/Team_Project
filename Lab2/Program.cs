using System;
using System.Globalization;
using System.Text;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

            Console.WriteLine("=== Лабораторная работа №2, вариант 2 ===");
        }
    }
}
