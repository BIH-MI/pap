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
        public bool DisableTenantFilter { get; set; } = false;
        public IReadOnlyList<string> CurrentTenants { get; }
        private string CurrentUser { get; }

        public PAPContext(DbContextOptions<PAPContext> options, ITenantAccessor<string> tenantAccessor) : base(options)
        {
            CurrentTenants = tenantAccessor?.Tenants ?? [];
            CurrentUser = tenantAccessor?.PrincipleId ?? string.Empty;
        }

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

            /* person config */
            modelBuilder.Entity<Person>()
                .Property(p => p.PrincipalType)
                .HasConversion<int>()
                .IsRequired();

            modelBuilder.Entity<Person>()
                .HasIndex(x => new { x.PrincipalType, x.PrincipalId })
                .IsUnique();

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

            modelBuilder.Entity<Project>()
                .HasIndex(p => p.Tenant)
                .HasDatabaseName("IX_Projects_Tenant");

            /* datarequest relations */
            modelBuilder.Entity<DataRequest>()
                .HasMany(l => l.DataCategory)
                .WithOne(m => m.DataRequest)
                .HasForeignKey(f => f.DataRequestId);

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
                      .WithMany(p => p.PersonLabels)
                      .HasForeignKey(pl => pl.ProjectID);

                entity.HasOne(pl => pl.Person)
                      .WithMany(p => p.PersonLabels)
                      .HasForeignKey(pl => pl.PersonID);
            });

            /* Global query filter */
            modelBuilder.Entity<Project>().HasQueryFilter(a => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(a.Tenant));

            /* corresonding entities */
            modelBuilder.Entity<CommitteeComment>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<Reminder>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<Vote>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<PAPFile>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<DataRequest>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<MaterialListRequest>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<MaterialRequest>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<PProjectKind>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<ProjectFinanciation>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<ProjectLegalBasis>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<ProjectScope>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<ProjectTimeline>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.Project.Tenant));
            modelBuilder.Entity<DataCategory>().HasQueryFilter(p => DisableTenantFilter || CurrentTenants.Count == 0 || CurrentTenants.Contains(p.DataRequest.Project.Tenant));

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

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            RunTriggers();
            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            RunTriggers();
            return base.SaveChanges();
        }

        private void RunTriggers()
        {
            if (!ChangeTracker.AutoDetectChangesEnabled)
                ChangeTracker.DetectChanges();

            FileTrigger();
            PersonTrigger();
            ProjectTrigger();

            VotesTrigger();

            MaterialAbstractionTrigger();
            MaterialRequestTrigger();
            MaterialListRequestTrigger();

            DataAbstractionTrigger();
            DataRequestTrigger();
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