using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Domain.Entity;
using ToDoPersistence.Contexts;

namespace ToDoPersistence.Repositories
{
    internal class TaskRepository : ITaskRepositori
    {
        private readonly ApplicationDbContext _context;
        public TaskRepository(ApplicationDbContext context)
        { 
            _context = context;
        }
        public void Add(TaskEntity task)
        {
            _context.Add(task);
            _context.SaveChanges();
        }
    }
}
