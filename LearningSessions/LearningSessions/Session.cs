using System;

namespace LearningSessions
{
    public class Session
    {
        public string Discipline { get; set; }
        public string Teacher { get; set; }
        public string Group { get; set; }
        private int _day;
        private int _pair;
        public string Place { get; set; }
        

        static string[] DayNames = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

        public int Day
        {
            get => _day;
            set
            {
                if (value < 1 || value > 7) throw new ArgumentException("Неверно указан день недели(должно быть от 1 до 7).");
                _day = value;
            }
        }

        public int Pair
        {
            get => _pair;
            set
            {
                if (value < 1 || value > 6) throw new ArgumentException("Неверно указан номер пары(должно быть от 1 до 6).");
                _pair = value;
            }
        }

        public override string ToString()
        {
            return $"{DayNames[Day-1]} | {Pair} пара | группа: {Group} | кабинет: {Place} | {Teacher} - {Discipline}";
        }

        public string ToFileString()
        {
            return $"{Day}|{Pair}|{Group}|{Place}|{Teacher}|{Discipline}";
        }
    }
}
