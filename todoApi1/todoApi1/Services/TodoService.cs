using System.Xml.Linq;
using todoApi1.Models;

namespace todoApi1.Services
{
    public class TodoService
    {
        private readonly List<TodoItem> _todos = new();
        private int _nextId = 1;

        public TodoService()
        {
            // Add some sample data
            _todos.Add(new TodoItem
            {
                Id = _nextId++,
                Title = "Learn ASP.NET",
                Description = "Build a to-do list API",
                IsCompleted = false
            });
        }

        public List<TodoItem> GetAll()
        {
            return _todos;
        }

        public TodoItem? GetById(int id)
        {
            return _todos.FirstOrDefault(t => t.Id == id);
        }

        public TodoItem Create(TodoItem item)
        {
            item.Id = _nextId++;
            item.CreatedAt = DateTime.UtcNow;
            _todos.Add(item);
            return item;
        }

        public bool Update(int id, TodoItem updatedItem)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Title = updatedItem.Title;
            existing.Description = updatedItem.Description;
            existing.IsCompleted = updatedItem.IsCompleted;

            if (updatedItem.IsCompleted && existing.CompletedAt == null)
            {
                existing.CompletedAt = DateTime.UtcNow;
            }
            else if (!updatedItem.IsCompleted)
            {
                existing.CompletedAt = null;
            }

            return true;
        }

        public bool Delete(int id)
        {
            var item = GetById(id);
            if (item == null) return false;

            _todos.Remove(item);
            return true;
        }
    }
}