namespace Lab1
{
    class Article
    {
        public Person Author { get; set; }
        public string Title { get; set; }
        public double Rating { get; set; }

        public Article(Person author, string title, double rating)
        {
            Author = author;
            Title = title;
            Rating = rating;
        }

        public Article()
        {
            Author = new Person();
            Title = "Без названия";
            Rating = 0.0;
        }

        public override string ToString()
        {
            return "\"" + Title + "\" - " + Author.ToShortString() + ", рейтинг " + Rating.ToString("0.0");
        }
    }
}
