using System;

namespace LearningSessions
{
    public class Session
    {
        public string Discipline { get; set; }
        public string Teacher { get; set; }
        public string Group { get; set; }
        public int Day { get; set; }
        public int Pair { get; set; }
        public string Place { get; set; }
        
        static string[] DayNames = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
        public override string ToString()
        {
            if (Day < 1 || Day > 7) return "Неккоректо введён день недели для проведения занятия.";
            else if (Pair < 1 || Pair > 6) return "Некорректно введён номер пары.";
            else return $"{DayNames[Day-1]}, {Pair} пара, группа: {Group}, кабинет: {Place} - {Teacher}, {Discipline}";
        }
    }
}
