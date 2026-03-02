using System.Collections.Generic;

namespace CMS.Models
{
    public class Cinema
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string ContactDetails { get; set; }

        // Relationship: One Cinema has many Halls
        public virtual ICollection<Hall> Halls { get; set; } = new List<Hall>();
    }
}