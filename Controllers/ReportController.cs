using HexaLibrary_BE.DTOs;
using HexaLibrary_BE.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HexaLibrary_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Librarian")] // reports only for staff
    public class ReportController : ControllerBase
    {
        private readonly IReportRepository _reportRepo;

        public ReportController(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        // GET /reports/top-borrowed-books
        [HttpGet("top-borrowed-books")]
        public async Task<ActionResult<IEnumerable<TopBorrowedBookDTO>>> GetTopBorrowedBooks([FromQuery] int topN = 5)
        {
            try
            {
                var result = await _reportRepo.GetTopBorrowedBooksAsync(topN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching top borrowed books: {ex.Message}");
            }
        }

        // GET /reports/books-per-category
        [HttpGet("books-per-category")]
        public async Task<ActionResult<IEnumerable<BooksPerCategoryDTO>>> GetBooksPerCategory()
        {
            try
            {
                var result = await _reportRepo.GetBooksPerCategoryAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching books per category: {ex.Message}");
            }
        }

        // GET /reports/active-users
        [HttpGet("active-users")]
        public async Task<ActionResult<IEnumerable<ActiveUserDTO>>> GetActiveUsers([FromQuery] int topN = 5)
        {
            try
            {
                var result = await _reportRepo.GetActiveUsersAsync(topN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching active users: {ex.Message}");
            }
        }
    }
}
