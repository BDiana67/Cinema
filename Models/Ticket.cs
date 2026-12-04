namespace Cinema.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int Row { get; set; }
        public int Seat { get; set; }
        public string CustomerName { get; set; }
        public string PurchaseTime { get; set; }
    }
}