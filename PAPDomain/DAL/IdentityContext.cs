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

namespace PAP.Domain.DAL
{
    public class IdentityContext : IdentityDbContext<
        ApplicationUser, ApplicationRole, string,
        ApplicationUserClaim, ApplicationUserRoleTenant, ApplicationUserLogin,
        ApplicationRoleClaim, ApplicationUserToken>
    {
        private ITenantAccessor<string>? TenantAccessor { get; set; }

        /// <summary>
        /// Initializes a new instance of the identity context
        /// </summary>
        /// <param name="options">DbContext options</param>
        /// <param name="tenantAccessor">Tenent accessor</param>
        public IdentityContext(DbContextOptions<IdentityContext> options, ITenantAccessor<string>? tenantAccessor)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            TenantAccessor = tenantAccessor;
        }

        public DbSet<ApplicationTenant> Tenants { get; set; }
        public DbSet<ApplicationUserRoleTenant> UserRoleTenants { get; set; }

        /// <summary>
        /// Creates a new instance of the identity context.
        /// </summary>
        /// <param name="options">DbContext options</param>
        /// <returns>The identity context.</returns>
        public static IdentityContext Create(DbContextOptions<IdentityContext> options)
        {
            return new IdentityContext(options, tenantAccessor: null);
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
            });

            // Mapping for ApplicationUser
            builder.Entity<ApplicationUser>(b =>
            {
                // Each User can have many UserClaims
                b.HasMany(e => e.Claims)
                    .WithOne(e => e.User)
                    .HasForeignKey(uc => uc.UserId)
                    .IsRequired();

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
            });

            // Mapping for ApplicationUserRoleTenant
            builder.Entity<ApplicationUserRoleTenant>().HasKey(r => new { r.RoleId, r.UserId, r.TenantId });

            builder.Entity<ApplicationUserRoleTenant>()
                .HasOne(r => r.User)
                .WithMany(r => r.UserRoleTenants)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ApplicationUserRoleTenant>()
            .HasOne(r => r.Role)
            .WithMany(r => r.UserRoleTenants)
            .HasForeignKey(r => r.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ApplicationUserRoleTenant>()
                .HasOne(r => r.Tenant)
                .WithMany(r => r.UserRoleTenants)
                .HasForeignKey(r => r.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Mapping for PreviousPassword
            builder.Entity<PreviousPassword>().HasKey(p => new { p.PasswordHash, p.UserId });

            /* Query Filters */
            builder.Entity<ApplicationUser>()
                .HasQueryFilter(user =>
                    TenantAccessor == null
                    || TenantAccessor.Tenants == null
                    || TenantAccessor.Tenants.Count == 0
                    || user.UserRoleTenants.Any(urt => TenantAccessor.Tenants.Contains(urt.TenantId))
                );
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
            });
        }

        public override int SaveChanges()
        {
            return SaveChangesAsync().Result;
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (!ChangeTracker.AutoDetectChangesEnabled) ChangeTracker.DetectChanges();

            UserAddedTrigger();
            UserUpdatedTrigger();

            return base.SaveChangesAsync(cancellationToken);
        }

        public void UserAddedTrigger()
        {
            var entities = ChangeTracker.Entries<ApplicationUser>().Where(
               x => x.State == EntityState.Added).Select(e => e.Entity);

            foreach (var entity in entities)
            {
                var user = entity;
                user.DateCreated = DateTime.UtcNow;
            }
        }

        public void UserUpdatedTrigger()
        {
            var entities = ChangeTracker.Entries<ApplicationUser>().Where(
               x => x.State == EntityState.Modified);

            foreach (var entity in entities)
            {
                if (entity.OriginalValues[nameof(ApplicationUser.LastActivityDate)]
                    == entity.CurrentValues[nameof(ApplicationUser.LastActivityDate)])
                {
                    var user = entity.Entity;
                    user.UpdatedAt = DateTime.UtcNow;
                }
            }
        }
    }
}