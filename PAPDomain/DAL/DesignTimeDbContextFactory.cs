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
    public class DesignTimeDbContextFactory<T> : IDesignTimeDbContextFactory<T>
        where T : DbContext
    {
        public string ConnectionStringKey { get; init; }
        public string PasswordKey { get; init; }

        public T? CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddUserSecrets(Assembly.GetExecutingAssembly(), true)
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<T>();

            var npgsqlConnectionString = new NpgsqlConnectionStringBuilder(configuration.GetConnectionString(ConnectionStringKey))
            {
                Password = configuration[PasswordKey]
            };

            builder.UseNpgsql(npgsqlConnectionString.ConnectionString);

            var dbContext = Activator.CreateInstance(typeof(T), [builder.Options, null]) as T;

            return dbContext;
        }
    }
}