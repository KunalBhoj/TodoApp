using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class Todo
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        [Required(ErrorMessage ="Please Enter the Title.")]
        public string? Title { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Please Enter the Description.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please Select the Priority.")]
        public string? Priority { get; set; } = "-- Select Priority --";

        [Required(ErrorMessage = "Please Select the Category.")]
        public string? Category { get; set; } = "-- Select Category --";
    }
}
