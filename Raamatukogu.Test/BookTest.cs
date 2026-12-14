using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Xunit;

namespace Raamatukogu.Test
{
    public class BookTest : TestBase
    {
        [Fact]
        public async Task Should_AddBook_WhenReturnResult()
        {
            //arrange
            BookDto dto = new()
            {
                Title = "Sipsik",
                Author = "Eno Raud",
                PublishedYear = 1962
            };

            //act
            var result = await Svc<IBookServices>().Create(dto);
            var book = await Svc<IBookServices>().DetailAsync(result.Id);

            //assert
            Assert.NotNull(book);
            Assert.Equal(dto.Title, book.Title);
            Assert.True(book.IsAvailable);
        }

        [Fact]
        public async Task Should_GetBooksByPublishedYear_WhenReturnsEqual()
        {
            //arrange
            int year = 2020;

            //act
            var result = await Svc<IBookServices>()
                .GetByPublishedYear(year);

            //assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Title == "Tarkvara testimine");
            Assert.Contains(result, x => x.Title == "Veebirakendused");
            Assert.DoesNotContain(result, x => x.Title == "Andmebaaside alused");
        }

        [Fact]
        public async Task Should_GetBookByTitle_WhenReturnsEqual()
        {
            //arrange
            string title = "Andmebaaside alused";

            //act
            var result = await Svc<IBookServices>()
                .GetByTitle(title);

            //assert
            Assert.NotNull(result);
            Assert.Equal(title, result.Title);
            Assert.Equal("Jaan Kask", result.Author);
        }

        [Fact]
        public async Task ShouldNot_GetBookByTitle_WhenReturnsNull()
        {
            //arrange
            string title = "Puuduv raamat";

            //act
            var result = await Svc<IBookServices>()
                .GetByTitle(title);

            //assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Should_GetBorrowedBooks_WhenReturnsEqual()
        {
            //arrange
            int id = 2;

            //act
            var result = await Svc<IBookServices>()
                .GetBorrowedBooks();

            //assert
            Assert.Single(result);
            Assert.Equal(id, result.First().Id);
            Assert.False(result.First().IsAvailable);
        }

        [Fact]
        public async Task Should_UpdateBook_WhenReturnsEqual()
        {
            //arrange
            BookDto dto = new()
            {
                Id = 1,
                Title = "Tarkvara testimise alused"
            };

            //act
            await Svc<IBookServices>().Update(dto);

            var result = await Svc<IBookServices>()
                .GetByTitle(dto.Title);

            //assert
            Assert.NotNull(result);
            Assert.Equal(dto.Id, result.Id);
            Assert.Equal(dto.Title, result.Title);
        }

        [Fact]
        public async Task ShouldNot_DeleteBorrowedBook_WhenReturnsNull()
        {
            //arrange
            int id = 2;

            //act
            var result = await Svc<IBookServices>().Delete(id);
            var book = await Svc<IBookServices>().DetailAsync(id);

            //assert
            Assert.Null(result);
            Assert.NotNull(book);
        }

        [Fact]
        public async Task Should_DeleteBook_WhenReturnsResult()
        {
            //arrange
            int id = 1;

            //act
            var result = await Svc<IBookServices>().Delete(id);
            var book = await Svc<IBookServices>().DetailAsync(id);

            //assert
            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
            Assert.Null(book);
        }
    }
}