namespace HexaLibrary_BE.DTOs
{
    public class FineDTO
    {
        public string UserId { get; set; } = string.Empty;
        public decimal FineAmount { get; set; }
        public int DaysLate { get; set; }
        public List<string> OverdueBooks { get; set; } = new();
    }
}
