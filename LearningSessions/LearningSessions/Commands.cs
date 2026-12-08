using System;

namespace LearningSessions
{
    public interface ICommand
    {
        string Name { get; }
        string Description { get; }
        void Execute(string[] parts, LSApp app);
    }



    public class HelpCommand : ICommand
    {
        public string Name => "help";
        public string Description => "help - список команд;";
        public void Execute(string[] parts, LSApp app)
        {
            Console.WriteLine("Список команд:");
            for (int i = 0; i < app.commands.Count; i++)
            {
                Console.WriteLine(app.commands[i].Description);
            }
            Console.WriteLine("\nСписок типов элемента:");
            Console.WriteLine("group - группа;");
            Console.WriteLine("discipline - дисциплина;");
            Console.WriteLine("teacher - преподаватель;");
            Console.WriteLine("session - занятие(пара);");
        }
    }



    public class AddCommand : ICommand
    {
        public string Name => "add";
        public string Description => "add \"тип элемента\" \"элемент\" - добавление.";
        public void Execute(string[] parts, LSApp app)
        {
            if (parts.Length < 3)
            {
                Console.WriteLine("Вы некорректно ввели тип элемента или значение.");
                return;
            }
            string type = parts[1];
            string value = parts[2];
            switch (type)
            {
                case "discipline":
                    Add(value, app.disciplines);
                    break;
                case "group":
                    Add(value, app.groups);
                    break;
                case "teacher":
                    Add(value, app.teachers);
                    break;
                case "session":
                    AddSession(value, app.schedule, app.disciplines, app.groups, app.teachers);
                    break;
                default:
                    Console.WriteLine("Неизвестный элемент для добавления.");
                    break;
            }
        }
        static void Add(string value, Catalog catalog)
        {
            if (catalog.TryAdd(value)) Console.WriteLine("Добавлено.");
            else Console.WriteLine($"{value} уже есть в списке.");
        }
        static void AddSession(string disciplineInput, Schedule schedule, Catalog disciplinesCat, Catalog groupsCat, Catalog teachersCat)
        {
            if (disciplinesCat.TryAdd(disciplineInput)) Console.WriteLine("Этого значения нет в списке, поэтому оно было добавлено.");
            string groupInput = AppCommand.NotNull("Введите номер учебной группы: ");
            if (groupInput == null) return;
            if (groupsCat.TryAdd(groupInput)) Console.WriteLine("Этого значения нет в списке, поэтому оно было добавлено.");
            string teacherInput = AppCommand.NotNull("Введите данные о преподавателя, который проведёт занятие: ");
            if (teacherInput == null) return;
            if (teachersCat.TryAdd(teacherInput)) Console.WriteLine("Этого значения нет в списке, поэтому оно было добавлено.");
            string placeInput = AppCommand.NotNull("Введите номер кабинета, где будет занятие: ");
            if (placeInput == null) return;
            int dayIndex = AppCommand.AddNumber("Введите номер дня недели, когда будет занятие: ", 1, 7);
            if (dayIndex == -1) return;
            if (dayIndex == -2)
            {
                Console.WriteLine("Некорректный ввод. Введите день недели(от 1 до 7)");
                return;
            }
            int pairIndex = AppCommand.AddNumber("Введите номер п/п для проведения пары: ", 1, 6);
            if (pairIndex == -1) return;
            if (pairIndex == -2)
            {
                Console.WriteLine("Некорректный ввод. Введите номер пары(от 1 до 6)");
                return;
            }
            int cause = schedule.TryAdd(dayIndex, groupInput, teacherInput, disciplineInput, pairIndex, placeInput);
            if (cause == 0) 
                Console.WriteLine($"Добавлено занятие");
            else if(cause == 1)
                Console.WriteLine($"Не удалось создать. У группы уже есть занятие в это время");
            else if (cause == 2)
                Console.WriteLine($"Не удалось создать. Преподаватель проводит занятие в это время");
            else if (cause == 3)
                Console.WriteLine($"Не удалось создать. Кабинет занят в это время");
            else 
                Console.WriteLine($"Не удалось создать.");
        }
    }



    public class DeleteCommand : ICommand
    {
        public string Name => "delete";
        public string Description => "delete \"тип элемента\" - удаление;";
        public void Execute(string[] parts, LSApp app)
        {
            if (parts.Length < 2)
            {
                Console.WriteLine("Вы некорректно ввели тип элемента.");
                return;
            }
            string type = parts[1];
            switch (type)
            {
                case "discipline":
                    Delete(app.disciplines, app.schedule);
                    break;
                case "group":
                    Delete(app.groups, app.schedule);
                    break;
                case "teacher":
                    Delete(app.teachers, app.schedule);
                    break;
                case "session":
                    DeleteSession(app.schedule);
                    break;
                default:
                    Console.WriteLine("Неизвестный элемент для удаления.");
                    break;
            }
        }
        static void Delete(Catalog catalog, Schedule schedule)
        {
            if (catalog.IsEmpty)
            {
                Console.WriteLine("Удалять нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < catalog.Elements.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {catalog.Elements[i]}");
            }
            int idx = AppCommand.AddNumber("\nВыберите и напишите номер эл-та списка для удаления: ", 1, catalog.Elements.Count);
            if (idx == -1) return;
            if (idx == -2)
            {
                Console.WriteLine("Некорректный ввод. Введите номер эл-та, который есть в списке");
                return;
            }
            idx--;
            string deletedprop = catalog.Elements[idx];
            if (schedule.NeedUpdate(deletedprop)) Console.WriteLine("Невозможно удалить, так как используется в занятии.");
            else
            {
                if (catalog.TryDelete(idx)) Console.WriteLine("Удалено.");
                else Console.WriteLine("Вы неверно ввели номер эл-та списка.");
            }
        }
        static void DeleteSession(Schedule schedule)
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
            int idx = AppCommand.AddNumber("\nВыберите и напишите номер эл-та списка для удаления: ", 1, schedule.Elements.Count);
            if (idx == -1) return;
            if (idx == -2)
            {
                Console.WriteLine("Некорректный ввод. Введите номер эл-та, который есть в списке");
                return;
            }
            idx--;
            if (schedule.TryDelete(idx)) Console.WriteLine("Удалено.");
            else Console.WriteLine("Вы неверно ввели номер эл-та списка.");
        }
    }



    public class UpdateCommand : ICommand
    {
        public string Name => "update";
        public string Description => "update \"тип элемента\" - редактирование;";
        public void Execute(string[] parts, LSApp app)
        {
            if (parts.Length < 2)
            {
                Console.WriteLine("Вы некорректно ввели тип элемента для редактирования.");
                return;
            }
            string type = parts[1];
            switch (type)
            {
                case "discipline":
                    Update(app.disciplines, app.schedule, type);
                    break;
                case "group":
                    Update(app.groups, app.schedule, type);
                    break;
                case "teacher":
                    Update(app.teachers, app.schedule, type);
                    break;
                case "session":
                    UpdateSession(app.schedule, app.disciplines, app.groups, app.teachers);
                    break;
                default:
                    Console.WriteLine("Неизвестный элемент для редактирования.");
                    break;
            }
        }
        static void Update(Catalog catalog, Schedule schedule, string type)
        {
            if (catalog.IsEmpty)
            {
                Console.WriteLine("Редактировать нечего. Список пуст.");
                return;
            }
            for (int i = 0; i < catalog.Elements.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {catalog.Elements[i]}");
            }
            int idx = AppCommand.AddNumber("\nВыберите и напишите номер эл-та списка для редактирования: ", 1, catalog.Elements.Count);
            if (idx == -1) return;
            if (idx == -2)
            {
                Console.WriteLine("Некорректный ввод. Введите номер эл-та, который есть в списке");
                return;
            }
            idx--;
            string value = AppCommand.NotNull($"Введите новое значение({catalog.Name}): ");
            if (value == null) return;
            string old = catalog.Elements[idx];
            if (catalog.TryUpdate(value, idx))
            {
                schedule.ReplaceValue(old, value, type);
                Console.WriteLine("Успешное редактирование.");
            }
            else Console.WriteLine("Такой элемент уже есть в списке.");
        }
        static void UpdateSession(Schedule schedule, Catalog disciplinesCat, Catalog groupsCat, Catalog teachersCat)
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
            int idx = AppCommand.AddNumber("\nВыберите и напишите номер эл-та списка для редактирования: ", 1, schedule.Elements.Count);
            if (idx == -1) return;
            if (idx == -2)
            {
                Console.WriteLine("Некорректный ввод. Введите номер эл-та, который есть в списке");
                return;
            }
            idx--;
            string updateProp = AppCommand.NotNull("Введите тип данных для редактирования(discipline/group/teacher/pair/day/place): ");
            if (updateProp == null) return;
            string value = AppCommand.NotNull("Введите новое значение: ");
            if (value == null) return;
            int cause = schedule.TryUpdate(value, idx, updateProp, disciplinesCat, groupsCat, teachersCat);
            if (cause == 0) 
                Console.WriteLine("Успешное редактирование.");
            else if (cause == 1)
                Console.WriteLine("Не удалось отредактировать. У группы уже есть занятие в это время.");
            else if (cause == 2)
                Console.WriteLine("Не удалось отредактировать. Преподаватель проводит занятие в это время.");
            else if (cause == 3)
                Console.WriteLine("Не удалось отредактировать. Кабинет занят в это время.");
            else if (cause == 4)
                Console.WriteLine("В списке нет эл-та с таким номером.");
            else 
                Console.WriteLine("Не удалось отредактировать.");
        }
    }



    public class ViewCommand : ICommand
    {
        public string Name => "view";
        public string Description => "view \"тип элемента\" - просмотр;";
        public void Execute(string[] parts, LSApp app)
        {
            if (parts.Length < 2)
            {
                Console.WriteLine("Вы некорректно ввели тип элемента для просмотра.");
                return;
            }
            string type = parts[1];
            switch (type)
            {
                case "discipline":
                    View(app.disciplines);
                    break;
                case "group":
                    View(app.groups);
                    break;
                case "teacher":
                    View(app.teachers);
                    break;
                case "session":
                    if (app.schedule.IsEmpty) Console.WriteLine("Список пуст.");
                    else
                    {
                        Console.WriteLine($"Список занятий: ");
                        for (int i = 0; i < app.schedule.Elements.Count; i++)
                        {
                            Console.WriteLine($"{i + 1} - {app.schedule.Elements[i]}");
                        }
                    }
                    break;
                default:
                    Console.WriteLine("Неизвестный элемент для просмотра");
                    break;
            }
        }
        static void View(Catalog catalog)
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
    }



    public class ScheduleCommand : ICommand
    {
        public string Name => "schedule";
        public string Description => "schedule \"тип элемента\" \"группа/преподаватель\" - просмотр расписания у группы/преподавателя;";
        public void Execute(string[] parts, LSApp app)
        {
            if (parts.Length < 3)
            {
                Console.WriteLine("Вы некорректно ввели значение для просмотра");
                return;
            }
            string type = parts[1];
            string value = parts[2];
            int k = 0;
            if (app.schedule.IsEmpty)
            {
                Console.WriteLine("Учебных занятий нет");
                return;
            }
            switch (type)
            {
                case "group":
                    if (!app.groups.Elements.Contains(value))
                    {
                        Console.WriteLine("Такой учебной группы нет.");
                        return;
                    }
                    for (int i = 0; i < app.schedule.Elements.Count; i++)
                    {
                        if (app.schedule.Elements[i].Group == value)
                        {
                            Console.WriteLine(app.schedule.Elements[i]);
                            k++;
                        }
                    }
                    if (k == 0)
                    {
                        Console.WriteLine("У этой группы нет занятий.");
                        return;
                    }
                    break;
                case "teacher":
                    if (!app.teachers.Elements.Contains(value))
                    {
                        Console.WriteLine("Такого преподавателя нет.");
                        return;
                    }
                    for (int i = 0; i < app.schedule.Elements.Count; i++)
                    {
                        if (app.schedule.Elements[i].Teacher == value)
                        {
                            Console.WriteLine(app.schedule.Elements[i]);
                            k++;
                        }
                    }
                    if (k == 0)
                    {
                        Console.WriteLine("У этого преподавателя нет занятий.");
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Введите тип данных по которому отобразить расписание(группу или преподавателя)");
                    break;
            }
        }
    }



    public class SaveCommand : ICommand
    {
        public string Name => "save";
        public string Description => "save - сохранить расписание;";
        public void Execute(string[] parts, LSApp app)
        {
            string path = AppCommand.NotNull("Введите путь до директории для сохранения расписания:");
            if (path == null) return;
            if (!Path.Exists(path))
            {
                Console.WriteLine("Такой директории для сохранения нет");
                return;
            }
            if (app.fileAction.TrySave(path, app.schedule, app.teachers, app.groups, app.disciplines)) Console.WriteLine("Расписание сохранено.");
            else Console.WriteLine("Не удалось сохранить расписание.");
        }
    }



    public class LoadCommand : ICommand
    {
        public string Name => "load";
        public string Description => "load - загрузить расписание;";
        public void Execute(string[] parts, LSApp app)
        {
            string path = AppCommand.NotNull("Введите путь до директории с расписанием, чтобы его загрузить:");
            if (path == null) return;
            if (!Path.Exists(path))
            {
                Console.WriteLine("Такой директории для загрузки нет");
                return;
            }
            string pathSession = path + "\\session.txt";
            string pathTeacher = path + "\\teacher.txt";
            string pathDiscipline = path + "\\discipline.txt";
            string pathGroup = path + "\\group.txt";
            if (app.teachers.Elements.Count > 0 || app.disciplines.Elements.Count > 0 || app.groups.Elements.Count > 0 || app.schedule.Elements.Count > 0)
            {
                string answer = AppCommand.NotNull("Один или более списков не пустые, вы уверены, что хотите стереть их и загрузить новые? (Y/N)");
                if (!app.schedule.TryClearElements(answer, app.teachers, app.disciplines, app.groups)) return;
            }
            if (app.fileAction.TryLoad(path, app.schedule, app.teachers, app.groups, app.disciplines)) Console.WriteLine("Расписание успешно загружено.");
            else Console.WriteLine("Не удалось загрузить расписание.");
        }
    }
}