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
using PAP.Domain.Models.PAP.Request;

namespace PAP.Web.Models.Profiles
{
    /// <summary>
    /// Generic implementation of mapping a source datarequestmeta date to an enum.
    /// </summary>
    /// <typeparam name="TSourceBase"></typeparam>
    /// <typeparam name="TDestinationEnum"></typeparam>
    public class DataRequestMetaEnumConverter<TSourceBase, TDestinationEnum> : ITypeConverter<TSourceBase, TDestinationEnum>
        where TSourceBase : DataRequestMeta<TDestinationEnum>
        where TDestinationEnum : struct, Enum
    {
        public TDestinationEnum Convert(TSourceBase source, TDestinationEnum destination, ResolutionContext context)
        {
            return Enum.Parse<TDestinationEnum>(source.MetaDate.ToString());
        }
    }
}