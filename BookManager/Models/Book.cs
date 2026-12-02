using System.ComponentModel.DataAnnotations;

namespace BookManager.Models
{
    // Book entity of the Book Manager (SMT Lab 07 by Zoha Irfan).
    // One object of this class is one record of the dbo.books table.
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(60, ErrorMessage = "Title can be at most 60 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(60)]
        public string Author { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Publisher { get; set; }

        [StringLength(40)]
        public string? Category { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        [Range(1, 5000, ErrorMessage = "Enter the number of pages.")]
        public int Pages { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Available";
    }
}
