using FinanceDashboard.Client.Model;
using FinanceDashboard.Model;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboard.Data
{
    public class FinanceDbContext : DbContext
    {

        public const int CategoryNameMaxLength = 100;
        public const int NoteMaxLength = 500;
        public string? CurrentUser { get; } = string.Empty;

        public FinanceDbContext(
            DbContextOptions<FinanceDbContext> options, IUserService userService) : base(options)
        {
            CurrentUser = userService.UserId;
        }

        public DbSet<ExpensesModel> Expenses => Set<ExpensesModel>();
        public DbSet<FortuneModel> Fortune => Set<FortuneModel>();
        public DbSet<UserModel> Users => Set<UserModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

                entity.HasOne(e => e.User)
                        .WithMany(u => u.Expenses)
                        .HasForeignKey(e => e.UserId)
                        .IsRequired();

                entity.HasQueryFilter(e => e.UserId == CurrentUser);

            });

            modelBuilder.Entity<UserModel>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Email)
                        .IsRequired();

                entity.Property(u => u.Name)
                .HasMaxLength(250);

                entity.Property(u => u.Surname)
                .HasMaxLength(250);

                entity.HasIndex(u => u.Id)
                        .IsUnique();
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
