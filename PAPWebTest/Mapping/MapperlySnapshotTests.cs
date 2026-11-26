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

using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace PAP.Web.Test.Mapping
{
    /// <summary>The Mapperly mappers must reproduce the snapshots recorded with AutoMapper.</summary>
    public sealed class MapperlySnapshotTests : IDisposable
    {
        private readonly ServiceProvider _services = MappingTestServices.Create();

        [Theory]
        [MemberData(nameof(MappingCatalogue.CaseNames), MemberType = typeof(MappingCatalogue))]
        public void MappingMatchesSnapshot(string caseName)
        {
            using var scope = _services.CreateScope();
            var mapping = new MapperlyUnderTest(scope.ServiceProvider.GetRequiredService<IMapper>(), scope.ServiceProvider);

            SnapshotAssert.Matches(caseName, MappingCatalogue.Cases[caseName](mapping));
        }

        public void Dispose() => _services.Dispose();
    }
}
