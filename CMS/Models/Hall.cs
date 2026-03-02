namespace CMS.Models
{
    public class Hall
    {
        public int Id { get; set; }
        public int CinemaId { get; set; }
        public string Name { get; set; }
        public string HallType { get; set; } = "Standard";
        public int TotalRows { get; set; } = 5;
        public int SeatsPerRow { get; set; } = 10;
        public bool IsMaintenance { get; set; } = false;

        public virtual Cinema? Cinema { get; set; }
    }
}