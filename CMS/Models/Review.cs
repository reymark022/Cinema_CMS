using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        // We changed these to match exactly what your Errors are asking for:
        public string? UserName { get; set; } // Capital 'N'
        public string? Comment { get; set; }
        public int StarRating { get; set; }   // Use 'StarRating' instead of 'Rating'
        public DateTime DatePosted { get; set; } = DateTime.Now; // Add this back

        public int MovieId { get; set; }
    }
}