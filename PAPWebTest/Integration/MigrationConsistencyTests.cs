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
using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.DAL;
using PAP.Web.Test.Integration.Infrastructure;

namespace PAP.Web.Test.Integration
{
    /// <summary>The EF models must not differ from the last migration snapshot (also for hand written migrations).</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class MigrationConsistencyTests(IntegrationFixture fixture)
    {
        [Fact]
        public void IdentityContext_HasNoPendingModelChanges()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            Assert.False(scope.ServiceProvider.GetRequiredService<IdentityContext>().Database.HasPendingModelChanges());
        }

        [Fact]
        public void PapContext_HasNoPendingModelChanges()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            Assert.False(scope.ServiceProvider.GetRequiredService<PAPContext>().Database.HasPendingModelChanges());
        }
    }
}
