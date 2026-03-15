using FirstAPI.Data;
using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "First book",
                Author = "First author",
                YearPublished = 2018
            },
            new Book
            {
                Id = 2,
                Title = "Second book",
                Author = "First author",
                YearPublished = 2020
            },
            new Book
            {
                Id = 3,
                Title = "Third book",
                Author = "Second author",
                YearPublished = 2011
            },
        };
        private readonly BookStoreDBContext _context;
        public BooksController(BookStoreDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {

            return Ok(await _context.Books.ToListAsync());
        }
        [HttpGet("{Id}")]
        public async Task<ActionResult<Book>> GetBookById(int Id)
        {
            Book? searchBook = await _context.Books.FindAsync(Id);
            if(searchBook == null)
            {
                return NotFound();
            }
            return Ok(searchBook);
        }
        [HttpPost]
        public async Task<ActionResult<Book>> AddBook(Book book)
        {
            if(book == null)
            {
                return BadRequest();
            }
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new {Id = book.Id}, book);
        }
        [HttpPut("{Id}")]
        public async Task<IActionResult> UpdateBook(int Id, Book book)
        {
            Book? searchBook = await _context.Books.FindAsync(Id);
            if (searchBook == null)
            {
                return NotFound();
            }
            searchBook.Title = book.Title;
            searchBook.Author = book.Author;
            searchBook.YearPublished = book.YearPublished;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteBook(int Id)
        {
            Book? searchBook = await _context.Books.FindAsync(Id);
            if (searchBook == null)
            {
                return NotFound();
            }
            _context.Books.Remove(searchBook);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
