using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TaskManagerApp
{
    public class TaskManager
    {
        public List<Task> Tasks { get; private set; }

        public TaskManager()
        {
            Tasks = new List<Task>();
            LoadTasks();
        }

        public void AddTask(string description)
        {
            if (string.IsNullOrEmpty(description))
                throw new ArgumentException("Описание задачи не может быть пустым.");

            Tasks.Add(new Task(description));
            SaveTasks();
        }

        public void RemoveTask(int index)
        {
            if (index < 0 || index >= Tasks.Count)
                throw new IndexOutOfRangeException("Некорректный индекс задачи.");

            Tasks.RemoveAt(index);
            SaveTasks();
        }

        public void ToggleTaskCompletion(int index)
        {
            if (index < 0 || index >= Tasks.Count)
                throw new IndexOutOfRangeException("Некорректный индекс задачи.");

            Tasks[index].IsCompleted = !Tasks[index].IsCompleted;
            SaveTasks();
        }

        private void SaveTasks()
        {
            var lines = Tasks.Select(t => $"{t.Description}|{t.IsCompleted}");
            File.WriteAllLines("tasks.txt", lines);
        }

        private void LoadTasks()
        {
            if (!File.Exists("tasks.txt")) return;

            var lines = File.ReadAllLines("tasks.txt");
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 2)
                {
                    var task = new Task(parts[0]);
                    task.IsCompleted = bool.Parse(parts[1]);
                    Tasks.Add(task);
                }
            }
        }
    }
}