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
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Npgsql;
using PAP.Domain.Tenant;
using System.Reflection;

namespace PAP.Domain.DAL
{
    public abstract class DesignTimeDbContextFactory<T>
    : IDesignTimeDbContextFactory<T>
    where T : DbContext
    {
        protected string ConnectionStringKey { get; }
        protected string PasswordKey { get; }

        protected DesignTimeDbContextFactory(
            string connectionStringKey,
            string passwordKey)
        {
            ConnectionStringKey = connectionStringKey
                ?? throw new ArgumentNullException(nameof(connectionStringKey));

            PasswordKey = passwordKey
                ?? throw new ArgumentNullException(nameof(passwordKey));
        }

        public T CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddUserSecrets(Assembly.GetExecutingAssembly(), true)
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<T>();

            var connectionString =
                configuration.GetConnectionString(ConnectionStringKey)
                ?? throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringKey}' not found.");

            var password =
                configuration[PasswordKey]
                ?? throw new InvalidOperationException(
                    $"Password '{PasswordKey}' not found.");

            var npgsqlConnectionString =
                new NpgsqlConnectionStringBuilder(connectionString)
                {
                    Password = password
                };

            builder.UseNpgsql(npgsqlConnectionString.ConnectionString);

            return (T)Activator.CreateInstance(typeof(T), builder.Options, new DesignTimeTenantAccessor())!;
        }

        private sealed class DesignTimeTenantAccessor : ITenantAccessor<string>
        {
            public string PrincipleId => string.Empty;
            public List<string> Tenants => [];
        }
    }
}