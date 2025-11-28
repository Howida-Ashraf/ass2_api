using Core.Models;

namespace Core.Interfaces
{
    public interface ITaskRepository
    {
        void Create(TaskItem task);
        void Update(TaskItem task);
        void Delete(TaskItem task);
        void Save();
        List<TaskItem> GetAll();
        TaskItem GetById(int id);
    }
}
