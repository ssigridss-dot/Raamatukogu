using Microsoft.EntityFrameworkCore;
using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Data;

namespace Raamatukogu.ApplicationServices.Services
{
    public class LoanServices : ILoanServices
    {
        private readonly RaamatukoguContext _context;

        public LoanServices
            (
                RaamatukoguContext context
            )
        {
            _context = context;
        }

        public async Task<Loan?> Create(LoanDto dto)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == dto.BookId);

            if (book == null || !book.IsAvailable)
            {
                return null;
            }

            var reader = await _context.Readers
                .FirstOrDefaultAsync(x => x.Id == dto.ReaderId);

            if (reader == null)
            {
                return null;
            }

            Loan loan = new();

            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = DateTime.Now;
            loan.ReturnDate = null;

            book.IsAvailable = false;

            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<List<Loan>> GetAll()
        {
            return await _context.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .ToListAsync();
        }

        public async Task<List<Loan>> GetByReaderId(int readerId)
        {
            return await _context.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .Where(x => x.ReaderId == readerId)
                .ToListAsync();
        }

        public async Task<Loan?> ReturnBook(int id)
        {
            var loan = await _context.Loans
                .Include(x => x.Book)
                .FirstOrDefaultAsync(x => x.Id == id && x.ReturnDate == null);

            if (loan == null)
            {
                return null;
            }

            loan.ReturnDate = DateTime.Now;
            loan.Book.IsAvailable = true;

            await _context.SaveChangesAsync();

            return loan;
        }
    }
}