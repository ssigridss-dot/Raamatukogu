using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;

namespace Raamatukogu.Core.ServiceInterface
{
    public interface IBookServices
    {
        Task<Book> Create(BookDto dto);
        Task<List<Book>> GetAll();
        Task<List<Book>> GetByPublishedYear(int year);
        Task<Book?> GetByTitle(string title);
        Task<List<Book>> GetBorrowedBooks();
        Task<Book?> DetailAsync(int id);
        Task<Book?> Update(BookDto dto);
        Task<Book?> Delete(int id);
    }
}