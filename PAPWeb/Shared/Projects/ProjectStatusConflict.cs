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

using System.Globalization;
using Microsoft.Extensions.Localization;
using PAP.Resources;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Project;

namespace PAP.Web.Shared.Projects
{
    public static class ProjectStatusConflict
    {
        public static bool IsStale(SetProjectStatusViewModel expected, ProjectStatus current, int timelineId) =>
            (expected.ExpectedStatus.HasValue && expected.ExpectedStatus != current)
            || (expected.ExpectedTimelineId.HasValue && expected.ExpectedTimelineId != timelineId);

        public static string Describe(ProjectStatus current, ProjectTimeline? lastChange, IStringLocalizer<Resource> localizer)
        {
            var name = lastChange?.Person?.FullName;
            if (string.IsNullOrWhiteSpace(name))
                name = lastChange?.Person?.Email;
            // Do not attribute a change when the timeline does not match the actual status.
            if (lastChange is null || lastChange.Status != current || string.IsNullOrWhiteSpace(name))
                return localizer["StatusChangeConflictUnknownActor", current.GetDisplayName()];

            var time = lastChange.CreationDate.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);
            return localizer["StatusChangeConflict", name, time, current.GetDisplayName()];
        }

        public static string NotAllowed(ProjectStatus current, IStringLocalizer<Resource> localizer) =>
            localizer["StatusChangeNotAllowed", current.GetDisplayName()];
    }
}
