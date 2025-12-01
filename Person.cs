namespace DAY_10
{
    public class Person
    {
        // 🔹 приватные поля
        private string _name;
        private string _surname;
        private DateTime _date;

        // 🔹 конструкторы
        public Person(string name, string surname, DateTime date)
        {
            _name = name;
            _surname = surname;
            _date = date;
        }

        public Person()
        {
            _name = "Вадим";
            _surname = "Богданов";
            _date = DateTime.Now;
        }

        // 🔹 публичные свойства для доступа
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Surname
        {
            get { return _surname; }
            set { _surname = value; }
        }

        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        // 🔹 свойство для изменения только года
        public int NewDate
        {
            get { return _date.Year; }
            set { _date = new DateTime(value, _date.Month, _date.Day); }
        }

        // 🔹 методы
        public override string ToString()
        {
            return $"Name: {Name}, Surname: {Surname}, Date: {Date}";
        }

        public virtual string ToShortString()
        {
            return $"Name: {Name}, Surname: {Surname}";
        }
    }
}
