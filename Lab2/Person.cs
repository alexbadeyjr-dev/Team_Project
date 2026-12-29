using System;

namespace Lab2
{
    class Person
    {
        private string firstName;
        private string lastName;
        private DateTime birthday;

        public Person(string firstName, string lastName, DateTime birthday)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.birthday = birthday;
        }

        public Person()
        {
            firstName = "Алесь";
            lastName = "Кавалёў";
            birthday = new DateTime(2004, 3, 12);
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public DateTime Birthday
        {
            get { return birthday; }
            set { birthday = value; }
        }

        public int BirthYear
        {
            get { return birthday.Year; }
            set { birthday = new DateTime(value, birthday.Month, birthday.Day); }
        }

        public override bool Equals(object obj)
        {
            Person other = obj as Person;
            if (other == null)
            {
                return false;
            }
            return firstName == other.firstName && lastName == other.lastName && birthday == other.birthday;
        }

        public override int GetHashCode()
        {
            return firstName.GetHashCode() ^ lastName.GetHashCode() ^ birthday.GetHashCode();
        }

        public static bool operator ==(Person left, Person right)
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

        public static bool operator !=(Person left, Person right)
        {
            return !(left == right);
        }

        public virtual object DeepCopy()
        {
            return new Person(firstName, lastName, birthday);
        }

        public override string ToString()
        {
            return firstName + " " + lastName + ", дата рождения " + birthday.ToShortDateString();
        }

        public virtual string ToShortString()
        {
            return firstName + " " + lastName;
        }
    }
}
