using System;

namespace Lab1
{
    class Magazine
    {
        private string magazineName;
        private Frequency frequency;
        private DateTime releaseDate;
        private int circulation;
        private Article[] articles;

        public Magazine(string magazineName, Frequency frequency, DateTime releaseDate, int circulation)
        {
            this.magazineName = magazineName;
            this.frequency = frequency;
            this.releaseDate = releaseDate;
            this.circulation = circulation;
            articles = new Article[0];
        }

        public Magazine()
        {
            magazineName = "Маладосць";
            frequency = Frequency.Monthly;
            releaseDate = new DateTime(2026, 10, 1);
            circulation = 3500;
            articles = new Article[0];
        }

        public string MagazineName
        {
            get { return magazineName; }
            set { magazineName = value; }
        }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set { releaseDate = value; }
        }

        public int Circulation
        {
            get { return circulation; }
            set { circulation = value; }
        }

        public Article[] Articles
        {
            get { return articles; }
            set { articles = value; }
        }

        public double AverageRating
        {
            get
            {
                if (articles.Length == 0)
                {
                    return 0;
                }
                double sum = 0;
                for (int i = 0; i < articles.Length; i++)
                {
                    sum += articles[i].Rating;
                }
                return sum / articles.Length;
            }
        }

        public bool this[Frequency value]
        {
            get { return frequency == value; }
        }

        public void AddArticles(params Article[] newArticles)
        {
            Article[] merged = new Article[articles.Length + newArticles.Length];
            articles.CopyTo(merged, 0);
            newArticles.CopyTo(merged, articles.Length);
            articles = merged;
        }

        public override string ToString()
        {
            string text = ToShortString();
            text += "\nСтатьи номера:";
            if (articles.Length == 0)
            {
                text += "\n  (список пуст)";
            }
            for (int i = 0; i < articles.Length; i++)
            {
                text += "\n  " + (i + 1) + ") " + articles[i].ToString();
            }
            return text;
        }

        public virtual string ToShortString()
        {
            return "Журнал \"" + magazineName + "\", периодичность " + frequency +
                   ", выход " + releaseDate.ToShortDateString() +
                   ", тираж " + circulation +
                   ", средний рейтинг " + AverageRating.ToString("0.00");
        }
    }
}
