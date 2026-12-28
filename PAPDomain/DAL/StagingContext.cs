// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using Microsoft.EntityFrameworkCore;
using PAP.Domain.Models.PAP.Request;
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

            // a proposal of a source system is staged once per tenant, also with two workers running at the same time
            modelBuilder.Entity<StagingProposal>()
                .HasIndex(x => new { x.TenantId, x.SourceSystem, x.ExternalRequestId })
                .IsUnique();

            modelBuilder.Entity<StagingProposal>()
                .Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            modelBuilder.Entity<StagingProposal>()
                .Property(p => p.PayloadJson)
                .HasColumnType("jsonb")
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
            configurationBuilder.Properties<DateTimeOffset>().HaveColumnType("timestamp with time zone");
        }
    }
}
