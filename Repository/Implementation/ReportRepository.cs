using HexaLibrary_BE.Authentication;
using HexaLibrary_BE.DTOs;
using HexaLibrary_BE.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HexaLibrary_BE.Repository.Implementations
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TopBorrowedBookDTO>> GetTopBorrowedBooksAsync(int topN)
        {
            try
            {
                return await _context.BorrowedBooks
                    .Include(b => b.Book) // ✅ ensure Book is included
                    .GroupBy(b => b.Book.Title)
                    .Select(g => new TopBorrowedBookDTO
                    {
                        BookTitle = g.Key,
                        BorrowCount = g.Count()
                    })
                    .OrderByDescending(x => x.BorrowCount)
                    .Take(topN)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching top borrowed books", ex);
            }
        }

        public async Task<IEnumerable<BooksPerCategoryDTO>> GetBooksPerCategoryAsync()
        {
            try
            {
                return await _context.Categories
                    .Include(c => c.Books) // ✅ ensure Books are included
                    .Select(c => new BooksPerCategoryDTO
                    {
                        CategoryName = c.Name,
                        BookCount = c.Books.Count
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching books per category", ex);
            }
        }

        public async Task<IEnumerable<ActiveUserDTO>> GetActiveUsersAsync(int topN)
        {
            try
            {
                return await _context.BorrowedBooks
                    .Include(b => b.User) // ✅ ensure User is included
                    .GroupBy(b => b.UserId)
                    .Select(g => new ActiveUserDTO
                    {
                        UserId = g.Key,
                        UserName = g.First().User.UserName ?? string.Empty,
                        BorrowCount = g.Count()
                    })
                    .OrderByDescending(x => x.BorrowCount)
                    .Take(topN)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching active users", ex);
            }
        }
    }
}
