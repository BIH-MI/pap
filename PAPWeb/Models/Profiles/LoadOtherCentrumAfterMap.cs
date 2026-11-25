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
using Microsoft.Extensions.Localization;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Request;
using PAP.Resources;
using PAP.Web.Models.ViewModels.Project;

namespace PAP.Web.Models.Profiles
{
    public class LoadOtherCentrumAfterMapCreate() : IMappingAction<CreateProjectViewModel, Project>
    {
        public void Process(CreateProjectViewModel source, Project destination, ResolutionContext context)
        {
            if (source.CentrumsId == byte.MaxValue)
            {
                destination.CentrumId = null;
            }
            else
            {
                destination.CentrumOther = null;
            }

            if (!source.LegalBasis.Contains(LegalBasis.Other))
            {
                destination.LegalBasisOther = null;
            }

            if (!source.Financiation.Contains(Financiation.Other))
            {
                destination.FinanciationOther = null;
            }

            if (!source.Scope.Contains(Scope.Other))
            {
                destination.ScopeOther = null;
            }

            if (!source.ProjectKind.Contains(ProjectKind.Other))
            {
                destination.ProjectKindOther = null;
            }
        }
    }

    public class LoadOtherCentrumAfterMapCreateModel(IStringLocalizer<Resource> localizer) : IMappingAction<Project, CreateProjectViewModel>
    {
        private readonly IStringLocalizer<Resource> _localizer = localizer;

        public void Process(Project source, CreateProjectViewModel destination, ResolutionContext context)
        {
            destination.CentrumsList.Add(new Centrum() { ID = byte.MaxValue, Name = _localizer["CentrumOther"] });
        }
    }

    public class LoadOtherCentrumAfterMapEdit(IStringLocalizer<Resource> localizer) : IMappingAction<EditProjectViewModel, Project>
    {
        private readonly IStringLocalizer<Resource> _localizer = localizer;

        public void Process(EditProjectViewModel source, Project destination, ResolutionContext context)
        {
            if (source.CentrumsId == byte.MaxValue)
            {
                destination.CentrumId = null;
            }
            else
            {
                destination.CentrumOther = null;
            }

            if (!source.LegalBasis.Contains(LegalBasis.Other))
            {
                destination.LegalBasisOther = null;
            }

            if (!source.Financiation.Contains(Financiation.Other))
            {
                destination.FinanciationOther = null;
            }

            if (!source.Scope.Contains(Scope.Other))
            {
                destination.ScopeOther = null;
            }

            if (!source.ProjectKind.Contains(ProjectKind.Other))
            {
                destination.ProjectKindOther = null;
            }
        }
    }

    public class LoadOtherCentrumAfterMapEditModel(IStringLocalizer<Resource> localizer) : IMappingAction<Project, EditProjectViewModel>
    {
        private readonly IStringLocalizer<Resource> _localizer = localizer;

        public void Process(Project source, EditProjectViewModel destination, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.CentrumOther))
            {
                destination.CentrumsId = byte.MaxValue;
            }

            destination.CentrumsList.Add(new Centrum() { ID = byte.MaxValue, Name = _localizer["CentrumOther"] });
        }
    }
}