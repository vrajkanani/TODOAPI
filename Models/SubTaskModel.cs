using System.ComponentModel.DataAnnotations;

namespace TODOAPI.Models
{
    public class SubTaskModel
    {
        public int SubTaskId { get; set; }

        [Required(ErrorMessage = "Main Task ID is required.")]
        public int MainTaskId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(700, ErrorMessage = "Description cannot exceed 700 characters.")]
        public string Description { get; set; }

        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime? DueDate { get; set; }

        [Range(0, 4, ErrorMessage = "Priority must be between 0 and 5.")]
        public int Priority { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsCompleted { get; set; }

		//public int? UserID { get; set; }
	}
}
