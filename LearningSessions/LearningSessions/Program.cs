using LearningSessions;
using System;

namespace LearningSessions
{
    class Program
    {
        static LSApp app = new();

        static void Main()
        {
            Console.WriteLine("Работу выполнил Сипач Андрей, 2121.");

            while (true)
            {
                string inputLine = AppCommand.NotNull("\nВведите команду:");
                if (inputLine == null) return;
                string[] parts = inputLine.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                bool executeFlag = false;
                if (parts[0] == "exit") break;
                ICommand cmd = null;
                for (int i = 0; i < app.commands.Count; i++)
                {
                    if (parts[0] == app.commands[i].Name)
                    {
                        cmd = app.commands[i];
                        cmd.Execute(parts, app);
                        executeFlag = true;
                        break;
                    }
                }
                if(!executeFlag) Console.WriteLine("Неизвестная команда. Введите \"help\"");
            }
        }
    }
}