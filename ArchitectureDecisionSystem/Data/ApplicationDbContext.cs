
using ArchitectureDecisionSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureDecisionSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<ArchitectureDecision> ArchitectureDecisions { get; set; }
        public DbSet<DecisionOption> DecisionOptions { get; set; }
        public DbSet<DecisionHistory> DecisionHistory { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ana karar - alternatifler ilişkisi
            modelBuilder.Entity<ArchitectureDecision>()
                .HasMany(d => d.Options)
                .WithOne(o => o.ArchitectureDecision)
                .HasForeignKey(o => o.ArchitectureDecisionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ana karar - seçili karar ilişkisi
            modelBuilder.Entity<ArchitectureDecision>()
                .HasOne(d => d.SelectedDecision)
                .WithMany()
                .HasForeignKey(d => d.SelectedDecisionId)
                .OnDelete(DeleteBehavior.NoAction);

            // Geçmiş - önceki karar ilişkisi
            modelBuilder.Entity<DecisionHistory>()
                .HasOne(h => h.PreviousDecisionOption)
                .WithMany()
                .HasForeignKey(h => h.PreviousDecisionOptionId)
                .OnDelete(DeleteBehavior.NoAction);

            // Geçmiş - yeni karar ilişkisi
            modelBuilder.Entity<DecisionHistory>()
                .HasOne(h => h.NewDecisionOption)
                .WithMany()
                .HasForeignKey(h => h.NewDecisionOptionId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
