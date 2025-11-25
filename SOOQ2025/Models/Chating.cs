namespace SOOQ2025.Models
{
    public class Chating
    {
        public int Id { get; set; }
        public string? Message { get; set; }
        public string? MessageType { get; set; }
        public string? Sender { get; set; }
        public string? Receiver { get; set; }
        public DateTime? SendDate { get; set; }
        public int? MessageState { get; set; }
    }
}
