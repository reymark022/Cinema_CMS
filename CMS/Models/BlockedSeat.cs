namespace CMS.Models
{
    public class BlockedSeat
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        public string RowName { get; set; }
        public int SeatNumber { get; set; }
        public string Reason { get; set; }
    }
}