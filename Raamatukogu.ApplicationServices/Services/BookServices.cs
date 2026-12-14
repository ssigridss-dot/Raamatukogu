using Microsoft.EntityFrameworkCore;
using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Data;

namespace Raamatukogu.ApplicationServices.Services
{
    public class BookServices : IBookServices
    {
        private readonly RaamatukoguContext _context;

        public BookServices
            (
                RaamatukoguContext context
            )
        {
            _context = context;
        }

        public async Task<Book> Create(BookDto dto)
        {
            Book book = new();

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = true;

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<List<Book>> GetAll()
        {
            return await _context.Books
                .ToListAsync();
        }

        public async Task<List<Book>> GetByPublishedYear(int year)
        {
            return await _context.Books
                .Where(x => x.PublishedYear == year)
                .ToListAsync();
        }

        public async Task<Book?> GetByTitle(string title)
        {
            return await _context.Books
                .FirstOrDefaultAsync(x => x.Title == title);
        }

        public async Task<List<Book>> GetBorrowedBooks()
        {
            return await _context.Books
                .Where(x => x.IsAvailable == false)
                .ToListAsync();
        }

        public async Task<Book?> DetailAsync(int id)
        {
            return await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Book?> Update(BookDto dto)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (book == null || string.IsNullOrWhiteSpace(dto.Title))
            {
                return null;
            }

            book.Title = dto.Title.Trim();

            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> Delete(int id)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            if (book == null)
            {
                return null;
            }

            // Enne kustutamist kontrollitakse, kas raamat on hetkel välja laenutatud.
            // Välja laenutatud raamatut ei kustutata.
            var hasLoans = await _context.Loans
                .AnyAsync(x => x.BookId == id && x.ReturnDate == null);

            if (hasLoans)
            {
                return null;
            }

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return book;
        }
    }
}