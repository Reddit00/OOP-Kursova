using System.Collections.Generic;
using DomainTask = TeamTaskManagementSystem.Domain.Entities.Task;

namespace TeamTaskManagementSystem.Repositories
{
    public interface ITaskRepository
    {
        List<DomainTask> GetAll();
        DomainTask GetById(int id);
        void Add(DomainTask task);
        void Update(DomainTask task);
        void Delete(int id);
    }
}