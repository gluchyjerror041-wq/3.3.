using System;
using System.Collections.Generic;

delegate void TaskDelegate(string task);

class TaskManager
{
    private List<(string, TaskDelegate)> tasks = new List<(string, TaskDelegate)>();

    public void AddTask(string task, TaskDelegate action)
    {
        tasks.Add((task, action));
    }

    public void ExecuteTasks()
    {
        foreach (var (task, action) in tasks)
        {
            action(task);
        }
    }
}

class Program3
{
    static void Main()
    {
        TaskManager manager = new TaskManager();

        TaskDelegate notify = task => Console.WriteLine($"[Уведомление] Выполнить задачу: {task}");
        TaskDelegate log = task => Console.WriteLine($"[Лог] Задача добавлена: {task}");

        Console.WriteLine("Сколько задач вы хотите добавить?");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.Write("Введите задачу: ");
            string task = Console.ReadLine();

            Console.Write("Выберите обработчик (1 - Уведомление, 2 - Лог): ");
            string choice = Console.ReadLine();

            TaskDelegate del = choice == "1" ? notify : log;
            manager.AddTask(task, del);
        }

        Console.WriteLine("\nВыполнение задач:");
        manager.ExecuteTasks();
    }
}
