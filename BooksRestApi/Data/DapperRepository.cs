using Dapper;
using BooksRestApi.Models;
using Npgsql;

namespace BooksRestApi.Data
{
    public class DapperRepository
    {
        private string _connectionString;

        public DapperRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnectionDapper");
        }

        public async Task<IEnumerable<Book>> GetBooks()
        {
            var queryCommand = @"
                   SELECT 
                    ""Id"", 
                    ""Title"", 
                    ""Author"", 
                    ""YearPublished""
                   FROM public.""Books""
                ";

            using var connection = new NpgsqlConnection(_connectionString);

            //connection.Open();
            // SqlDataReader reader = command.ExecuteReader();

            var result = connection.QueryAsync<Book>(queryCommand).Result;
            //reader.Close();

            connection.Close();

            return result;
        }

        public async Task<Book?> GetBookById(int id)
        {
            var queryCommand = @"
                   SELECT 
                    ""Id"", 
                    ""Title"", 
                    ""Author"", 
                    ""YearPublished""
                   FROM public.""Books""
                   WHERE ""Id"" = @Id
                ";

            using var connection = new NpgsqlConnection(_connectionString);

            //connection.Open();
            // SqlDataReader reader = command.ExecuteReader();

            var result = connection.QueryFirstOrDefaultAsync<Book>(queryCommand, new { Id = id }).Result;

            connection.Close();

            return result;
        }

        public async Task InsertABook(Book newBook)
        {
            var queryCommand = @"
                  INSERT INTO public.""Books""
                    (""Id"", ""Title"", ""Author"", ""YearPublished"")
                  VALUES(@Id, @Title, @Author, @YearPublished); 
                ";

            using var connection = new NpgsqlConnection(_connectionString);

            //connection.Open();
            // SqlDataReader reader = command.ExecuteReader();

            await connection.QueryAsync<Book>(queryCommand, newBook);

            connection.Close();

        }

        public async Task UpdateABook(Book updateBookRequest)
        {

            var queryCommand = @"
                UPDATE public.""Books""
                SET ""Title""=@Title, ""Author""=@Author, ""YearPublished""=@YearPublished
                WHERE ""Id""=@Id; 
            ";

            using var connection = new NpgsqlConnection(_connectionString);

            await connection.QueryAsync<Book>(queryCommand, updateBookRequest);

            connection.Close();

        }

        public async Task DeleteABook(int id)
        {
            var queryCommand = @"
                DELETE from public.""Books""
                WHERE ""Id""=@Id
            ";

            using var connection = new NpgsqlConnection(_connectionString);

            await connection.QueryAsync(queryCommand, new { Id = id });

            connection.Close();

        }
    }
}
