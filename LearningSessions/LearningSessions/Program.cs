using System;
using System.Text;

namespace LearningSessionsApp
{
    class Program
    {
        static List<string> discipline = new();
        static List<string> teacher = new();
        static List<string> group = new();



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
                else if (command == "help") Help();
                else if (command == "add")
                {
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Вы не ввели тип элемента для добавления");
                        continue;
                    }
                    string type = parts[1];
                    switch (type)
                    {
                        case "discipline":
                            Add(parts, discipline, "дисциплина");
                            break;
                        case "group":
                            Add(parts, group, "группа");
                            break;
                        case "teacher":
                            Add(parts, teacher, "преподаватель");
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
                            View(discipline, "дисциплина");
                            break;
                        case "group":
                            View(group, "группа");
                            break;
                        case "teacher":
                            View(teacher, "преподаватель");
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для просмотра");
                            break;
                    }
                }
                else Console.WriteLine("Неизвестная команда. Введите \"help\" для просмотра списка команд");
            }
        }

        static void Help()
        {
            Console.WriteLine("Список команд:");
            Console.WriteLine("exit - выход из программы;");
            Console.WriteLine("add \"тип элемента\" \"элемент\" - добавление;");
            Console.WriteLine("view \"тип элемента\" - просмотр;");
            Console.WriteLine("\nСписок типов элементов:");
            Console.WriteLine("group - группа;");
            Console.WriteLine("discipline - дисциплина;");
            Console.WriteLine("teacher - преподаватель;");
        }

        static void Add(string[] parts, List<string> type, string name)
        {
            if (parts.Length <3)
            {
                Console.WriteLine($"Введите значение({name}).");
                return;
            }
            string arg = parts[2];
            arg = arg.Trim();
            if (type.Contains(arg))
            {
                Console.WriteLine($"Уже существует. Введите другое значение({name})");
            }
            else
            {
                type.Add(arg);
                Console.WriteLine($"Добавлено: {name} {arg}");
            }
        }

        static void View(List<string> type, string name)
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
    }
}