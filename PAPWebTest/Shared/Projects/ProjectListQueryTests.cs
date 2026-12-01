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

using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.Mappers;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Test.Shared.Projects
{
    /// <summary>The project overview loads its rows with a fixed number of queries, independent of the number of projects.</summary>
    public class ProjectListQueryTests
    {
        private const int ProjectCount = 12;

        [Fact]
        public async Task ProjectList_LoadsTheRowsWithOneQuery()
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await SeedAsync(connection);

            var counter = new QueryCounter();
            await using var context = NewContext(connection, counter);
            var manager = new ProjectManager(new ProjectStore(context));
            var projects = await context.Projects.ToListAsync();

            counter.Count = 0;
            var rows = ProjectMapper.ToIndexProjects(await manager.GetForListAsync(projects), "requester-3@example.test");

            Assert.Equal(1, counter.Count);
            Assert.Equal(ProjectCount, rows.Count);
            Assert.Equal(projects.Select(p => p.ID), rows.Select(r => r.ID));
            var row = rows.Single(r => r.Name == "Project 3");
            Assert.Equal("Requester 3", row.RequesterPersonFullName);
            Assert.Equal("Centre", row.Centrum);
            Assert.Equal(new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero), row.LastStatusChangeDate);
            Assert.True(row.IsAccessable);
            Assert.False(rows.Single(r => r.Name == "Project 4").IsAccessable);
        }

        [Fact]
        public async Task ProjectList_WithoutPreloading_LoadsPerProject()
        {
            // the reason for GetForListAsync: lazy loading queries every navigation of every project
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            await SeedAsync(connection);

            var counter = new QueryCounter();
            await using var context = NewContext(connection, counter);
            var projects = await context.Projects.ToListAsync();

            counter.Count = 0;
            ProjectMapper.ToIndexProjects(projects, "requester-3@example.test");

            Assert.True(counter.Count > ProjectCount, $"{counter.Count} queries");
        }

        private static async Task SeedAsync(SqliteConnection connection)
        {
            await using var context = NewContext(connection, new QueryCounter());
            await context.Database.EnsureCreatedAsync();
            var centrum = new Centrum { Name = "Centre" };
            var coordinator = new Person("coordinator", "coordinator@example.test") { FirstName = "Coordinator", LastName = "Test" };
            for (var i = 1; i <= ProjectCount; i++)
            {
                var project = new Project
                {
                    PublicID = $"P-{i}", Name = $"Project {i}", Tenant = "tenant", Status = ProjectStatus.Review,
                    Requester = new Person($"requester-{i}", $"requester-{i}@example.test") { FirstName = "Requester", LastName = $"{i}" },
                    PrimaryCoordinator = coordinator, SecondaryCoordinator = coordinator, Centrum = centrum,
                    DateCreated = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
                };
                project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Draft, CreationDate = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero) });
                project.Timeline.Add(new ProjectTimeline { Status = ProjectStatus.Review, CreationDate = new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero) });
                context.Projects.Add(project);
            }
            await context.SaveChangesAsync();
        }

        private static ListContext NewContext(SqliteConnection connection, QueryCounter counter) =>
            new(new DbContextOptionsBuilder<PAPContext>().UseSqlite(connection).AddInterceptors(counter).Options);

        private sealed class QueryCounter : DbCommandInterceptor
        {
            public int Count;

            public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData,
                InterceptionResult<DbDataReader> result)
            {
                Count++;
                return result;
            }

            public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
                CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
            {
                Count++;
                return ValueTask.FromResult(result);
            }
        }

        private sealed class ListContext : PAPContext
        {
            // logic test without tenant context; the tenant query filters are fail-closed
            public ListContext(DbContextOptions<PAPContext> options) : base(options, null!) => DisableTenantFilter = true;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
                modelBuilder.Entity<ProjectTimeline>().Property(x => x.CreationDate)
                    .HasConversion(x => x.UtcDateTime, x => new DateTimeOffset(x, TimeSpan.Zero));
            }
        }
    }
}
