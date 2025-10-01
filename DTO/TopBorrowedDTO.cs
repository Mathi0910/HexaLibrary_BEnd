namespace HexaLibrary_BE.DTOs
{
    public class TopBorrowedBookDTO
    {
        public string BookTitle { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
    }
}
