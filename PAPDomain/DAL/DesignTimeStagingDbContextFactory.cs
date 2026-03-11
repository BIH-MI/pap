using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Reflection;

namespace PAP.Domain.DAL
{
    public class DesignTimeStagingDbContextFactory : IDesignTimeDbContextFactory<StagingContext>
    {
        public StagingContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddUserSecrets(Assembly.GetExecutingAssembly(), true)
               .AddJsonFile("appsettings.json")
               .Build();

            var builder = new DbContextOptionsBuilder<StagingContext>();

            var connectionString =
                configuration.GetConnectionString("StagingContext.Core")
                ?? throw new InvalidOperationException(
                    $"Connection string '{"StagingContext.Core"}' not found.");

            var password =
                configuration["DbPassword"]
                ?? throw new InvalidOperationException(
                    $"Password '{"DbPassword"}' not found.");

            var npgsqlConnectionString =
                new NpgsqlConnectionStringBuilder(connectionString)
                {
                    Password = password
                };

            builder.UseNpgsql(npgsqlConnectionString.ConnectionString);

            return new StagingContext(builder.Options);
        }
    }
}