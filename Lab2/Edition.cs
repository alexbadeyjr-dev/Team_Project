using System;

namespace Lab2
{
    class Edition
    {
        protected string editionName;
        protected DateTime releaseDate;
        protected int circulation;

        public Edition(string editionName, DateTime releaseDate, int circulation)
        {
            this.editionName = editionName;
            this.releaseDate = releaseDate;
            Circulation = circulation;
        }

        public Edition()
        {
            editionName = "Маладосць";
            releaseDate = new DateTime(2026, 10, 1);
            circulation = 3500;
        }

        public string EditionName
        {
            get { return editionName; }
            set { editionName = value; }
        }

        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set { releaseDate = value; }
        }

        public int Circulation
        {
            get { return circulation; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Тираж не может быть отрицательным. Допустимые значения: 0 и больше.");
                }
                circulation = value;
            }
        }

        public virtual object DeepCopy()
        {
            return new Edition(editionName, releaseDate, circulation);
        }

        public override bool Equals(object obj)
        {
            Edition other = obj as Edition;
            if (other == null)
            {
                return false;
            }
            return editionName == other.editionName && releaseDate == other.releaseDate && circulation == other.circulation;
        }

        public override int GetHashCode()
        {
            return editionName.GetHashCode() ^ releaseDate.GetHashCode() ^ circulation.GetHashCode();
        }

        public static bool operator ==(Edition left, Edition right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }
            if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }
            return left.Equals(right);
        }

        public static bool operator !=(Edition left, Edition right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return "Издание \"" + editionName + "\", выход " + releaseDate.ToShortDateString() + ", тираж " + circulation;
        }
    }
}
