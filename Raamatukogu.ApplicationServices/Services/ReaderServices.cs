using Microsoft.EntityFrameworkCore;
using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Data;

namespace Raamatukogu.ApplicationServices.Services
{
    public class ReaderServices : IReaderServices
    {
        private readonly RaamatukoguContext _context;

        public ReaderServices
            (
                RaamatukoguContext context
            )
        {
            _context = context;
        }

        public async Task<Reader> Create(ReaderDto dto)
        {
            Reader reader = new();

            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            await _context.Readers.AddAsync(reader);
            await _context.SaveChangesAsync();

            return reader;
        }

        public async Task<List<Reader>> GetAll()
        {
            return await _context.Readers
                .ToListAsync();
        }
    }
}