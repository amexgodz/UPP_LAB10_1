using System;

namespace DAY_10

{
    public class Magazine
    {
        private string _name;
        private Frequency _frequency;
        private DateTime _releaseDate;
        private int _circulation;
        private Article[] _articles;
        public Magazine (string name,Frequency frequency,DateTime releaseDate,int circulation)
        {
            _name = name;
            _frequency = frequency;
            _releaseDate = releaseDate;
            _circulation = circulation;
            _articles = new Article[0];
        }
        public Magazine()
        {
            _name = "Без названия";
            _frequency = Frequency.Monthly;
            _releaseDate= DateTime.Now;
            _circulation = 0;
            _articles = new Article[0];
        }
        public string Name { get => _name;  set => _name = value; }
        public Frequency Frequency { get => _frequency; set => _frequency = value; }
        public DateTime ReleaseDate { get => _releaseDate; set => _releaseDate = value; }   
        public int Circulation { get => _circulation; set => _circulation = value; }
        public Article[] Articles { get => _articles;  set => _articles = value; }
        public double AverageRating
        {
            get
            {
                if (_articles.Length == 0) return 0.0;
                double sum = 0.0;
                foreach (var article in _articles)
                    sum += article.Rating;
                return sum / _articles.Length;
            }
        }
        public bool this[Frequency freq] => _frequency == freq;
        public void AddArticles(params Article[] newArticles)
        {
            int oldLength = _articles.Length;
            Array.Resize(ref _articles, oldLength + newArticles.Length);
            for (int i = 0; i < newArticles.Length; i++)
                _articles[oldLength + i] = newArticles[i];
        }
        public override string ToString()
        {
            string result = $"Журнал: {_name}, Периодичность: {_frequency}, Дата выхода: {_releaseDate}, Тираж: {_circulation}\n";
            result += "Статьи:\n";
            foreach (var article in _articles)
                result+=article.ToString()+"\n";
            return result;
        }
        public virtual string ToShortString()
        {
            return $"Журнал: {_name}, Периодичность: {_frequency}, Дата выхода: {_releaseDate}, Тираж: {_circulation}, Средний рейтинг статей: {AverageRating}";
        }
    }
}