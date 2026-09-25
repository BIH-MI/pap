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
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Services.ExternalDataService;

namespace PAP.Web.Components
{
    public class ProjectExternalCardsViewComponent(ProjectExternalCardService cards) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(int projectId)
        {
            var models = new List<ExternalProjectCardViewModel>();
            foreach (var target in Enum.GetValues<ProjectTransferTarget>())
            {
                var card = await cards.GetAsync(projectId, target, HttpContext.User);
                if (card is not null)
                    models.Add(card);
            }
            return View(models);
        }
    }
}
