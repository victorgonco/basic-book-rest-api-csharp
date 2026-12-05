using FirstAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book> {
            new Book {
                Id = 1,
                Title = "Livro 1",
                Author = "Autor do livro 1",
                YearPublished = 1925
            },
            new Book {
                Id = 2,
                Title = "Livro 2",
                Author = "Autor do livro 2",
                YearPublished = 1925
            },
            new Book {
                Id = 3,
                Title = "Livro 3",
                Author = "Autor do livro 3",
                YearPublished = 1920
            },
            new Book {
                Id = 4,
                Title = "Livro 4",
                Author = "Autor do livro 4",
                YearPublished = 1950
            },
            new Book {
                Id = 5,
                Title = "Moby Dick",
                Author = "Herman Melville",
                YearPublished = 1851
            }
        };

        //Dotnet ActionResult == ResultEntity Spring
        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = books.FirstOrDefault(book => book.Id == id);

            if (book == null)
                return NotFound($"Book id {id} not found");

            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> CreatABook(Book newBook)
        {
            if (newBook == null)
                return BadRequest();

            books.Add(newBook);

            return CreatedAtAction(
                nameof(GetBookById), // <---- Método para recuperar posteriormente o recurso criado, retorna como location no http response
                new { Id = newBook.Id }, // <-- ID do recurso criado que também retornará
                newBook // <--- O proprio recurso
                );
        }

        [HttpPut("{id}")]
        public IActionResult UpdateABook(int id, Book bookUpdateRequest)
        {
            var book = books.FirstOrDefault(book => book.Id == id);

            if (book == null)
                return NotFound();

            book.Author = bookUpdateRequest.Author;
            book.Title = bookUpdateRequest.Title;
            book.YearPublished = bookUpdateRequest.YearPublished;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteABook(int id)
        {
            var book = books.FirstOrDefault(book => book.Id == id);

            if (book == null)
                return NotFound();

            books.Remove(book);

            return NoContent();
        }
    }
}
