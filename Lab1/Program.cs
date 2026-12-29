using System;
using System.Globalization;
using System.Text;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

            Console.WriteLine("=== Лабораторная работа №1, вариант 2 ===");

            Magazine magazine = new Magazine();
            Console.WriteLine("\nЖурнал по умолчанию (ToShortString):");
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\nИндексатор по периодичности:");
            Console.WriteLine("  Weekly:  " + magazine[Frequency.Weekly]);
            Console.WriteLine("  Monthly: " + magazine[Frequency.Monthly]);
            Console.WriteLine("  Yearly:  " + magazine[Frequency.Yearly]);

            magazine.MagazineName = "Полымя";
            magazine.Frequency = Frequency.Weekly;
            magazine.ReleaseDate = new DateTime(2026, 11, 14);
            magazine.Circulation = 5200;
            magazine.Articles = new Article[]
            {
                new Article(new Person("Ганна", "Савіцкая", new DateTime(1998, 6, 21)), "Восень у Белавежскай пушчы", 8.4),
                new Article(new Person("Мікіта", "Жук", new DateTime(2001, 1, 9)), "Старыя вуліцы Гродна", 7.1)
            };

            Console.WriteLine("\nПосле присваивания всех свойств (ToString):");
            Console.WriteLine(magazine.ToString());

            magazine.AddArticles(
                new Article(new Person("Вольга", "Ляўковіч", new DateTime(1995, 12, 2)), "Рамёствы Палесся", 9.0),
                new Article(new Person("Янка", "Багдановіч", new DateTime(2000, 8, 30)), "Студэнцкі тэатр у Віцебску", 6.5));

            Console.WriteLine("\nПосле AddArticles (ToString):");
            Console.WriteLine(magazine.ToString());

            Person author = new Person();
            Console.WriteLine("\nПроверка Person:");
            Console.WriteLine("  ToString:      " + author.ToString());
            Console.WriteLine("  ToShortString: " + author.ToShortString());
            author.BirthYear = 2003;
            Console.WriteLine("  после BirthYear = 2003: " + author.ToString());

            CompareArrays();
        }

        static void CompareArrays()
        {
            Console.WriteLine("\n=== Сравнение времени работы с массивами Article ===");
            Console.Write("Введите число строк и число столбцов через пробел, запятую или точку с запятой: ");
            string input = Console.ReadLine();
            if (input == null)
            {
                input = "";
            }

            char[] separators = { ' ', ',', ';' };
            string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            int nrow = int.Parse(parts[0]);
            int ncolumn = int.Parse(parts[1]);
            int total = nrow * ncolumn;

            Article[] line = new Article[total];
            Article[,] table = new Article[nrow, ncolumn];
            Article[][] steps = new Article[nrow][];

            for (int i = 0; i < total; i++)
            {
                line[i] = new Article();
            }
            for (int row = 0; row < nrow; row++)
            {
                steps[row] = new Article[ncolumn];
                for (int col = 0; col < ncolumn; col++)
                {
                    table[row, col] = new Article();
                    steps[row][col] = new Article();
                }
            }

            int start = Environment.TickCount;
            for (int i = 0; i < total; i++)
            {
                line[i].Rating = 5.0;
            }
            int lineTime = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int row = 0; row < nrow; row++)
            {
                for (int col = 0; col < ncolumn; col++)
                {
                    table[row, col].Rating = 5.0;
                }
            }
            int tableTime = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int row = 0; row < nrow; row++)
            {
                for (int col = 0; col < ncolumn; col++)
                {
                    steps[row][col].Rating = 5.0;
                }
            }
            int stepsTime = Environment.TickCount - start;

            Console.WriteLine("nrow = " + nrow + ", ncolumn = " + ncolumn + ", всего элементов: " + total);
            Console.WriteLine("Одномерный массив:            " + lineTime + " мс");
            Console.WriteLine("Двумерный прямоугольный:      " + tableTime + " мс");
            Console.WriteLine("Двумерный ступенчатый:        " + stepsTime + " мс");
        }
    }
}
