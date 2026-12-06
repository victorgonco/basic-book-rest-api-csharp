using BooksRestApi.Data;
using BooksRestApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private BooksRestApiContext _context;

        public BooksController(BooksRestApiContext context)
        {
            _context = context;
        }

        //Dotnet ActionResult == ResultEntity Spring
        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound($"Book id {id} not found");

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> CreatABook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetBookById), // <---- Método para recuperar posteriormente o recurso criado, retorna como location no http response
                new { Id = newBook.Id }, // <-- ID do recurso criado que também retornará
                newBook // <--- O proprio recurso
                );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateABook(int id, Book bookUpdateRequest)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            book.Author = bookUpdateRequest.Author;
            book.Title = bookUpdateRequest.Title;
            book.YearPublished = bookUpdateRequest.YearPublished;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteABook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            await _context.Books.Where(book => book.Id == id).ExecuteDeleteAsync();

            return NoContent();
        }
    }
}
