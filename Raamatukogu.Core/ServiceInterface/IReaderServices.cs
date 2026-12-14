using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;

namespace Raamatukogu.Core.ServiceInterface
{
    public interface IReaderServices
    {
        Task<Reader> Create(ReaderDto dto);
        Task<List<Reader>> GetAll();
    }
}