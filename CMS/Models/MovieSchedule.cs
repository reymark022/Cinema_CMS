using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models
{
    public class MovieSchedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MovieId { get; set; }

        [Required]
        public int HallId { get; set; }

        [Required]
        [Display(Name = "Show Time")]
        public DateTime ShowTime { get; set; }

        [Required]
        [Display(Name = "Ticket Price")]
        public decimal TicketPrice { get; set; } // Standardized name

        public virtual Movie? Movie { get; set; }
        public virtual Hall? Hall { get; set; }
    }
}