using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TaskForge.Domain.Enums;

namespace TaskForge.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public TaskItemStatus Status { get; private set; }

        public Guid CreatedByUserId { get; private set; }
        public Guid? AssigneeUserId { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? UpdatedAtUtc { get; private set; }
        public DateTime? CompletedAtUtc { get; private set; }

        private TaskItem() { } // EF

        public TaskItem(string title, string? description, Guid createdByUserId)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            CreatedByUserId = createdByUserId;

            Status = TaskItemStatus.Open;
            CreatedAtUtc = DateTime.UtcNow;
        }
        public void UpdateDetails(string title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            Title = title;
            Description = description;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void Assign(Guid assigneeUserId)
        {
            AssigneeUserId = assigneeUserId;
            UpdatedAtUtc = DateTime.UtcNow;
        }
        public void Start()
        {
            if (Status != TaskItemStatus.Open)
                throw new InvalidOperationException("Only open tasks can be started.");

            Status = TaskItemStatus.InProgress;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void Complete()
        {
            if (Status != TaskItemStatus.InProgress)
                throw new InvalidOperationException("Only in-progress tasks can be completed.");

            Status = TaskItemStatus.Done;
            CompletedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
