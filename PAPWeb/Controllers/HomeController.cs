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

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PAP.Domain.Models.Identity;
using PAP.Web.Models;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class HomeController(
        UserManager userManager, 
        SignInManager<ApplicationUser> _signInManager,
        ILogger<HomeController> logger) : BaseController<HomeController>(logger)
    {
        public async Task<IActionResult> Index()
        {
            Logger.LogInformation("Index called");

            return View(await Task.FromResult(0));
        }

        [HttpPost]
        public async Task<IActionResult> SetCulture(string culture, string returnUrl)
        {
            // persist chosen culture
            // the value will be read in next request by DbClaimsTransformation and set by RequestCultureMiddleware
            await userManager.SetLanguageAsync(User.Identity!.Name!, culture);

            var user = await userManager.GetUserAsync(User);

            await _signInManager.RefreshSignInAsync(user!);

            return LocalRedirect(returnUrl);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult Error()
        {
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var errorModel = new ErrorViewModel { Title = context!.Error.Message, Detail = context.Error.StackTrace!, RequestId = HttpContext.TraceIdentifier };

            Logger.LogError("RequestId: {RequestId}; Title: {Title}; Detail: {Detail}", errorModel.RequestId, errorModel.Title, errorModel.Detail);

            return View(errorModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult ErrorLocalDevelopment([FromServices] IWebHostEnvironment webHostEnvironment)
        {
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var errorModel = new ErrorViewModel { Title = context!.Error.Message, Detail = context.Error.StackTrace!, RequestId = HttpContext.TraceIdentifier };

            Logger.LogError("RequestId: {RequestId}; Title: {Title}; Detail: {Detail}", errorModel.RequestId, errorModel.Title, errorModel.Detail);

            return View(errorModel);
        }
    }
}