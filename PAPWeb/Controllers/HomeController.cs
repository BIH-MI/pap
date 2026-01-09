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
using Microsoft.AspNetCore.Mvc;
using PAP.Web.Models;
using PAP.Web.Services.EmailService;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.User;

namespace PAP.Web.Controllers
{
    public class HomeController(UserManager userManager) : BaseController<HomeController>
    {
        public async Task<IActionResult> Index(
            [FromServices] PermissionManager permissionManager,
            [FromServices] RoleManager roleManager,
            [FromServices] IEmailService emailService
            )
        {
            Logger.LogInformation("Index called");

            //Assembly asm = Assembly.GetExecutingAssembly();

            //var t = asm.GetTypes()
            //        .Where(type => typeof(Controller).IsAssignableFrom(type))
            //        .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
            //        .Where(m => m.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), true).Length == 0)
            //        .Select(x => new { c = x.DeclaringType!.Name, a = x.Name, att = (x.GetCustomAttributes().FirstOrDefault(a => a.GetType() == typeof(PermissionAttribute))) is PermissionAttribute m ? m  :null })
            //        .Where(a => a.att != null)
            //        ;
            //var permissionlist = t.Select(s => string.Join(separator: ";", [s.c, s.a, s.att]));
            //await System.IO.File.WriteAllLinesAsync(@"C:\Users\domhardm\Downloads\permissions.csv", permissionlist);


            //var controlleractionlist = asm.GetTypes()
            //        .Where(type => typeof(Controller).IsAssignableFrom(type))
            //        .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public))
            //        .Where(m => m.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), true).Length == 0)
            //        .Select(x => new { Controller = x.DeclaringType!.Name, Action = x.Name, ReturnType = x.ReturnType.Name, Attributes = string.Join(",", x.GetCustomAttributes().Select(a => a.GetType().Name.Replace("Attribute", ""))) })
            //        .OrderBy(x => x.Controller).ThenBy(x => x.Action).ToList();

            //var newlist = controlleractionlist.Select(s => string.Join(";", [s.Controller, s.Action, s.ReturnType, string.Join(";", s.Attributes.Split(","))])).ToList();
            //await System.IO.File.WriteAllLinesAsync(@"C:\Users\domhardm\Downloads\c.csv", newlist);

            //var roles = roleManager.Roles.ToList();
            //var allPermissions = permissionManager.GetPermissions();
            //var list = new List<string>
            //{
            //    "role;" + string.Join(";", allPermissions) // header
            //};

            //foreach (var role in roles)
            //{
            //    List<string> temp = [];

            //    temp.Add(role.Name!);
            //    var rolePerm = await permissionManager.GetPermissionsAsync(role);

            //    foreach (var perm in allPermissions)
            //    {
            //        if (rolePerm.Contains(perm))
            //        {
            //            temp.Add("x");
            //        } else
            //        {
            //            temp.Add("");
            //        }
            //    }
            //    list.Add(string.Join(";", temp));
            //}
            //await System.IO.File.WriteAllLinesAsync(@"C:\Users\domhardm\Downloads\rolepermissions.csv", list, encoding: System.Text.Encoding.UTF8);

            return View(await Task.FromResult(0));
        }

        [HttpPost]
        public async Task<IActionResult> SetCulture(string culture, string returnUrl)
        {
            // persist chosen culture
            // the value will be read in next request by DbClaimsTransformation and set by RequestCultureMiddleware
            await userManager.SetLanguageAsync(User.Identity!.Name!, culture);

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