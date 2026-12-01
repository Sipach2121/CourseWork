using System;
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
                Console.Write("\nВведите команду:\n");
                string inputLine = Console.ReadLine();
                if (inputLine == null) return;
                inputLine = inputLine.Trim();
                if (string.IsNullOrEmpty(inputLine)) continue;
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
                            AddSession(value, session, "занятие");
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
                            ViewCommand(group, "группа");
                            break;
                        case "teacher":
                            ViewCommand(teacher, "преподаватель");
                            break;
                        case "session":
                            ViewSession();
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

        static void ViewCommand(List<string> type, string name)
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

        static void AddSession(string value, List<Session> type, string name)
        {
            GetArg(discipline, value, "дисциплина");
            Console.Write("Введите группу, у которой будет занятие: ");
            string groupInput = Console.ReadLine();
            if (groupInput == null) return;
            GetArg(group, groupInput, "группа");
            Console.Write("Введите данные о преподавателе, который будет вести занятие: ");
            string teacherInput = Console.ReadLine();
            if (teacherInput == null) return;
            GetArg(teacher, teacherInput, "преподаватель");
            Console.Write("Введите кабинет, где будет занятие: ");
            string placeInput = Console.ReadLine();
            if (placeInput == null) return;
            Console.Write("Введите день, когда будет занятие: ");
            string dayInput = Console.ReadLine();
            if (dayInput == null) return;
            Console.Write("Введите номер пары п/п, которой будет занятие: ");
            string pairInput = Console.ReadLine();
            if (pairInput == null) return;
            int dayIndex = Parse(dayInput);
            int pairIndex = Parse(pairInput);

            Session sessiondata = new Session { Day = dayIndex, Group = groupInput.Trim(), Teacher = teacherInput.Trim(), Discipline = value.Trim(), Pair = pairIndex, Place = placeInput };
            session.Add(sessiondata);
            Console.WriteLine(sessiondata);
        }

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

        static void ViewSession()
        {
            if (session.Count == 0)
            {
                Console.WriteLine("Список пуст.");
            }
            else
            {
                Console.WriteLine($"Список занятий");
                for (int i = 0; i < session.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {session[i]}");
                }
            }
        }

        static int Parse(string inputLine)
        {
            if (!int.TryParse(inputLine, out int result))
            {
                Console.WriteLine("Некорректный ввод");
                return 0;
            }
            else return result;
        }
    }
}