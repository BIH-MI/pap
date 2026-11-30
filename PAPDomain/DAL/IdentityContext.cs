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

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PAP.Domain.Models.Identity;
using PAP.Domain.Tenant;
using System.Linq.Expressions;
using System.Reflection.Emit;

namespace PAP.Domain.DAL
{
    public class IdentityContext : IdentityDbContext<
        ApplicationUser, ApplicationRole, string,
        ApplicationUserClaim, ApplicationUserRoleTenant, ApplicationUserLogin,
        ApplicationRoleClaim, ApplicationUserToken>
    {
        /// <summary>
        /// Only for seeding, migrations and the identity flows of <see cref="BeginTenantFreeLookup"/>.
        /// </summary>
        public bool DisableTenantFilter { get; set; } = false;

        /// <summary>
        /// Tenants of the current request or background scope, read on every query (the context is created
        /// during authentication, before the tenant claims exist). Empty means: no foreign users.
        /// </summary>
        public IReadOnlyList<string> CurrentTenants => _tenantAccessor?.Tenants ?? [];

        /// <summary>The signed-in user always sees his own account data.</summary>
        public string CurrentPrincipalId => _tenantAccessor?.PrincipleId ?? string.Empty;

        private readonly ITenantAccessor<string> _tenantAccessor;

        /// <summary>
        /// Disables the tenant filter until the returned scope is disposed. Only for identity flows that must
        /// find an account without tenant context (sign-in, registration, password reset, security stamp check).
        /// </summary>
        public IDisposable BeginTenantFreeLookup()
        {
            var previous = DisableTenantFilter;
            DisableTenantFilter = true;
            return new RestoreFilter(this, previous);
        }

        private sealed class RestoreFilter(IdentityContext context, bool previous) : IDisposable
        {
            public void Dispose() => context.DisableTenantFilter = previous;
        }

        /// <summary>
        /// Initializes a new instance of the identity context
        /// </summary>
        /// <param name="options">DbContext options</param>
        /// <param name="tenantAccessor">Tenent accessor</param>
        public IdentityContext(DbContextOptions<IdentityContext> options, ITenantAccessor<string> tenantAccessor) : base(options)
        {
            _tenantAccessor = tenantAccessor;
        }

        
        public DbSet<ApplicationTenant> Tenants { get; set; }
        public DbSet<ApplicationUserRoleTenant> UserRoleTenants { get; set; }

        public DbSet<ServicePrincipal> ServicePrincipals { get; set; }
        public DbSet<ServicePrincipalRoleTenant> ServicePrincipalRoleTenants { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder
            .UseLazyLoadingProxies();

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Configures all DateTime-Properties as 'timestamp with time zone'
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp with time zone");
            configurationBuilder.Properties<DateTimeOffset>().HaveColumnType("timestamp with time zone");
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="builder"></param>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            RenameIdentityTables(builder);

            // Mapping for ApplicationRole
            builder.Entity<ApplicationRole>(b =>
            {
                // Each Role can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoleTenants)
                    .WithOne(e => e.Role)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();

                // Each Role can have many associated RoleClaims
                b.HasMany(e => e.RoleClaims)
                    .WithOne(e => e.Role)
                    .HasForeignKey(rc => rc.RoleId)
                    .IsRequired();

                b.HasIndex(e => e.Name).IsUnique();
            });

            // Mapping for ApplicationUser
            builder.Entity<ApplicationUser>(b =>
            {
                // Each User can have many UserClaims
                b.HasMany(e => e.Claims)
                    .WithOne(e => e.User)
                    .HasForeignKey(uc => uc.UserId)
                    .IsRequired();

                // each user can have an UpdatedBy User
                b.HasOne(e => e.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedById)
                    .OnDelete(DeleteBehavior.NoAction);

                // Each User can have many UserLogins
                b.HasMany(e => e.Logins)
                    .WithOne(e => e.User)
                    .HasForeignKey(ul => ul.UserId)
                    .IsRequired();

                // Each User can have many UserTokens
                b.HasMany(e => e.Tokens)
                    .WithOne(e => e.User)
                    .HasForeignKey(ut => ut.UserId)
                    .IsRequired();

                b.HasIndex(u => u.NormalizedUserName).HasDatabaseName("UserNameIndex");
            });

            // Mapping for ServicePrincipalRoleTenant
            builder.Entity<ServicePrincipalRoleTenant>().HasKey(r => new { r.RoleId, r.ServicePrincipalId, r.TenantId });

            builder.Entity<ServicePrincipalRoleTenant>(b =>
            {
                b.HasKey(r => new { r.RoleId, r.ServicePrincipalId, r.TenantId });

                b.HasIndex(r => r.TenantId)
                    .HasDatabaseName("IX_ServicePrincipalRoleTenants_TenantId");

                b.HasIndex(r => new { r.ServicePrincipalId, r.TenantId })
                    .HasDatabaseName("IX_ServicePrincipalRoleTenants_ServicePrincipal_Tenant");

                b.HasOne(r => r.ServicePrincipal)
                    .WithMany(sp => sp.ServicePrincipalRoleTenants)
                    .HasForeignKey(r => r.ServicePrincipalId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(r => r.Role)
                    .WithMany(r => r.ServicePrincipalRoleTenants)
                    .HasForeignKey(r => r.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(r => r.Tenant)
                    .WithMany(t => t.ServicePrincipalRoleTenants)
                    .HasForeignKey(r => r.TenantId)
                    .OnDelete(DeleteBehavior.Cascade);
            });


            // Mapping for ApplicationUserRoleTenant
            builder.Entity<ApplicationUserRoleTenant>().HasKey(r => new { r.RoleId, r.UserId, r.TenantId });

            builder.Entity<ApplicationUserRoleTenant>(b =>
            {
                b.HasKey(r => new { r.RoleId, r.UserId, r.TenantId });

                b.HasIndex(r => r.TenantId)
                    .HasDatabaseName("IX_UserRoleTenants_TenantId");
                b.HasIndex(r => new { r.UserId, r.TenantId })
                    .HasDatabaseName("IX_UserRoleTenants_User_Tenant");

                b.HasOne(r => r.User).WithMany(r => r.UserRoleTenants).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(r => r.Role).WithMany(r => r.UserRoleTenants).HasForeignKey(r => r.RoleId).OnDelete(DeleteBehavior.Cascade);
                b.HasOne(r => r.Tenant).WithMany(r => r.UserRoleTenants).HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
            });

            // Mapping for PreviousPassword
            builder.Entity<PreviousPassword>(b =>
            {
                b.HasKey(p => new { p.PasswordHash, p.UserId });
                
                b.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);

                b.HasIndex(p => p.UserId);
            });


            /* Global query filters: fail-closed, own account always visible */
            builder.Entity<ApplicationUser>().HasQueryFilter(u =>
                DisableTenantFilter
                || u.Id == CurrentPrincipalId
                || u.UserRoleTenants.Any(urt => CurrentTenants.Contains(urt.TenantId)));

            /* corresponding entities */

            builder.Entity<ApplicationUserClaim>().HasQueryFilter(x =>
                DisableTenantFilter
                || x.UserId == CurrentPrincipalId
                || x.User.UserRoleTenants.Any(urt => CurrentTenants.Contains(urt.TenantId)));

            builder.Entity<ApplicationUserLogin>().HasQueryFilter(x =>
                DisableTenantFilter
                || x.UserId == CurrentPrincipalId
                || x.User.UserRoleTenants.Any(urt => CurrentTenants.Contains(urt.TenantId)));

            builder.Entity<ApplicationUserToken>().HasQueryFilter(x =>
                DisableTenantFilter
                || x.UserId == CurrentPrincipalId
                || x.User.UserRoleTenants.Any(urt => CurrentTenants.Contains(urt.TenantId)));

            builder.Entity<PreviousPassword>().HasQueryFilter(x =>
                DisableTenantFilter
                || x.UserId == CurrentPrincipalId
                || x.User.UserRoleTenants.Any(urt => CurrentTenants.Contains(urt.TenantId)));

            // more performant
            builder.Entity<ApplicationUserRoleTenant>().HasQueryFilter(urt =>
                DisableTenantFilter || urt.UserId == CurrentPrincipalId || CurrentTenants.Contains(urt.TenantId));
        }

        protected void RenameIdentityTables(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("PAP");
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable(name: "User");
            });
            builder.Entity<ApplicationRole>(entity =>
            {
                entity.ToTable(name: "Role");
            });
            builder.Entity<ApplicationUserClaim>(entity =>
            {
                entity.ToTable("UserClaim");
            });
            builder.Entity<ApplicationUserRoleTenant>(entity =>
            {
                entity.ToTable("UserRoleTenant");
            });
            builder.Entity<ApplicationUserLogin>(entity =>
            {
                entity.ToTable("UserLogin");
            });
            builder.Entity<ApplicationRoleClaim>(entity =>
            {
                entity.ToTable("RoleClaim");
            });
            builder.Entity<ApplicationUserToken>(entity =>
            {
                entity.ToTable("UserToken");
            });
            builder.Entity<ApplicationTenant>(entity =>
            {
                entity.ToTable("Tenant");
                entity.Property(t => t.Description).HasMaxLength(ApplicationTenant.DescriptionMaxLength);
            });
            builder.Entity<ServicePrincipal>(entity =>
            {
                entity.ToTable("ServicePrincipal");
            });
            builder.Entity<ServicePrincipalRoleTenant>(entity =>
            {
                entity.ToTable("ServicePrincipalRoleTenant");
            });
        }

        // SaveChanges() and SaveChangesAsync(CancellationToken) call these overloads, so the triggers run once on every save.
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            RunTriggers();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            RunTriggers();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void RunTriggers()
        {
            if (!ChangeTracker.AutoDetectChangesEnabled)
                ChangeTracker.DetectChanges();

            UserAddedTrigger();
            UserUpdatedTrigger();
        }

        public void UserAddedTrigger()
        {
            var entities = ChangeTracker.Entries<ApplicationUser>()
                            .Where(x => x.State == EntityState.Added)
                            .Select(e => e.Entity);

            foreach (var entity in entities)
            {
                if (entity.DateCreated == default)
                    entity.DateCreated = DateTime.UtcNow;

                if (entity.UpdatedAt == default)
                    entity.UpdatedAt = entity.DateCreated;
            }
        }

        public void UserUpdatedTrigger()
        {
            foreach (var entry in ChangeTracker.Entries<ApplicationUser>()
                         .Where(e => e.State == EntityState.Modified))
            {
                var triggerFields = new HashSet<string>
                {
                    nameof(ApplicationUser.LastPasswordChangedDate),
                    nameof(ApplicationUser.PasswordQuestion),
                    nameof(ApplicationUser.PasswordAnswer),
                    nameof(ApplicationUser.IsApproved),
                    nameof(ApplicationUser.Language),
                    nameof(ApplicationUser.Email),
                    nameof(ApplicationUser.EmailConfirmed),
                    nameof(ApplicationUser.PasswordHash),
                    nameof(ApplicationUser.PhoneNumber),
                    nameof(ApplicationUser.PhoneNumberConfirmed),
                    nameof(ApplicationUser.TwoFactorEnabled),
                    nameof(ApplicationUser.ADUserName),
                    nameof(ApplicationUser.TwoFactorMethod),
                    nameof(ApplicationUser.LockoutEnd),
                };

                var anyRelevantChange = entry.Properties.Any(p =>
                    p.IsModified
                    && triggerFields.Contains(p.Metadata.Name)
                    && !Equals(p.OriginalValue, p.CurrentValue));

                var currentUser = _tenantAccessor?.PrincipleId;
                if (anyRelevantChange)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    if (!string.IsNullOrEmpty(currentUser)) entry.Entity.UpdatedById = currentUser;
                }
            }
        }
    }
}