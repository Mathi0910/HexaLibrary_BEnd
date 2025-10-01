namespace HexaLibrary_BE.DTOs
{
    public class OverdueNotificationDTO
    {
        public string UserId { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int DaysLate { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}