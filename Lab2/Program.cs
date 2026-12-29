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

            Edition first = new Edition("Полымя", new DateTime(2026, 11, 14), 5200);
            Edition second = new Edition("Полымя", new DateTime(2026, 11, 14), 5200);
            Console.WriteLine("\nСравнение двух изданий с одинаковыми данными:");
            Console.WriteLine("  Ссылки равны (ReferenceEquals): " + ReferenceEquals(first, second));
            Console.WriteLine("  Объекты равны (first == second): " + (first == second));
            Console.WriteLine("  Хэш-код первого: " + first.GetHashCode());
            Console.WriteLine("  Хэш-код второго: " + second.GetHashCode());

            Person personA = new Person("Ганна", "Савіцкая", new DateTime(1998, 6, 21));
            Person personB = new Person("Ганна", "Савіцкая", new DateTime(1998, 6, 21));
            Console.WriteLine("\nСравнение двух Person с одинаковыми данными:");
            Console.WriteLine("  Ссылки равны: " + ReferenceEquals(personA, personB) + ", объекты равны: " + (personA == personB));
            Console.WriteLine("  Хэш-коды: " + personA.GetHashCode() + " и " + personB.GetHashCode());

            Console.WriteLine("\nПопытка задать отрицательный тираж:");
            try
            {
                first.Circulation = -100;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("  Ошибка: " + ex.Message);
            }

            Person editorSavickaya = new Person("Ганна", "Савіцкая", new DateTime(1998, 6, 21));
            Person editorZhuk = new Person("Мікіта", "Жук", new DateTime(2001, 1, 9));
            Person editorKastsyuk = new Person("Пятрусь", "Касцюк", new DateTime(1979, 2, 17));

            Magazine magazine = new Magazine("Бярозка", Frequency.Monthly, new DateTime(2026, 9, 5), 4100);
            magazine.AddEditors(editorSavickaya, editorZhuk, editorKastsyuk);
            magazine.AddArticles(
                new Article(new Person("Ганна", "Савіцкая", new DateTime(1998, 6, 21)), "Восень у Белавежскай пушчы", 8.4),
                new Article(new Person("Вольга", "Ляўковіч", new DateTime(1995, 12, 2)), "Рамёствы Палесся", 9.0),
                new Article(new Person("Мікіта", "Жук", new DateTime(2001, 1, 9)), "Старыя вуліцы Гродна", 7.1),
                new Article(new Person("Янка", "Багдановіч", new DateTime(2000, 8, 30)), "Студэнцкі тэатр у Віцебску", 6.5),
                new Article(new Person("Вольга", "Ляўковіч", new DateTime(1995, 12, 2)), "Зімовыя азёры Браслаўшчыны", 8.8));

            Console.WriteLine("\nЖурнал (ToString):");
            Console.WriteLine(magazine.ToString());
            Console.WriteLine("\nЖурнал (ToShortString):");
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\nСвойство Edition для журнала:");
            Console.WriteLine(magazine.Edition.ToString());

            Magazine copy = (Magazine)magazine.DeepCopy();
            magazine.EditionName = "Маладосць";
            magazine.Circulation = 9999;
            ((Article)magazine.Articles[0]).Title = "Изменённая статья";
            ((Article)magazine.Articles[0]).Rating = 1.0;
            ((Person)magazine.Editors[0]).LastName = "Изменённая";

            Console.WriteLine("\nИсходный журнал после изменений:");
            Console.WriteLine(magazine.ToString());
            Console.WriteLine("\nПолная копия (не должна измениться):");
            Console.WriteLine(copy.ToString());

            Console.WriteLine("\nСтатьи с рейтингом больше 8:");
            foreach (Article article in copy.ArticlesWithRatingAbove(8.0))
            {
                Console.WriteLine("  - " + article.ToString());
            }

            Console.WriteLine("\nСтатьи, в названии которых есть \"азёры\" или \"Палесся\":");
            foreach (Article article in copy.ArticlesWithTitleContaining("Палесся"))
            {
                Console.WriteLine("  - " + article.ToString());
            }

            Console.WriteLine("\nДополнительное задание");
            Console.WriteLine("Статьи, авторы которых не являются редакторами (foreach по журналу):");
            foreach (Article article in copy)
            {
                Console.WriteLine("  - " + article.ToString());
            }

            Console.WriteLine("\nСтатьи, авторы которых являются редакторами:");
            foreach (Article article in copy.ArticlesByEditors())
            {
                Console.WriteLine("  - " + article.ToString());
            }

            Console.WriteLine("\nРедакторы, у которых нет статей в журнале:");
            foreach (Person editor in copy.EditorsWithoutArticles())
            {
                Console.WriteLine("  - " + editor.ToString());
            }
        }
    }
}
