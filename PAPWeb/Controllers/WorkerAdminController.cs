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

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PAP.Resources;
using PAP.Web.Extensions;
using PAP.Web.Services.Worker;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Common;

namespace PAP.Web.Controllers
{
    /// <summary>
    /// Status and control of the PAPWorker (V18): system administrators with the operations permissions only.
    /// The worker itself accepts the calls only from PAPWeb (mutual TLS).
    /// </summary>
    [Authorize(Policy = SystemAdminRequirement.PolicyName)]
    public class WorkerAdminController(
        IWorkerAdminClient worker,
        IStringLocalizer<Resource> localizer,
        ILogger<WorkerAdminController> logger) : BaseController<WorkerAdminController>(logger)
    {
        // GET: WorkerAdmin
        [HttpGet]
        [Permission(LegacyPermissions.ViewOperations)]
        public async Task<IActionResult> Index()
        {
            ViewData["IsConfigured"] = worker.IsConfigured;
            return View(await worker.GetStatusAsync(HttpContext.RequestAborted));
        }

        // POST: WorkerAdmin/Pause
        [HttpPost]
        [Permission(LegacyPermissions.ControlOperations)]
        public async Task<IActionResult> Pause() =>
            await ControlAsync("pause", worker.PauseAsync, "WorkerPaused");

        // POST: WorkerAdmin/Resume
        [HttpPost]
        [Permission(LegacyPermissions.ControlOperations)]
        public async Task<IActionResult> Resume() =>
            await ControlAsync("resume", worker.ResumeAsync, "WorkerResumed");

        private async Task<IActionResult> ControlAsync(string action, Func<CancellationToken, Task<bool>> call, string successMessage)
        {
            var success = await call(HttpContext.RequestAborted);

            // audit: who controlled the worker
            Logger.LogInformation("Worker {Action} requested by user {UserId}: {Result}",
                action, User.FindFirstValue(ClaimTypes.NameIdentifier), success ? "done" : "failed");

            this.AddNotification(localizer[success ? successMessage : "WorkerActionFailed"],
                success ? NotificationType.Success : NotificationType.Warning);
            return RedirectToAction(nameof(Index));
        }
    }
}
