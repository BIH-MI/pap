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

using Microsoft.AspNetCore.Mvc.Filters;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Shared.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class ProjectFilterAttribute(ProjectManager projectManager) : ActionFilterAttribute
    {
        private readonly ProjectManager _projectManager = projectManager;
        public string? IdentyfierName { get; set; }

        public Project? GetProject(ActionExecutingContext filterContext)
        {
            Project? project = null;
            if (IdentyfierName != null && filterContext.ModelState.TryGetValue(IdentyfierName, out var modelState)
                && modelState.RawValue is string id && !string.IsNullOrEmpty(id))
            {
                project = _projectManager.Get(int.Parse(id));
                return project;
            }

            return project;
        }

        public async Task<IEnumerable<Domain.Models.PAP.User.Person>> GetCommitteeMembers(Project project)
        {
            return await _projectManager.GetCommitteeMembersAsync(project);
        }
    }
}