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
using PAP.Web.Extensions;

namespace PAP.Web.Models.Profiles
{
    /// <summary>
    /// Generic implementation of mapping a source enum to a datarequestmeta date.
    /// </summary>
    /// <typeparam name="TSourceEnum"></typeparam>
    /// <typeparam name="TDestinationBase"></typeparam>
    public class EnumDataRequestMetaConverter<TSourceEnum, TDestinationBase> : ITypeConverter<TSourceEnum, TDestinationBase>
        where TSourceEnum : struct, Enum
        where TDestinationBase : DataRequestMeta<TSourceEnum>, new()
    {
        public TDestinationBase Convert(TSourceEnum source, TDestinationBase destination, ResolutionContext context)
        {
            destination ??= new TDestinationBase();

            _ = int.TryParse(context.Items[OperationOptionExtensions.DATAREQUESTID].ToString(), out int result);
            destination.DataRequestId = result;
            destination.MetaDate = Enum.Parse<TSourceEnum>(source.ToString());

            return destination;
        }
    }
}