using System.ComponentModel.DataAnnotations;

namespace TitanHelp.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        [StringLength(1000)]
        [Display(Name = "Problem Description")]
        public string ProblemDescription { get; set; }

        public string Status { get; set; } = "Open";

        public string Priority { get; set; }
    }
}