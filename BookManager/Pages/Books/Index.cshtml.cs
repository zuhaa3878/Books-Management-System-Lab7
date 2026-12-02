using BookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace BookManager.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly string _connectionString;

        public IndexModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        public List<Book> BookList { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public void OnGet()
        {
            string sql = @"SELECT Id, Title, Author, Publisher, Category, Description, Pages, Status
                           FROM dbo.books
                           WHERE (@Search IS NULL OR Title LIKE '%' + @Search + '%' OR Author LIKE '%' + @Search + '%')
                           ORDER BY Id DESC";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Search", (object?)SearchTerm ?? DBNull.Value);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                BookList.Add(new Book
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Author = reader.GetString(2),
                    Publisher = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Category = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Pages = reader.GetInt32(6),
                    Status = reader.GetString(7)
                });
            }
        }
    }
}
