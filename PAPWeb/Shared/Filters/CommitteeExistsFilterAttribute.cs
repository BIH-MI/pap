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

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Shared.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class CommitteeExistsFilterAttribute : ProjectFilterAttribute
    {
        public CommitteeExistsFilterAttribute(ProjectManager projectManager, string identifier) : base(projectManager)
        {
            IdentyfierName = identifier;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var project = GetProject(context);

            if (context.Controller is Controller controller)
            {
                if (project == null)
                {
                    controller.AddNotification(Resource.MessageProjectNotFound, NotificationType.Info);

                    context.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Committee", action = "Index" })
                    );

                    return; // interrupt pipeline if projet wasn't found
                }

                // the committee of a project without coordination is not available
                if (!project.HasCoordinator)
                {
                    controller.AddNotification(Resource.MessageNoCoordinatorAssigned, NotificationType.Warning);

                    context.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Committee", action = "Index" })
                    );

                    return;
                }

                // members of an active committee round
                var members = await GetCommitteeMembers(project);

                if (!members.Any())
                {
                    var hasVotes = project.Votes?.Count != 0;

                    if (!hasVotes)
                    {
                        controller.AddNotification(Resource.MessageNoVoteExists, NotificationType.Warning);

                        context.Result = new RedirectToRouteResult(
                            new RouteValueDictionary(new { controller = "Committee", action = "Index" })
                        );

                        return; // interrupt pipeline here
                    }
                }
            }

            await base.OnActionExecutionAsync(context, next);
        }
    }
}
