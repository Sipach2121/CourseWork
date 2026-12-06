using LearningSessions;
using System;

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
                            DeleteCommand(discipline, "Дисциплина");
                            break;
                        case "group":
                            DeleteCommand(group, "Группа");
                            break;
                        case "teacher":
                            DeleteCommand(teacher, "Преподаватель");
                            break;
                        case "session":
                            DeleteCommand(session, "Занятие");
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
                            UpdateCommand(discipline, "дисциплина");
                            break;
                        case "group":
                            UpdateCommand(group, "группа");
                            break;
                        case "teacher":
                            UpdateCommand(teacher, "преподаватель");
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
                        Console.WriteLine("Вы некорректно ввели тип элемента для добавления или значение.");
                        continue;
                    }
                    string type = parts[1];
                    string value = parts[2];
                    Schedule(type, value);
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
            Console.WriteLine("schedule \"группа/преподаватель\" - просмотр расписания у группы/преподавателя;");
            Console.WriteLine("save - сохранить расписание;");
            Console.WriteLine("load - загрузить расписание;");

            Console.WriteLine("\nСписок типов элемента:");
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

        static void DeleteCommand<T>(List<T> type, string name)
        {
            if (type.Count == 0)
            {
                Console.WriteLine("Редактировать нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < type.Count; i++)
            {
                Console.WriteLine($"{i+1} - {type[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для удаления: ", 1, type.Count);
            if (idx == -1) return;
            Console.WriteLine($"Элемент({name}) удалён из списка");
            if (type is List<string>)
            {
                string deletedprop = type[idx - 1].ToString();
                type.Remove(type[idx - 1]);
                for (int i = 0; i < session.Count; i++)
                {
                    if (deletedprop == session[i].Discipline || deletedprop == session[i].Group || deletedprop == session[i].Teacher)
                    {
                        Console.WriteLine($"Удалённый элемент({name}) был в данных о занятии:\n{session[i]}\n\nОбновите данные!");
                        UpdateSession();
                        continue;
                    }
                }
            }
            else type.Remove(type[idx - 1]);
        }

        static void UpdateCommand(List<string> type, string name)
        {
            if (type.Count == 0)
            {
                Console.WriteLine("Удалять нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < type.Count; i++)
            {
                Console.WriteLine($"{i+1} - {type[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для редактирования: ", 1, type.Count);
            if (idx == -1) return;
            string inputLine = NotNull($"Введите новое значение({name}): ");
            if (inputLine == null) return;
            type[idx - 1] = inputLine;
            Console.WriteLine("Успешное редактирование.");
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

            if (Intersection(dayIndex, pairIndex, groupInput, teacherInput, placeInput, -1)) return;

            Session sessiondata = new Session { Day = dayIndex, Group = groupInput, Teacher = teacherInput, Discipline = value, Pair = pairIndex, Place = placeInput };
            session.Add(sessiondata);
            session.Sort(TimeSort);
            Console.WriteLine($"Добавлено занятие: {sessiondata}");
        }

        static void UpdateSession()
        {
            if (session.Count == 0)
            {
                Console.WriteLine("Редактировать нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < session.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {session[i]}");
            }
            int idx = AddNumber("\nВыберите и напишите номер эл-та списка для редактирования: ", 1, session.Count);
            if (idx == -1) return;
            idx--;
            while (true)
            {
                string updateProp = NotNull("Введите тип данных для редактирования(discipline/group/teacher/pair/day/place): ");
                if (updateProp == null) return;
                switch (updateProp)
                {
                    case "discipline":
                        string inputLine = NotNull("Введите дисциплину: ");
                        if (inputLine == null) return;
                        GetArg(discipline, inputLine, "дисциплина");
                        session[idx].Discipline = inputLine;
                        Console.WriteLine("Успешное редактирование.");
                        return;
                    case "group":
                        inputLine = NotNull("Введите номер группы: ");
                        if (inputLine == null) return;
                        GetArg(group, inputLine, "группа");
                        if (Intersection(session[idx].Day, session[idx].Pair, inputLine, session[idx].Teacher, session[idx].Place, idx)) return;
                        session[idx].Group = inputLine;
                        Console.WriteLine("Успешное редактирование.");
                        return;
                    case "teacher":
                        inputLine = NotNull("Введите данные о преподавателе: ");
                        if (inputLine == null) return;
                        GetArg(teacher, inputLine, "преподаватель");
                        if(Intersection(session[idx].Day, session[idx].Pair, session[idx].Group, inputLine, session[idx].Place, idx)) return;
                        session[idx].Teacher = inputLine;
                        Console.WriteLine("Успешное редактирование.");
                        return;
                    case "pair":
                        int inputIndex = AddNumber("Введите номер п/п для проведения пары: ", 1, 6);
                        if (inputIndex == -1) return;
                        if (Intersection(session[idx].Day, inputIndex, session[idx].Group, session[idx].Teacher, session[idx].Place, idx)) return;
                        session[idx].Pair = inputIndex;
                        session.Sort(TimeSort);
                        Console.WriteLine("Успешное редактирование.");
                        return;
                    case "day":
                        inputIndex = AddNumber("Введите номер дня недели, когда будет занятие: ", 1, 7);
                        if (inputIndex == -1) return;
                        if (Intersection(inputIndex, session[idx].Pair, session[idx].Group, session[idx].Teacher, session[idx].Place, idx)) return;
                        session[idx].Day = inputIndex;
                        session.Sort(TimeSort);
                        Console.WriteLine("Успешное редактирование.");
                        return;
                    case "place":
                        inputLine = NotNull("Введите номер кабинета: ");
                        if (inputLine == null) return;
                        if (Intersection(session[idx].Day, session[idx].Pair, session[idx].Group, session[idx].Teacher, inputLine, idx)) return;
                        session[idx].Place = inputLine;
                        Console.WriteLine("Успешное редактирование.");
                        return;
                    default:
                        Console.WriteLine("Неверный ввод типа данных. Попробуйте снова.");
                        continue;
                }
            }
        }

        static void Schedule(string type, string value)
        {
            int k = 0;
            if (session.Count == 0)
            {
                Console.WriteLine("Учебных занятий нет");
                return;
            }
            if (type == "group")
            {
                if (!group.Contains(value))
                {
                    Console.WriteLine("Такой учебной группы нет.");
                    return;
                }
                for (int i = 0; i < session.Count; i++)
                {
                    if (session[i].Group == value)
                    {
                        Console.WriteLine(session[i]);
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
                if (!teacher.Contains(value))
                {
                    Console.WriteLine("Такого преподавателя нет.");
                    return;
                }
                for (int i = 0; i < session.Count; i++)
                {
                    if (session[i].Teacher == value)
                    {
                        Console.WriteLine(session[i]);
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
            string pathSession = path + "\\session.txt";
            string pathTeacher = path + "\\teacher.txt";
            string pathDiscipline = path + "\\discipline.txt";
            string pathGroup = path + "\\group.txt";
            string[] sessionData = new string[session.Count];
            for (int i = 0; i < session.Count; i++)
            {
                sessionData[i] = session[i].ToFileString();
            }
            File.WriteAllLines(pathSession, sessionData);
            File.WriteAllLines(pathTeacher, teacher);
            File.WriteAllLines(pathGroup, group);
            File.WriteAllLines(pathDiscipline, discipline);

            Console.WriteLine($"Расписание сохранено в директорию: {path}");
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
            if (teacher.Count > 0 || discipline.Count > 0 || group.Count > 0 || session.Count > 0)
            {
                string answer = NotNull("Один или более списков не пустые, вы уверены, что хотите стереть их и загрузить новые? (Y/N)");
                if (answer == "n" || answer == "N") return;
                else if (answer == "y" || answer == "Y")
                {
                    teacher.Clear();
                    discipline.Clear();
                    group.Clear();
                    session.Clear();
                }
                else
                {
                    Console.WriteLine("Некорректный ввод");
                    return;
                }
            }
            if (File.Exists(pathTeacher))
            {
                teacher = File.ReadAllLines(pathTeacher).ToList();
            }
            if (File.Exists(pathDiscipline))
            {
                discipline = File.ReadAllLines(pathDiscipline).ToList();
            }
            if (File.Exists(pathGroup))
            {
                group = File.ReadAllLines(pathGroup).ToList();
            }
            if (File.Exists(pathSession))
            {
                string[] sessionData = File.ReadAllLines(pathSession);
                for (int i = 0; i < sessionData.Length; i++)
                {
                    string parts = sessionData[i];
                    string[] sessionDataParts = parts.Split('|', 6, StringSplitOptions.RemoveEmptyEntries);
                    if (sessionDataParts.Length < 6) Console.WriteLine($"Занятие({sessionData[i]}) не загружено. Неверный формат.");
                    else
                    {
                        int dayIndex = Parse(sessionDataParts[0]);
                        int pairIndex = Parse(sessionDataParts[1]);
                        if (pairIndex == -1 || dayIndex == -1) Console.WriteLine($"Занятие({sessionData[i]}) не загружено. Неверный формат дня или пары.");
                        else session.Add(new Session { Day = Parse(sessionDataParts[0]), Pair = Parse(sessionDataParts[1]), Group = sessionDataParts[2], Place = sessionDataParts[3], Teacher = sessionDataParts[4], Discipline = sessionDataParts[5] });
                    }
                }
                session.Sort(TimeSort);
            }
            Console.WriteLine("Расписание загружено.");
        }

        //проверка на пересечение занятий
        static bool Intersection(int dayIndex, int pairIndex, string groupInput, string teacherInput, string placeInput, int skipIndex)
        {
            for (int i = 0; i < session.Count; i++)
            {
                if (i == skipIndex) continue;
                bool sameTime = dayIndex == session[i].Day && pairIndex == session[i].Pair;
                if (sameTime && groupInput == session[i].Group)
                {
                    Console.WriteLine($"У группы {groupInput} уже есть пара({session[i].Discipline}) в это время.");
                    return true;
                }
                if (sameTime && teacherInput == session[i].Teacher)
                {
                    Console.WriteLine($"Преподаватель {teacherInput} будет проводить другую пару ({session[i].Discipline}) в это время.");
                    return true;
                }
                if (sameTime && placeInput == session[i].Place)
                {
                    Console.WriteLine($"В кабинете {placeInput} уже назначена пара({session[i].Discipline}).");
                    return true;
                }
            }
            return false;
        }

        static int TimeSort(Session a, Session b)
        {
            int daydiff = a.Day - b.Day;
            if (daydiff == 0) return a.Pair - b.Pair;
            else return daydiff;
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