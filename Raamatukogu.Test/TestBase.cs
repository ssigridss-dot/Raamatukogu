using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Raamatukogu.ApplicationServices.Services;
using Raamatukogu.Core.Domain;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Data;

namespace Raamatukogu.Test
{
    public abstract class TestBase
    {
        protected IServiceProvider serviceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();

            SetupServices(services);

            serviceProvider = services.BuildServiceProvider();

            CreateTestData();
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();
            services.AddScoped<IReaderServices, ReaderServices>();
            services.AddScoped<ILoanServices, LoanServices>();

            // Iga test kasutab eraldi andmebaasi, et testid ei sõltuks üksteisest.
            var databaseName = Guid.NewGuid().ToString();

            services.AddDbContext<RaamatukoguContext>(x =>
            {
                x.UseInMemoryDatabase(databaseName);
            });
        }

        protected T Svc<T>()
        {
            return serviceProvider.GetService<T>()!;
        }

        private void CreateTestData()
        {
            var context = Svc<RaamatukoguContext>();

            Book bookA = new()
            {
                Id = 1,
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };

            Book bookB = new()
            {
                Id = 2,
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            Book bookC = new()
            {
                Id = 3,
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };

            Reader readerA = new()
            {
                Id = 1,
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            Loan loan = new()
            {
                Id = 1,
                BookId = 2,
                ReaderId = 1,
                LoanDate = DateTime.Now,
                ReturnDate = null
            };

            context.Books.AddRange(bookA, bookB, bookC);
            context.Readers.Add(readerA);
            context.Loans.Add(loan);

            context.SaveChanges();
        }
    }
}