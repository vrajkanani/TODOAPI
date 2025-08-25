using System.ComponentModel.DataAnnotations;

namespace TODOAPI.Models
{
    public class ToDoListModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public int Priority { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public bool IsCompleted { get; set; } = false;

        //public int? UserID { get; set; }
    }
}
