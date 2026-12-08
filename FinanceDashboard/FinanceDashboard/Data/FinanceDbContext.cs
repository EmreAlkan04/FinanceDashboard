using FinanceDashboard.Client.Model;
using FinanceDashboard.Model;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboard.Data
{
    public class FinanceDbContext : DbContext
    {

        public const int CategoryNameMaxLength = 100;
        public const int NoteMaxLength = 500;

        public FinanceDbContext(
            DbContextOptions<FinanceDbContext> options) : base(options)
        {

        }

        public DbSet<ExpensesModel> Expenses => Set<ExpensesModel>();
        public DbSet<FortuneModel> Fortune => Set<FortuneModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpensesModel>(entity =>
            {
                entity.ToTable("Expenses");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Category)
                      .IsRequired()
                      .HasMaxLength(CategoryNameMaxLength);

                entity.Property(e => e.Note)
                      .HasMaxLength(NoteMaxLength);

                entity.Property(e => e.Date)
                      .HasColumnType("date");

                entity.HasIndex(e => e.Date);
                entity.HasIndex(e => e.Category);

                //entity.Property(e => e.Image)
                //    .HasColumnType("varbinary(max)")
                //    .IsRequired(false);
            });

            modelBuilder.Entity<FortuneModel>(entity =>
            {
                entity.ToTable("Fortune");
                entity.HasKey(e => e.Guid);

                entity.Property(e => e.Worth)
                .IsRequired();

                entity.Property(e => e.Timestamp)
                .HasColumnType("date");

                entity.HasIndex(e => e.Timestamp);
            });
        }
    }
}
