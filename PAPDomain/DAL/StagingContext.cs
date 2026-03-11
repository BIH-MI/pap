using Microsoft.EntityFrameworkCore;
using PAP.Domain.Models.Staging;

namespace PAP.Domain.DAL
{
    public class StagingContext : DbContext
    {
        public DbSet<StagingProposal> StagingProposals { get; set; }
        public DbSet<StagingProposalFile> StagingProposalFiles { get; set; }

        public StagingContext(DbContextOptions<StagingContext> options) 
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("PAP");

            modelBuilder.Entity<StagingProposal>(e =>
            {
                e.ToTable(name: "StagingProposal");
            });

            modelBuilder.Entity<StagingProposalFile>(e =>
            {
                e.ToTable(name: "StagingProposalFile");
            });

            modelBuilder.Entity<StagingProposal>()
                .HasMany(x => x.Files)
                .WithOne(x => x.Proposal)
                .HasForeignKey(x => x.ProposalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StagingProposal>()
                .Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            modelBuilder.Entity<StagingProposalFile>()
                .Property(x => x.FileCategory)
                .HasConversion<int>()
                .IsRequired();

            modelBuilder.Entity<StagingProposalFile>()
                .Property(p => p.ChecksumAlgorithm)
                .HasMaxLength(20);

            modelBuilder.Entity<StagingProposalFile>()
                .Property(p => p.ChecksumHex)
                .HasMaxLength(64);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder
            .UseLazyLoadingProxies();

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Configures all DateTime-Properties global as 'timestamp with time zone'
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp with time zone");
        }
    }
}
