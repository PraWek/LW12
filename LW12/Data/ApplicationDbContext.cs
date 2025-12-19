using Microsoft.EntityFrameworkCore;
using CellularCompany.Models;

namespace CellularCompany.Data
{
    /// <summary>
    /// контекст базы данных приложения
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// инициализирует новый экземпляр контекста базы данных
        /// </summary>
        /// <param name="options">параметры конфигурации контекста</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// набор данных клиентов
        /// </summary>
        public DbSet<Customer> Customers { get; set; } = null!;

        /// <summary>
        /// набор данных тарифных планов
        /// </summary>
        public DbSet<Plan> Plans { get; set; } = null!;

        /// <summary>
        /// набор данных контрактов
        /// </summary>
        public DbSet<Contract> Contracts { get; set; } = null!;

        /// <summary>
        /// настраивает модель базы данных
        /// </summary>
        /// <param name="modelBuilder">построитель модели</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Customer)
                .WithMany(cu => cu.Contracts)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Plan)
                .WithMany(p => p.Contracts)
                .HasForeignKey(c => c.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasIndex(c => c.ContractNumber)
                .IsUnique();
        }
    }
}
