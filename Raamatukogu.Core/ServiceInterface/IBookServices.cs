using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;

namespace Raamatukogu.Core.ServiceInterface
{
    public interface IBookServices
    {
        Task<Book> Create(BookDto dto);
    }
}