using System;
using System.Collections;

namespace Lab2
{
    class Magazine : Edition, IRateAndCopy, IEnumerable
    {
        private Frequency frequency;
        private ArrayList editors;
        private ArrayList articles;

        public Magazine(string editionName, Frequency frequency, DateTime releaseDate, int circulation)
            : base(editionName, releaseDate, circulation)
        {
            this.frequency = frequency;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Magazine()
            : base()
        {
            frequency = Frequency.Monthly;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public ArrayList Editors
        {
            get { return editors; }
            set { editors = value; }
        }

        public ArrayList Articles
        {
            get { return articles; }
            set { articles = value; }
        }

        // средний рейтинг статей журнала
        public double Rating
        {
            get
            {
                if (articles.Count == 0)
                {
                    return 0;
                }
                double sum = 0;
                foreach (Article article in articles)
                {
                    sum += article.Rating;
                }
                return sum / articles.Count;
            }
        }

        public Edition Edition
        {
            get { return new Edition(editionName, releaseDate, circulation); }
            set
            {
                editionName = value.EditionName;
                releaseDate = value.ReleaseDate;
                Circulation = value.Circulation;
            }
        }

        public void AddArticles(params Article[] newArticles)
        {
            foreach (Article article in newArticles)
            {
                articles.Add(article);
            }
        }

        public void AddEditors(params Person[] newEditors)
        {
            foreach (Person editor in newEditors)
            {
                editors.Add(editor);
            }
        }

        public override object DeepCopy()
        {
            Magazine copy = new Magazine(editionName, frequency, releaseDate, circulation);
            foreach (Person editor in editors)
            {
                copy.editors.Add(((Person)editor).DeepCopy());
            }
            foreach (Article article in articles)
            {
                copy.articles.Add(((Article)article).DeepCopy());
            }
            return copy;
        }

        public override string ToString()
        {
            string text = "Журнал \"" + editionName + "\", периодичность " + frequency +
                          ", выход " + releaseDate.ToShortDateString() + ", тираж " + circulation;
            text += "\nРедакторы:";
            foreach (Person editor in editors)
            {
                text += "\n  - " + editor.ToShortString();
            }
            text += "\nСтатьи:";
            foreach (Article article in articles)
            {
                text += "\n  - " + article.ToString();
            }
            return text;
        }

        public virtual string ToShortString()
        {
            return "Журнал \"" + editionName + "\", периодичность " + frequency +
                   ", выход " + releaseDate.ToShortDateString() + ", тираж " + circulation +
                   ", средний рейтинг " + Rating.ToString("0.00");
        }

        // статьи с рейтингом больше заданного
        public IEnumerable ArticlesWithRatingAbove(double minRating)
        {
            foreach (Article article in articles)
            {
                if (article.Rating > minRating)
                {
                    yield return article;
                }
            }
        }

        // статьи, в названии которых встречается заданная строка
        public IEnumerable ArticlesWithTitleContaining(string text)
        {
            foreach (Article article in articles)
            {
                if (article.Title.Contains(text))
                {
                    yield return article;
                }
            }
        }

        // статьи, авторы которых являются редакторами журнала
        public IEnumerable ArticlesByEditors()
        {
            foreach (Article article in articles)
            {
                if (IsAuthorEditor(article.Author))
                {
                    yield return article;
                }
            }
        }

        // редакторы, у которых нет статей в журнале
        public IEnumerable EditorsWithoutArticles()
        {
            foreach (Person editor in editors)
            {
                bool hasArticle = false;
                foreach (Article article in articles)
                {
                    if (article.Author == editor)
                    {
                        hasArticle = true;
                        break;
                    }
                }
                if (!hasArticle)
                {
                    yield return editor;
                }
            }
        }

        private bool IsAuthorEditor(Person author)
        {
            foreach (Person editor in editors)
            {
                if (editor == author)
                {
                    return true;
                }
            }
            return false;
        }

        // foreach по журналу выдаёт статьи, авторы которых не являются редакторами
        public IEnumerator GetEnumerator()
        {
            return new MagazineEnumerator(articles, editors);
        }
    }
}
