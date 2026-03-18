using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TeamTaskManagementSystem.Database;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<DomainTask> GetAll()
        {
            return _context.Tasks.Include(t => t.AssignedTo).ToList();
        }

        public DomainTask GetById(int id)
        {
            return _context.Tasks.Include(t => t.AssignedTo).FirstOrDefault(t => t.Id == id);
        }

        public void Add(DomainTask task)
        {
            _context.Tasks.Add(task);
        }

        public void Update(DomainTask task)
        {
            _context.Tasks.Update(task);
        }

        public void Delete(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }
        }
    }
}