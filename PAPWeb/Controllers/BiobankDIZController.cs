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
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Tenant;

namespace PAP.Web.Controllers
{
    // module biobankdiz
    public class BiobankDIZController(ILogger<BiobankDIZController> logger) : BaseController<BiobankDIZController>(logger)
    {
        // GET: BiobankDIZController/Create
        [TypeFilter<ProjectFoundFilter>(Arguments = new object[] { "id" })]
        [TypeFilter<ProjectOwnerFilter>(Arguments = new object[] { "id" })]
        [Permission(PAPPermissions.CreateRequests, Tenants = [TenantManager.TENANT_BIODIZ])]
        public ActionResult Create(int id)
        {
            Logger.LogInformation("Redirect to Biobank create page.");

            // go to biobank page first
            return RedirectToAction("Create", TenantManager.TENANT_BIOBANK, new { id });
        }

        // GET: BiobankDIZController/Edit/5
        [TypeFilter<ProjectFoundFilter>(Arguments = new object[] { "id" })]
        [TypeFilter<AssignedCoordinatorFilter>(Arguments = new object[] { "id" })]
        [Permission(PAPPermissions.CreateAbstractions, Tenants = [TenantManager.TENANT_BIODIZ])]
        public ActionResult CreateAbstraction(int id)
        {
            Logger.LogInformation("Redirect to Biobank createAbstraction page.");

            // go to biobank abstraction page first
            return RedirectToAction("CreateAbstraction", TenantManager.TENANT_BIOBANK, new { id });
        }
    }
}