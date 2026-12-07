using LearningSessions;
using System;

namespace LearningSessions
{
    class Program
    {
        static Catalog disciplines = new() { Name = "Дисциплина" };
        static Catalog groups = new() { Name = "Группа" };
        static Catalog teachers = new() { Name = "Преподаватель" };
        static Schedule schedule = new();
        static FileStorage fileAction = new();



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
                else if (command == "delete")
                {
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Вы некорректно ввели тип элемента для удаления.");
                        continue;
                    }
                    string type = parts[1];
                    switch (type)
                    {
                        case "discipline":
                            DeleteCommand(disciplines);
                            break;
                        case "group":
                            DeleteCommand(groups);
                            break;
                        case "teacher":
                            DeleteCommand(teachers);
                            break;
                        case "session":
                            DeleteSession();
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для добавления");
                            break;
                    }
                }
                else if (command == "add")
                {
                    if (parts.Length < 3)
                    {
                        Console.WriteLine("Вы некорректно ввели тип элемента для добавления или значение.");
                        continue;
                    }
                    string type = parts[1];
                    string value = parts[2];
                    switch (type)
                    {
                        case "discipline":
                            AddCommand(value, disciplines);
                            break;
                        case "group":
                            AddCommand(value, groups);
                            break;
                        case "teacher":
                            AddCommand(value, teachers);
                            break;
                        case "session":
                            AddSession(value);
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для добавления");
                            break;
                    }
                }
                else if (command == "update")
                {
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Вы некорректно ввели тип элемента для редактирования.");
                        continue;
                    }
                    string type = parts[1];
                    switch (type)
                    {
                        case "discipline":
                            UpdateCommand(disciplines, type);
                            break;
                        case "group":
                            UpdateCommand(groups, type);
                            break;
                        case "teacher":
                            UpdateCommand(teachers, type);
                            break;
                        case "session":
                            UpdateSession();
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для добавления");
                            break;
                    }
                }
                else if (command == "schedule")
                {
                    if (parts.Length < 3)
                    {
                        Console.WriteLine("Вы некорректно ввели значение для просмотра");
                        continue;
                    }
                    string type = parts[1];
                    string value = parts[2];
                    ViewScheduleCommand(type, value);
                }
                else if (command == "view")
                {
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Вы некорректно ввели тип элемента для просмотра");
                        continue;
                    }
                    string type = parts[1];
                    switch (type)
                    {
                        case "discipline":
                            ViewCommand(disciplines);
                            break;
                        case "group":
                            ViewCommand(groups);
                            break;
                        case "teacher":
                            ViewCommand(teachers);
                            break;
                        case "session":
                            if (schedule.IsEmpty) Console.WriteLine("Список пуст.");
                            else
                            {
                                Console.WriteLine($"Список занятий: ");
                                for (int i = 0; i < schedule.Elements.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1} - {schedule.Elements[i]}");
                                }
                            }
                            break;
                        default:
                            Console.WriteLine("Неизвестный элемент для просмотра");
                            break;
                    }
                }
                else if (command == "save") SaveCommand();
                else if (command == "load") LoadCommand();
                else Console.WriteLine("Неизвестная команда. Введите \"help\" для просмотра списка команд");
            }
        }

        static void HelpCommand()
        {
            Console.WriteLine("Список команд:");
            Console.WriteLine("exit - выход из программы;");
            Console.WriteLine("add \"тип элемента\" \"элемент\" - добавление;");
            Console.WriteLine("add \"занятие\" \"дисциплина\" - создание занятия по дисциплине;");
            Console.WriteLine("delete \"тип элемента\" - удаление;");
            Console.WriteLine("update \"тип элемента\" - редактирование;");
            Console.WriteLine("view \"тип элемента\" - просмотр;");
            Console.WriteLine("schedule \"тип элемента\" \"группа/преподаватель\" - просмотр расписания у группы/преподавателя (принимает тип = group/teacher);");
            Console.WriteLine("save - сохранить расписание;");
            Console.WriteLine("load - загрузить расписание;");

            Console.WriteLine("\nСписок типов элемента:");
            Console.WriteLine("group - группа;");
            Console.WriteLine("discipline - дисциплина;");
            Console.WriteLine("teacher - преподаватель;");
            Console.WriteLine("session - занятие(пара);");
        }

        static void AddCommand(string value, Catalog catalog)
        {
            if (catalog.TryAdd(value)) Console.WriteLine("Добавлено.");
            else Console.WriteLine($"{value} уже есть в списке.");
        }

        static void DeleteCommand(Catalog catalog)
        {
            if (catalog.IsEmpty)
            {
                Console.WriteLine("Удалять нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < catalog.Elements.Count; i++)
            {
                Console.WriteLine($"{i+1} - {catalog.Elements[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для удаления: ");
            idx--;
            if (idx < 0 || idx >= catalog.Elements.Count) return;
            if (idx == -1) return;
            string deletedprop = catalog.Elements[idx];
            if (schedule.NeedUpdate(deletedprop)) Console.WriteLine("Невозможно удалить, так как используется в занятии.");
            else
            {
                if (catalog.TryDelete(idx)) Console.WriteLine("Удалено.");
                else Console.WriteLine("Вы неверно ввели номер эл-та списка.");
            }
        }

        static void UpdateCommand(Catalog catalog, string type)
        {
            if (catalog.IsEmpty)
            {
                Console.WriteLine("Редактировать нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < catalog.Elements.Count; i++)
            {
                Console.WriteLine($"{i+1} - {catalog.Elements[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для редактирования: ");
            idx--;
            if (idx < 0 || idx >= catalog.Elements.Count) return;
            if (idx == -1) return;
            string value = NotNull($"Введите новое значение({catalog.Name}): ");
            if (value == null) return;
            string old = catalog.Elements[idx];
            if (catalog.TryUpdate(value, idx))
            {
                schedule.ReplaceValue(old, value, type);
                Console.WriteLine("Успешное редактирование.");
            }
            else Console.WriteLine("Вы неверно ввели номер эл-та списка.");
        }

        static void ViewCommand(Catalog catalog)
        {
            if (catalog.IsEmpty) Console.WriteLine("Список пуст.");
            else
            {
                Console.WriteLine($"Список типа: {catalog.Name}");
                for (int i = 0; i < catalog.Elements.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {catalog.Elements[i]}");
                }
            }
        }

        static void AddSession(string disciplineInput)
        {
            if (disciplines.TryAdd(disciplineInput)) Console.WriteLine("Этого значения нет в списке, поэтому оно было добавлено.");
            string groupInput = NotNull("Введите номер учебной группы: ");
            if (groupInput == null) return;
            if (groups.TryAdd(groupInput)) Console.WriteLine("Этого значения нет в списке, поэтому оно было добавлено.");
            string teacherInput = NotNull("Введите данные о преподавателя, который проведёт занятие: ");
            if (teacherInput == null) return;
            if (teachers.TryAdd(teacherInput)) Console.WriteLine("Этого значения нет в списке, поэтому оно было добавлено.");
            string placeInput = NotNull("Введите номер кабинета, где будет занятие: ");
            if (placeInput == null) return;
            int dayIndex = AddNumber("Введите номер дня недели, когда будет занятие: ");
            if (dayIndex == -1) return;
            int pairIndex = AddNumber("Введите номер п/п для проведения пары: ");
            if (pairIndex == -1) return;

            if(schedule.TryAdd(dayIndex, groupInput, teacherInput, disciplineInput, pairIndex, placeInput)) Console.WriteLine($"Добавлено занятие");
            else Console.WriteLine($"Не удалось создать занятие");
        }

        static void DeleteSession()
        {
            if (schedule.IsEmpty)
            {
                Console.WriteLine("Удалять нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < schedule.Elements.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {schedule.Elements[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для удаления: ");
            idx--;
            if (idx < 0 || idx >= schedule.Elements.Count) return;
            if (idx == -1) return;
            if (schedule.TryDelete(idx)) Console.WriteLine("Удалено.");
            else Console.WriteLine("Вы неверно ввели номер эл-та списка.");
        }

        static void UpdateSession()
        {
            if (schedule.IsEmpty)
            {
                Console.WriteLine("Редактировать нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < schedule.Elements.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {schedule.Elements[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для редактирования: ");
            idx--;
            if (idx < 0 || idx >= schedule.Elements.Count) return;
            if (idx == -1) return;
            string updateProp = NotNull("Введите тип данных для редактирования(discipline/group/teacher/pair/day/place): ");
            if (updateProp == null) return;
            string value = NotNull("Введите новое значение: ");
            if (value == null) return;
            if (schedule.TryUpdate(value, idx, updateProp, disciplines, groups, teachers)) Console.WriteLine("Успешное редактирование.");
            else Console.WriteLine("Не удалось отредактировать.");
        }

        static void ViewScheduleCommand(string type, string value)
        {
            int k = 0;
            if (schedule.IsEmpty)
            {
                Console.WriteLine("Учебных занятий нет");
                return;
            }
            if (type == "group")
            {
                if (!groups.Elements.Contains(value))
                {
                    Console.WriteLine("Такой учебной группы нет.");
                    return;
                }
                for (int i = 0; i < schedule.Elements.Count; i++)
                {
                    if (schedule.Elements[i].Group == value)
                    {
                        Console.WriteLine(schedule.Elements[i]);
                        k++;
                    }
                }
                if (k == 0)
                {
                    Console.WriteLine("У этой группы нет занятий.");
                    return;
                }
            }
            else if (type == "teacher")
            {
                if (!teachers.Elements.Contains(value))
                {
                    Console.WriteLine("Такого преподавателя нет.");
                    return;
                }
                for (int i = 0; i < schedule.Elements.Count; i++)
                {
                    if (schedule.Elements[i].Teacher == value)
                    {
                        Console.WriteLine(schedule.Elements[i]);
                        k++;
                    }
                }
                if (k == 0)
                {
                    Console.WriteLine("У этого преподавателя нет занятий.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Введите тип данных по которому отобразить расписание(группу или преподавателя)");
                return;
            }
        }

        static void SaveCommand()
        {
            string path = NotNull("Введите путь до директории для сохранения расписания:");
            if (path == null) return;
            if (!Path.Exists(path)) return;
            if (fileAction.TrySave(path, schedule, teachers, groups, disciplines)) Console.WriteLine("Расписание сохранено.");
            else Console.WriteLine("Не удалось сохранить расписание.");
        }

        static void LoadCommand()
        {
            string path = NotNull("Введите путь до директории с расписанием, чтобы его загрузить:");
            if (path == null) return;
            if (!Path.Exists(path))
            {
                Console.WriteLine("Некорректный ввод");
                return;
            }
            string pathSession = path + "\\session.txt";
            string pathTeacher = path + "\\teacher.txt";
            string pathDiscipline = path + "\\discipline.txt";
            string pathGroup = path + "\\group.txt";
            if (teachers.Elements.Count > 0 || disciplines.Elements.Count > 0 || groups.Elements.Count > 0 || schedule.Elements.Count > 0)
            {
                string answer = NotNull("Один или более списков не пустые, вы уверены, что хотите стереть их и загрузить новые? (Y/N)");
                if (!schedule.TryClearElements(answer, teachers, disciplines, groups)) return;
            }
            if (fileAction.TryLoad(path, schedule, teachers, groups, disciplines)) Console.WriteLine("Расписание успешно загружено.");
            else Console.WriteLine("Не удалось загрузить расписание.");
        }

        static int AddNumber(string question)
        {
            string inputLine = NotNull(question);
            if (inputLine == null) return -1;
            if (!int.TryParse(inputLine, out int inputIndex)) return -1;
            return inputIndex;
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
    }
}