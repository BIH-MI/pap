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

using PAP.Domain.Models.PAP.Request;

namespace PAP.Web.Models.Mappers
{
    /// <summary>
    /// Multi-select enum values of a project (legal basis, financiation, scope, kind) or data request (category) are
    /// stored as meta entities; these methods convert between the enum value and the entity.
    /// </summary>
    public static class MetaMapper
    {
        public static TMeta ToProjectMeta<TEnum, TMeta>(TEnum value, int projectId)
            where TEnum : struct, Enum
            where TMeta : ProjectMeta<TEnum>, new()
            => new() { ProjectId = projectId, MetaDate = value };

        public static TMeta ToDataRequestMeta<TEnum, TMeta>(TEnum value, int dataRequestId)
            where TEnum : struct, Enum
            where TMeta : DataRequestMeta<TEnum>, new()
            => new() { DataRequestId = dataRequestId, MetaDate = value };

        public static ProjectLegalBasis ToLegalBasis(LegalBasis value, int projectId) => ToProjectMeta<LegalBasis, ProjectLegalBasis>(value, projectId);
        public static ProjectFinanciation ToFinanciation(Financiation value, int projectId) => ToProjectMeta<Financiation, ProjectFinanciation>(value, projectId);
        public static ProjectScope ToScope(Scope value, int projectId) => ToProjectMeta<Scope, ProjectScope>(value, projectId);
        public static PProjectKind ToProjectKind(ProjectKind value, int projectId) => ToProjectMeta<ProjectKind, PProjectKind>(value, projectId);
        public static DataCategory ToDataCategory(Category value, int dataRequestId) => ToDataRequestMeta<Category, DataCategory>(value, dataRequestId);
    }
}
