using BooksRestApi.Data;
using BooksRestApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BooksRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private DapperRepository _dapperRepository;

        public BooksController(DapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository;
        }

        //Dotnet ActionResult == ResultEntity Spring
        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            return Ok(await _dapperRepository.GetBooks());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _dapperRepository.GetBookById(id);

            if (book == null)
                return NotFound($"Book id {id} not found");

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> CreatABook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            await _dapperRepository.InsertABook(newBook);

            return CreatedAtAction(
                nameof(GetBookById), // <---- Método para recuperar posteriormente o recurso criado, retorna como location no http response
                new { Id = newBook.Id }, // <-- ID do recurso criado que também retornará
                newBook // <--- O proprio recurso
                );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateABook(int id, Book bookUpdateRequest)
        {
            var book = await _dapperRepository.GetBookById(id);

            if (book == null)
                return NotFound();
            book.Id = id;
            book.Author = bookUpdateRequest.Author;
            book.Title = bookUpdateRequest.Title;
            book.YearPublished = bookUpdateRequest.YearPublished;

            await _dapperRepository.UpdateABook(book);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteABook(int id)
        {
            var book = await _dapperRepository.GetBookById(id); ;

            if (book == null)
                return NotFound();

            await _dapperRepository.DeleteABook(id);

            return NoContent();
        }
    }
}
