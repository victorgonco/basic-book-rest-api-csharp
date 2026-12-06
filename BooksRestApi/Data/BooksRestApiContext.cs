
using BooksRestApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksRestApi.Data
{
    public class BooksRestApiContext : DbContext
    {
        public BooksRestApiContext(DbContextOptions<BooksRestApiContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                    new Book
                    {
                        Id = 1,
                        Title = "Livro 1",
                        Author = "Autor do livro 1",
                        YearPublished = 1925
                    },
                    new Book
                    {
                        Id = 2,
                        Title = "Livro 2",
                        Author = "Autor do livro 2",
                        YearPublished = 1925
                    },
                    new Book
                    {
                        Id = 3,
                        Title = "Livro 3",
                        Author = "Autor do livro 3",
                        YearPublished = 1920
                    },
                    new Book
                    {
                        Id = 4,
                        Title = "Livro 4",
                        Author = "Autor do livro 4",
                        YearPublished = 1950
                    },
                    new Book
                    {
                        Id = 5,
                        Title = "Moby Dick",
                        Author = "Herman Melville",
                        YearPublished = 1851
                    }
            );
        }

        public DbSet<Book> Books { get; set; }
    }
}

