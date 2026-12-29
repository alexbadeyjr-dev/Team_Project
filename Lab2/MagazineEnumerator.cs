using System.Collections;

namespace Lab2
{
    // Перебирает статьи, авторы которых не входят в список редакторов журнала
    class MagazineEnumerator : IEnumerator
    {
        private ArrayList articles;
        private ArrayList editors;
        private int position;

        public MagazineEnumerator(ArrayList articles, ArrayList editors)
        {
            this.articles = articles;
            this.editors = editors;
            position = -1;
        }

        private bool IsEditor(Person author)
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

        public bool MoveNext()
        {
            while (position < articles.Count - 1)
            {
                position++;
                Article article = (Article)articles[position];
                if (!IsEditor(article.Author))
                {
                    return true;
                }
            }
            return false;
        }

        public void Reset()
        {
            position = -1;
        }

        public object Current
        {
            get { return articles[position]; }
        }
    }
}
