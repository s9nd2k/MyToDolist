using DDD.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Domain.Exeption;

namespace ToDo.Domain.Entity
{
    public class TaskEntity
    {
        public TaskEntity(Guid id, string title, string description, long createdAt, long? deadLine)
        {
            Id = id;
            Title = title;
            Description = description;
            CreatedAt = createdAt;
            DeadLine = deadLine;
        }
        public static TaskEntity Create(string title, string description, long createdAt, long? deadLine)
        {
            Guid id = Guid.NewGuid();

            return new TaskEntity(id, title, description, createdAt, deadLine);
        }
        public Guid Id { get;private set; }
        public string Title { get;private set; }
        public string Description { get;private set; }
        public long CreatedAt { get;private set; }

        public long? DeadLine {  get;private set; }

        public void ChangeTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) {
                throw new EmptyDomainExeption("The title can`t be null or empty.");
            }
            Title = title;
        }
        public void ChangeDescription(string description) {
            if (string.IsNullOrEmpty(description))
            {
                throw new EmptyDomainExeption("The description can`t be null or empty.");
            }
            Description = description;
        }
        public void ChangeDeadLine(long deatline) {
            DeadLine = deatline;
        }
    }
}
