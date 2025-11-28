using Core.Interfaces;
using Core.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class TaskRepository:ITaskRepository
    {
        private readonly TaskItemDbContext _context;

        public TaskRepository(TaskItemDbContext context)
        {
            _context = context;
        }

        public void Create(TaskItem task)
        {
            _context.Tasks.Add(task);
        }

        public void Update(TaskItem task)
        {
            _context.Tasks.Update(task);
        }

        public void Delete(TaskItem task)
        {
            _context.Tasks.Remove(task);
        }

        public List<TaskItem> GetAll()
        {
            return _context.Tasks.ToList();
        }

        public TaskItem GetById(int id)
        {
            return _context.Tasks.FirstOrDefault(t => t.Id == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}

  
