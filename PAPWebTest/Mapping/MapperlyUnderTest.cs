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
    /// <summary>
    /// The Mapperly mappers, called the way the controllers and services call them. During the migration, operations
    /// that are not ported yet fall back to the AutoMapper reference implementation.
    /// </summary>
    public class MapperlyUnderTest(IMapper mapper, IServiceProvider services) : AutoMapperUnderTest(mapper)
    {
        private T Get<T>() where T : notnull => services.GetRequiredService<T>();
    }
}
