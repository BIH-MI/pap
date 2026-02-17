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

        public Project? GetProject(ActionExecutingContext context)
        {
            if (string.IsNullOrWhiteSpace(IdentyfierName))
                return null;

            if (context.ActionArguments.TryGetValue(IdentyfierName, out var arg))
            {
                if (TryToInt(arg, out var id))
                    return _projectManager.Get(id);
            }

            if (context.RouteData.Values.TryGetValue(IdentyfierName, out var routeValue))
            {
                if (TryToInt(routeValue, out var id))
                    return _projectManager.Get(id);
            }

            var q = context.HttpContext.Request.Query[IdentyfierName];
            if (!string.IsNullOrEmpty(q) && int.TryParse(q.ToString(), out var qid))
                return _projectManager.Get(qid);

            if (context.ModelState.TryGetValue(IdentyfierName, out var modelState))
            {
                if (TryToInt(modelState.RawValue, out var mid))
                    return _projectManager.Get(mid);
            }

            return null;
        }

        private static bool TryToInt(object? value, out int id)
        {
            id = default;
            if (value is null) return false;

            if (value is int i) { id = i; return true; }
            if (value is long l && l is >= int.MinValue and <= int.MaxValue) { id = (int)l; return true; }

            if (value is string s)
                return int.TryParse(s, out id);

            if (value is string[] arr && arr.Length > 0)
                return int.TryParse(arr[0], out id);

            return int.TryParse(value.ToString(), out id);
        }

        public async Task<IEnumerable<Domain.Models.PAP.User.Person>> GetCommitteeMembers(Project project)
        {
            return await _projectManager.GetCommitteeMembersAsync(project);
        }
    }
}