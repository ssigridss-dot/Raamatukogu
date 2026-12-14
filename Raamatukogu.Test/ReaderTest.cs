using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Xunit;

namespace Raamatukogu.Test
{
    public class ReaderTest : TestBase
    {
        [Fact]
        public async Task Should_AddReader_WhenReturnsResult()
        {
            //arrange
            ReaderDto dto = new()
            {
                FullName = "Mari Mets",
                Email = "mari.mets@example.test"
            };

            //act
            var result = await Svc<IReaderServices>().Create(dto);
            var readers = await Svc<IReaderServices>().GetAll();

            //assert
            Assert.NotNull(result);
            Assert.Equal(dto.FullName, result.FullName);
            Assert.Equal(dto.Email, result.Email);
            Assert.Contains(readers, x => x.Email == dto.Email);
        }
    }
}