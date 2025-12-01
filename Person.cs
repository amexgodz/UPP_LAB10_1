namespace DAY_10
{
    class Person {
    protected string Name;
    protected string Surname;
    protected DateTime Date;

    public Person(string name, string surname, DateTime date) {
        this.Name = name;
        this.Surname = surname;
        this.Date = date;
    }

    public Person() {
        this.Name = "Вадим";
        this.Surname = "Богданов";
        this.Date = DateTime.Now;
    }

    public string NameA{
        get {return Name;}
        set {Name = value;}
    }
    public string SurnameA{
        get {return Surname;}
        set {Surname = value;}
    }
    public DateTime DateA{
        get {return Date;}
        set {Date = value;}
    }

    public int newDate {
        get {return Date.Year;}
        set {Date = new DateTime(value, Date.Month, Date.Day);}
    }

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