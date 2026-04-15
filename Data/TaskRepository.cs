using TaskManager.Interfaces;
using TaskManager.Models;

namespace TaskManager.Data
{
    public class TaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Learn ASP.NET MVC", Description = "Understand Models, Views, and Controllers.", IsCompleted = false, DueDate = DateTime.Now.AddDays(1) },
            new TaskItem { Id = 2, Title = "Build GitHub Project", Description = "Create a basic CRUD application.", IsCompleted = false, DueDate = DateTime.Now.AddDays(2) }
        };

        public IEnumerable<TaskItem> GetAll() => _tasks;

        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        public void Add(TaskItem task)
        {
            task.Id = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
            _tasks.Add(task);
        }

        public void Update(TaskItem task)
        {
            var index = _tasks.FindIndex(t => t.Id == task.Id);
            if (index != -1)
            {
                _tasks[index] = task;
            }
        }

        public void Delete(int id)
        {
            var task = GetById(id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }
    }
}
