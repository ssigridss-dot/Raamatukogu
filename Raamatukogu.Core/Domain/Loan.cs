namespace Raamatukogu.Core.Domain
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public Book Book { get; set; } = null!;
        public Reader Reader { get; set; } = null!;
    }
}