using Microsoft.AspNetCore.Mvc.Rendering;

namespace Raamatukogu.Models.Loan
{
    public class LoanCreateViewModel
    {
        public int BookId { get; set; }
        public int ReaderId { get; set; }

        public List<SelectListItem> Books { get; set; } = new();
        public List<SelectListItem> Readers { get; set; } = new();
    }
}