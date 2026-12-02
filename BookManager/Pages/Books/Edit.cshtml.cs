using BookManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace BookManager.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly string _connectionString;

        public EditModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        [BindProperty]
        public Book BookToEdit { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            string sql = @"SELECT Id, Title, Author, Publisher, Category, Description, Pages, Status
                           FROM dbo.books WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return NotFound();
            }

            BookToEdit = new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                Publisher = reader.IsDBNull(3) ? null : reader.GetString(3),
                Category = reader.IsDBNull(4) ? null : reader.GetString(4),
                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                Pages = reader.GetInt32(6),
                Status = reader.GetString(7)
            };
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string sql = @"UPDATE dbo.books
                           SET Title = @Title, Author = @Author, Publisher = @Publisher,
                               Category = @Category, Description = @Description,
                               Pages = @Pages, Status = @Status
                           WHERE Id = @Id";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Title", BookToEdit.Title);
            command.Parameters.AddWithValue("@Author", BookToEdit.Author);
            command.Parameters.AddWithValue("@Publisher", (object?)BookToEdit.Publisher ?? DBNull.Value);
            command.Parameters.AddWithValue("@Category", (object?)BookToEdit.Category ?? DBNull.Value);
            command.Parameters.AddWithValue("@Description", (object?)BookToEdit.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Pages", BookToEdit.Pages);
            command.Parameters.AddWithValue("@Status", BookToEdit.Status);
            command.Parameters.AddWithValue("@Id", BookToEdit.Id);

            connection.Open();
            command.ExecuteNonQuery();

            return RedirectToPage("Index");
        }
    }
}
