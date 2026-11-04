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

using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PAP.Domain.Models.Identity;

namespace PAP.Web.Shared.Authorization.Access
{
    /// <summary>
    /// Invalidates the cached effective access after every saved identity change that affects it.
    /// Bulk operations (ExecuteUpdate/ExecuteDelete) bypass interceptors and must invalidate explicitly.
    /// </summary>
    public class IdentityAccessInterceptor(AccessCacheInvalidator invalidator) : SaveChangesInterceptor
    {
        private static readonly string[] RelevantUserProperties =
        [
            nameof(ApplicationUser.IsApproved),
            nameof(ApplicationUser.LockoutEnd),
            nameof(ApplicationUser.IsSystemAdmin),
            nameof(ApplicationUser.SecurityStamp),
            nameof(ApplicationUser.Email),
            nameof(ApplicationUser.UserName),
        ];

        // changes collected per context instance between SavingChanges and SavedChanges
        private readonly ConditionalWeakTable<DbContext, PendingInvalidation> _pending = new();

        private sealed class PendingInvalidation
        {
            public bool All { get; set; }
            public HashSet<string> Users { get; } = new(StringComparer.Ordinal);
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            Collect(eventData.Context);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Collect(eventData.Context);
            return ValueTask.FromResult(result);
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            Apply(eventData.Context);
            return result;
        }

        public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            Apply(eventData.Context);
            return ValueTask.FromResult(result);
        }

        public override void SaveChangesFailed(DbContextErrorEventData eventData) => Discard(eventData.Context);

        public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
        {
            Discard(eventData.Context);
            return Task.CompletedTask;
        }

        private void Discard(DbContext? context)
        {
            if (context is not null)
                _pending.Remove(context);
        }

        private void Collect(DbContext? context)
        {
            if (context is null)
                return;

            var pending = new PendingInvalidation();
            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.State is EntityState.Unchanged or EntityState.Detached)
                    continue;

                switch (entry.Entity)
                {
                    case ApplicationUserRoleTenant roleTenant:
                        pending.Users.Add(roleTenant.UserId);
                        break;
                    case ApplicationRoleClaim:
                    case ApplicationRole:
                    case ApplicationTenant when entry.State == EntityState.Deleted:
                        pending.All = true;
                        break;
                    case ApplicationUser user when entry.State is EntityState.Deleted or EntityState.Added || HasRelevantChange(entry):
                        pending.Users.Add(user.Id);
                        break;
                }
            }

            _pending.Remove(context);
            if (pending.All || pending.Users.Count > 0)
                _pending.Add(context, pending);
        }

        // Identity's UpdateAsync marks all columns as modified; only real value changes count
        // (otherwise e.g. the last activity update on every request would clear the cache).
        private static bool HasRelevantChange(EntityEntry entry) =>
            entry.State == EntityState.Modified
            && RelevantUserProperties.Any(name =>
            {
                var property = entry.Property(name);
                return property.IsModified && !Equals(property.OriginalValue, property.CurrentValue);
            });

        private void Apply(DbContext? context)
        {
            if (context is null || !_pending.TryGetValue(context, out var pending))
                return;

            _pending.Remove(context);

            if (pending.All)
                invalidator.InvalidateAll();

            foreach (var userId in pending.Users)
                invalidator.InvalidateUser(userId);
        }
    }
}
