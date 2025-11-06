using System.ComponentModel.DataAnnotations;

namespace To_Do_List.Models
{
    public class ToDoList
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } 
        public DateTime DeadLine { get; set; }
    }
}
