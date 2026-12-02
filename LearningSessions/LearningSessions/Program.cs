using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using LearningSessions;

namespace LearningSessions
{
    class Program
    {
        static List<string> discipline = new();
        static List<string> teacher = new();
        static List<string> group = new();
        static List<Session> session = new();



        static void Main()
        {
            Console.WriteLine("Работу выполнил Сипач Андрей, 2121.");

            while(true)
            {
                string inputLine = NotNull("\nВведите команду:");
                if (inputLine == null) return;
                string[] parts = inputLine.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0];

                if (command == "exit") break;
                else if (command == "help") HelpCommand();
                else if (command == "add")
                {
                    if (parts.Length < 3)
                    {
                        Console.WriteLine("Вы не ввели тип элемента для добавления или значение.");
                        continue;
                    }
                    string type = parts[1];
                    string value = parts[2];
                    switch (type)
                    {
                        case "discipline":
                            AddCommand(value, discipline, "дисциплина");
                            break;
                        case "group":
                            AddCommand(value, group, "группа");
                            break;
                        case "teacher":
                            AddCommand(value, teacher, "преподаватель");
                            break;
                        case "session":
                            AddSession(value);
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для добавления");
                            break;
                    }
                }
                else if (command == "view")
                {
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Вы не ввели тип элемента для просмотра");
                        continue;
                    }
                    string type = parts[1];
                    switch (type)
                    {
                        case "discipline":
                            ViewCommand(discipline, "дисциплина");
                            break;
                        case "group":
                            ViewCommand(group, "учебная группа");
                            break;
                        case "teacher":
                            ViewCommand(teacher, "преподаватель");
                            break;
                        case "session":
                            ViewCommand(session, "занятие");
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для просмотра");
                            break;
                    }
                }
                else Console.WriteLine("Неизвестная команда. Введите \"help\" для просмотра списка команд");
            }
        }

        static void HelpCommand()
        {
            Console.WriteLine("Список команд:");
            Console.WriteLine("exit - выход из программы;");
            Console.WriteLine("add \"тип элемента\" \"элемент\" - добавление;");
            Console.WriteLine("add \"занятие\" \"дисциплина\" - создание занятия по дисциплине;");
            Console.WriteLine("view \"тип элемента\" - просмотр;");
            Console.WriteLine("\nСписок типов элементов:");
            Console.WriteLine("group - группа;");
            Console.WriteLine("discipline - дисциплина;");
            Console.WriteLine("teacher - преподаватель;");
            Console.WriteLine("session - занятие(пара);");
        }

        static void AddCommand(string value, List<string> type, string name)
        {
            value = value.Trim();
            if (type.Contains(value))
            {
                Console.WriteLine($"Уже существует. Введите другое значение({name}).");
            }
            else
            {
                type.Add(value);
                Console.WriteLine($"Добавлено: {name} {value}.");
            }
        }

        static void ViewCommand<T>(List<T> type, string name)
        {
            if (type.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
            else
            {
                Console.WriteLine($"Список типа: {name}");
                for (int i = 0; i < type.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {type[i]}");
                }
            }
        }

        static void AddSession(string value)
        {
            GetArg(discipline, value, "дисциплина");
            string groupInput = NotNull("Введите номер учебной группы: ");
            if (groupInput == null) return;
            GetArg(group, groupInput, "группа");
            string teacherInput = NotNull("Введите данные о преподавателя, который проведёт занятие: ");
            if (teacherInput == null) return;
            GetArg(teacher, teacherInput, "преподаватель");
            string placeInput = NotNull("Введите номер кабинета, где будет занятие: ");
            if (placeInput == null) return;
            int dayIndex = AddNumber("Введите номер дня недели, когда будет занятие: ", 1, 7);
            if (dayIndex == -1) return;
            int pairIndex = AddNumber("Введите номер п/п для проведения пары: ", 1, 6);
            if (pairIndex == -1) return;

            //проверка на пересечение занятий
            for (int i = 0; i < session.Count; i++)
            {
                bool sameTime = dayIndex == session[i].Day && pairIndex == session[i].Pair;
                if (sameTime && groupInput == session[i].Group)
                {
                    Console.WriteLine($"У группы {groupInput} уже есть пара({session[i].Discipline}) в это время.");
                    return;
                }
                if (sameTime && teacherInput == session[i].Teacher)
                {
                    Console.WriteLine($"Преподаватель {teacherInput} будет проводить другую пару ({session[i].Discipline}) в это время.");
                    return;
                }
                if (sameTime && placeInput == session[i].Place)
                {
                    Console.WriteLine($"В кабинете {placeInput} уже назначена пара({session[i].Discipline}).");
                    return;
                }
            } 

            Session sessiondata = new Session { Day = dayIndex, Group = groupInput, Teacher = teacherInput, Discipline = value, Pair = pairIndex, Place = placeInput };
            session.Add(sessiondata);
            Console.WriteLine($"Добавлено занятие: {sessiondata}");
        }

        //для добавления номера пары и дня в занятие
        static int AddNumber(string question, int min, int max)
        {
            while(true)
            {
                string inputLine = NotNull(question);
                if (inputLine == null) break;
                int inputIndex = Parse(inputLine);

                if (inputIndex < min || inputIndex > max)
                {
                    Console.WriteLine("Некорректный ввод.");
                    continue;
                }
                return inputIndex;
            }
            return -1;
        }

        static string NotNull(string question)
        {
            while(true)
            {
                Console.WriteLine($"{question}");
                string inputLine = Console.ReadLine();
                if (inputLine == null)
                {
                    Console.WriteLine("Ввод отменён");
                    return null;
                }
                if (string.IsNullOrEmpty(inputLine))
                {
                    continue;
                }
                return inputLine.Trim();
            }
        }

        //проверка на существование эл-та (дисциплины, преподавателя, т.д.) при создании занятия
        static void GetArg(List<string> type, string inputLine, string name)
        {
            inputLine = inputLine.Trim();
            if (!type.Contains(inputLine))
            {
                Console.WriteLine($"Данного значения({name}) не существует в списке, поэтому создано новое: {inputLine}.");
                type.Add(inputLine);
            }
            return;
        }

        static int Parse(string inputLine)
        {
            if (!int.TryParse(inputLine, out int result))
            {
                return -1;
            }
            else return result;
        }
    }
}