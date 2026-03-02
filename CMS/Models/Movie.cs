using System.Collections.Generic;

namespace CMS.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Synopsis { get; set; }
        public string Genre { get; set; }
        public int Runtime { get; set; }
        public string Language { get; set; }
        public string AgeRating { get; set; }
        public string ReleaseStatus { get; set; }
        public string PosterUrl { get; set; }
        public string BannerUrl { get; set; }  // New: For the homepage slider
        public string TrailerUrl { get; set; } // New: For the YouTube video
        public string Director { get; set; }
        public string LeadCast { get; set; }
        public double Rating { get; set; }

        // This links to your actual Review.cs file automatically!
        public List<Review> Reviews { get; set; } = new List<Review>();
    
    }


    // THE EXTRA "PUBLIC CLASS REVIEW" WAS DELETED FROM HERE
}