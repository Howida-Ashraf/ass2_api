using Core.Interfaces;
using Core.Models;

namespace Service.Implementation
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public List<TaskItem> GetAllTasks()
        {
            return _repository.GetAll();
        }

        public TaskItem GetTaskById(int id)
        {
            return _repository.GetById(id);
        }

        public void AddTask(TaskItem task)
        {
            _repository.Create(task);
            _repository.Save();
        }

        public void UpdateTask(TaskItem task)
        {
            _repository.Update(task);
            _repository.Save();
        }

        public void DeleteTask(int id)
        {
            var task = _repository.GetById(id);
            if (task != null)
            {
                _repository.Delete(task);
                _repository.Save();
            }
        }
    }
}

