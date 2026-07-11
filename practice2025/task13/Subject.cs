using System.ComponentModel.DataAnnotations;

namespace task13
{
    public class Subject
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; }

        [Range(1, 5)]
        public int Grade { get; set; }
    }
}