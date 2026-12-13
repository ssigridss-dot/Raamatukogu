using Microsoft.EntityFrameworkCore;
using Raamatukogu.Core.Domain;

namespace Raamatukogu.Data
{
    public class RaamatukoguContext : DbContext
    {
        public RaamatukoguContext(DbContextOptions<RaamatukoguContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}