using FinancialApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<ExpenseItem> ExpenseItems { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Связь: Category -> ExpenseItem (один ко многим)
            modelBuilder.Entity<ExpenseItem>()
                .HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId);

            // Связь: ExpenseItem -> Transaction (один ко многим)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.ExpenseItem)
                .WithMany()
                .HasForeignKey(t => t.ExpenseItemId);
        }
    }
}
