using Raamatukogu.Core.Domain;
using Raamatukogu.Core.Dto;

namespace Raamatukogu.Core.ServiceInterface
{
    public interface ILoanServices
    {
        Task<Loan?> Create(LoanDto dto);
        Task<List<Loan>> GetAll();
        Task<List<Loan>> GetByReaderId(int readerId);
        Task<Loan?> ReturnBook(int id);
    }
}