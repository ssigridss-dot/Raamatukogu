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
    }
}