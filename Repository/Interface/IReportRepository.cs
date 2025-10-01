using HexaLibrary_BE.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HexaLibrary_BE.Repository.Interfaces
{
    public interface IReportRepository
    {
        Task<IEnumerable<TopBorrowedBookDTO>> GetTopBorrowedBooksAsync(int topN);
        Task<IEnumerable<BooksPerCategoryDTO>> GetBooksPerCategoryAsync();
        Task<IEnumerable<ActiveUserDTO>> GetActiveUsersAsync(int topN);
    }
}
