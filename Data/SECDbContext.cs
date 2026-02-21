using Microsoft.EntityFrameworkCore;
using Smart_Expense_Categorizer_API.Model;
using Smart_Expense_Categorizer_API.Model.DTO;

namespace Smart_Expense_Categorizer_API.Data
{
    public class SECDbContext : DbContext
    {
        public SECDbContext(DbContextOptions options) : base(options)
        {
        }

        protected SECDbContext()
        {
        }

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SummaryDTO>()
                .HasNoKey();
        }
    }
}
