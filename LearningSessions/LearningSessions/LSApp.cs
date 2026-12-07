using System;

namespace LearningSessions
{
    public class LSApp
    {
        public Catalog disciplines { get; } = new() { Name = "Дисциплина" };
        public Catalog groups { get; } = new() { Name = "Группа" };
        public Catalog teachers { get; } = new() { Name = "Преподаватель" };
        public Schedule schedule { get; } = new();
        public IStorage fileAction { get; } = new FileStorage();
        public List<ICommand> commands = new()
            {
                new AddCommand(),
                new DeleteCommand(),
                new UpdateCommand(),
                new ViewCommand(),
                new ScheduleCommand(),
                new HelpCommand(),
                new LoadCommand(),
                new SaveCommand()
            };
    }

    public class AppCommand
    {
        public static int AddNumber(string question, int min, int max)
        {
            string inputLine = NotNull(question);
            if (inputLine == null) return -1;
            if (!int.TryParse(inputLine, out int inputIndex)) return -2;
            if (inputIndex < min || inputIndex > max) return -2;
            return inputIndex;
        }

        public static string NotNull(string question)
        {
            while (true)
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
