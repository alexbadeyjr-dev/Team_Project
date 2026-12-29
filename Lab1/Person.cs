using System;

namespace Lab1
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

        // год рождения хранится внутри даты, отдельного поля для него нет
        public int BirthYear
        {
            get { return birthday.Year; }
            set { birthday = new DateTime(value, birthday.Month, birthday.Day); }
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
