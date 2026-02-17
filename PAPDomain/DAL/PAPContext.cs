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
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Domain.Tenant;

namespace PAP.Domain.DAL
{
    public class PAPContext : DbContext
    {
        private ITenantAccessor<string>? TenantAccessor { get; set; }

        public PAPContext(DbContextOptions<PAPContext> options, ITenantAccessor<string>? tenantAccessor) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            TenantAccessor = tenantAccessor;
        }

        protected PAPContext() { }

        public DbSet<Disease> Diseases { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<DataRequest> DataRequests { get; set; }
        public DbSet<ProjectLegalBasis> LegalBasis { get; set; }
        public DbSet<ProjectFinanciation> Financiation { get; set; }
        public DbSet<ProjectScope> Scope { get; set; }
        public DbSet<PProjectKind> ProjectKind { get; set; }
        public DbSet<DataAbstraction> DataAbstractions { get; set; }
        public DbSet<MaterialRequest> MaterialRequests { get; set; }
        public DbSet<Quantity> Quantity { get; set; }
        public DbSet<MaterialAbstraction> MaterialAbstractions { get; set; }
        public DbSet<PAPFile> Files { get; set; }
        public DbSet<MaterialListRequest> MaterialListRequests { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Centrum> Centrums { get; set; }
        public DbSet<ProjectTimeline> ProjectTimeline { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<PersonLabel> PersonLabels { get; set; }
        public DbSet<PersonList> PersonLists { get; set; }
        public DbSet<CommitteeComment> CommitteeComments { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("PAP");

            modelBuilder.Entity<Project>()
                .HasOne(s => s.Requester)
                .WithMany(r => r.Projects);

            modelBuilder.Entity<Project>()
                .HasIndex(s => s.PublicID)
                .IsUnique();

            modelBuilder.Entity<Centrum>()
                .HasMany(e => e.Projects)
                .WithOne(e => e.Centrum)
                .OnDelete(DeleteBehavior.SetNull)
                .HasForeignKey(e => e.CentrumId)
                .IsRequired(false);

            modelBuilder.Entity<Vote>()
                .HasKey(k => new { k.ProjectID, k.PersonID, k.DateCreated });

            modelBuilder.Entity<PAPFile>(e =>
            {
                e.ToTable(name: "Files");
            });

            /* project relations */
            modelBuilder.Entity<Project>()
                .HasMany(l => l.LegalBasis)
                .WithOne(m => m.Project)
                .HasForeignKey(f => f.ProjectId);

            modelBuilder.Entity<Project>()
                .HasMany(l => l.Financiation)
                .WithOne(m => m.Project)
                .HasForeignKey(f => f.ProjectId);

            modelBuilder.Entity<Project>()
                .HasMany(l => l.Scope)
                .WithOne(m => m.Project)
                .HasForeignKey(f => f.ProjectId);

            modelBuilder.Entity<Project>()
                .HasMany(l => l.ProjectKind)
                .WithOne(m => m.Project)
                .HasForeignKey(f => f.ProjectId);

            /* datarequest relations */
            modelBuilder.Entity<DataRequest>()
                .HasMany(l => l.DataCategory)
                .WithOne(m => m.DataRequest)
                .HasForeignKey(f => f.DataRequestId);

            modelBuilder.Entity<Project>()
            .HasQueryFilter(a => TenantAccessor == null ||
                     TenantAccessor.Tenants!.Count == 0 ||
                     TenantAccessor.Tenants.Contains(a.Tenant));

            /* materialrequest / abstraction properties */
            modelBuilder.Entity<MaterialRequest>()
                .Property(p => p.AliquotAmount)
                .HasPrecision(9, 2);

            modelBuilder.Entity<MaterialAbstraction>()
                .Property(p => p.AliquotAmount)
                .HasPrecision(9, 2);

            modelBuilder.Entity<MaterialListRequest>()
                .HasOne(lr => lr.File)
                .WithMany()
                .HasForeignKey(lr => lr.FileId)
                .IsRequired();

            /* personLabel properties */
            modelBuilder.Entity<PersonLabel>(entity =>
            {
                entity.HasKey(pl => pl.Id);

                entity.HasOne(pl => pl.Project)
                      .WithMany(p => p.PersonLabels) // falls Project eine ICollection<PersonLabel> hat
                      .HasForeignKey(pl => pl.ProjectID);

                entity.HasOne(pl => pl.Person)
                      .WithMany(p => p.PersonLabels) // falls Person eine ICollection<PersonLabel> hat
                      .HasForeignKey(pl => pl.PersonID);
            });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder
            .UseLazyLoadingProxies();
        //.EnableDetailedErrors()
        //.EnableSensitiveDataLogging();


        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Konfiguriert alle DateTime-Properties global als 'timestamp with time zone'
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp with time zone");
        }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (!ChangeTracker.AutoDetectChangesEnabled) ChangeTracker.DetectChanges();

            FileTrigger();
            PersonTrigger();
            ProjectTrigger();

            VotesTrigger();
            MaterialAbstractionTrigger();
            MaterialRequestTrigger();
            MaterialListRequestTrigger();

            DataAbstractionTrigger();
            DataRequestTrigger();

            return await base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            if (!ChangeTracker.AutoDetectChangesEnabled) ChangeTracker.DetectChanges();

            FileTrigger();
            PersonTrigger();
            ProjectTrigger();

            VotesTrigger();

            MaterialAbstractionTrigger();
            MaterialRequestTrigger();
            DataAbstractionTrigger();
            DataRequestTrigger();

            return base.SaveChanges();
        }

        public void VotesTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<Vote>()
            .Where(e => e.State == EntityState.Modified).Select(e => e.Entity))
            {
                if (!entry.DateVoted.HasValue) entry.DateVoted = DateTime.UtcNow;
            }
        }

        public void FileTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<PAPFile>()
            .Where(e => e.State == EntityState.Added))
            {
                entry.Entity.UploadDate = DateTime.UtcNow;
            }
        }

        public void PersonTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<Person>()
            .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added))
            {
                entry.Entity.LastUpdated = DateTime.UtcNow;
            }
        }

        public void ProjectTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<Project>()
            .Where(e => e.State == EntityState.Added))
            {
                entry.Entity.DateCreated = DateTime.UtcNow;
            }
        }

        public void MaterialAbstractionTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<MaterialAbstraction>()
            .Where(e => e.State == EntityState.Added))
            {
                entry.Entity.DateCreated = DateTime.UtcNow;
            }
        }

        public void MaterialRequestTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<MaterialRequest>()
            .Where(e => e.State == EntityState.Added).Select(e => e.Entity))
            {
                entry.DateCreated = DateTime.UtcNow;
                entry.Status = RequestStatus.Requested;
            }
        }

        public void MaterialListRequestTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<MaterialListRequest>()
            .Where(e => e.State == EntityState.Added).Select(e => e.Entity))
            {
                entry.DateCreated = DateTime.UtcNow;
                entry.Status = RequestStatus.Requested;
            }
        }

        public void DataAbstractionTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<DataAbstraction>()
            .Where(e => e.State == EntityState.Added).Select(e => e.Entity))
            {
                entry.DateCreated = DateTime.UtcNow;
            }
        }

        public void DataRequestTrigger()
        {
            foreach (var entry in ChangeTracker
            .Entries<DataRequest>()
            .Where(e => e.State == EntityState.Added).Select(e => e.Entity))
            {
                entry.DateCreated = DateTime.UtcNow;
                entry.Status = RequestStatus.Requested;
            }
        }
    }
}