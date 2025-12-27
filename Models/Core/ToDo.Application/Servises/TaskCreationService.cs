using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Provides;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstachens.Services;
using ToDo.Domain.Entity;

namespace ToDo.Application.Servises
{
    public class TaskCreationService : ITaskCreationService
    {
        private readonly ITimeProvider _timeProvider;
        private readonly ITaskRepositori _taskRepositori;
        public TaskCreationService(ITimeProvider timeprovider,ITaskRepositori taskRepositori) 
        {
            _timeProvider = timeprovider;
            _taskRepositori = taskRepositori;
        }
        public void Create(string title, string description, long? deadline)
        {
            long CreatedAt = _timeProvider.NowUnx();
            TaskEntity newTask = TaskEntity.Create(title, description, CreatedAt, deadline);

            _taskRepositori.Add(newTask);
        }
    }
}
