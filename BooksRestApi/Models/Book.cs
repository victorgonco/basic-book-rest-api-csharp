namespace BooksRestApi.Models
{
    public class Book
    {
        public int Id { get; set; }
        
        //Strings C# iniciam-se nulas, mas ficam com warning o '=null!' é para contornar os warnings.
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int YearPublished { get; set; }

    }
}
