namespace Library_Management_System.Models.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string ISBN { get; set; } = null!;
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public bool IsActive { get; set; } = true;
        public string? CoverImage { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}
