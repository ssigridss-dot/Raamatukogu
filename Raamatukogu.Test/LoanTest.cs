using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Xunit;

namespace Raamatukogu.Test
{
    public class LoanTest : TestBase
    {
        [Fact]
        public async Task Should_ReturnBook_WhenReturnsResult()
        {
            //arrange
            int id = 1;

            //act
            var result = await Svc<ILoanServices>().ReturnBook(id);
            var book = await Svc<IBookServices>().DetailAsync(2);

            //assert
            Assert.NotNull(result);
            Assert.NotNull(result.ReturnDate);
            Assert.NotNull(book);
            Assert.True(book.IsAvailable);
        }

        [Fact]
        public async Task Should_GetLoansByReaderId_WhenReturnsEqual()
        {
            //arrange
            ReaderDto readerDto = new()
            {
                FullName = "Mari Mets",
                Email = "mari.mets@example.test"
            };

            var reader = await Svc<IReaderServices>()
                .Create(readerDto);

            LoanDto firstLoan = new()
            {
                BookId = 1,
                ReaderId = 1
            };

            LoanDto secondLoan = new()
            {
                BookId = 3,
                ReaderId = reader.Id
            };

            var loan = await Svc<ILoanServices>()
                .Create(firstLoan);

            Assert.NotNull(loan);

            await Svc<ILoanServices>().ReturnBook(loan.Id);
            await Svc<ILoanServices>().Create(secondLoan);

            //act
            var result = await Svc<ILoanServices>()
                .GetByReaderId(1);

            //assert
            Assert.Equal(2, result.Count);
            Assert.All(result, x => Assert.Equal(1, x.ReaderId));
            Assert.Contains(result, x => x.ReturnDate == null);
            Assert.Contains(result, x => x.ReturnDate != null);
            Assert.DoesNotContain(result, x => x.ReaderId == reader.Id);
        }

        [Fact]
        public async Task Should_GetLoanRelations_WhenReturnsEqual()
        {
            //arrange
            int bookId = 2;
            int readerId = 1;

            //act
            var result = await Svc<ILoanServices>().GetAll();

            var loan = Assert.Single(result);

            //assert
            Assert.Equal(bookId, loan.BookId);
            Assert.Equal(readerId, loan.ReaderId);
            Assert.Equal(bookId, loan.Book.Id);
            Assert.Equal(readerId, loan.Reader.Id);
            Assert.Equal("Andmebaaside alused", loan.Book.Title);
            Assert.Equal("Kati Kask", loan.Reader.FullName);
        }
    }
}