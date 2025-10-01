
namespace HexaLibrary_BE.DTOs
{
    public class ActiveUserDTO
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
    }
}