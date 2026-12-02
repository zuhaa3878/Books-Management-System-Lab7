using BookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace BookManager.Pages.Books
{
    public class DeleteModel : PageModel
    {
        private readonly string _connectionString;

        public DeleteModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        [BindProperty]
        public Book BookToDelete { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            string sql = "SELECT Id, Title, Author, Category, Pages, Status FROM dbo.books WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return NotFound();
            }

            BookToDelete = new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                Category = reader.IsDBNull(3) ? null : reader.GetString(3),
                Pages = reader.GetInt32(4),
                Status = reader.GetString(5)
            };
            return Page();
        }

        public IActionResult OnPost()
        {
            string sql = "DELETE FROM dbo.books WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", BookToDelete.Id);

            connection.Open();
            command.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
