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

namespace PAP.Web.Models.ViewModels.Shared
{
    /// <summary>
    /// Button and dialog that show a text with HTML from an interface (FDPG) formatted; see _FormattedTextDialog.
    /// </summary>
    /// <param name="Id">Unique element id of the dialog on the page.</param>
    /// <param name="Title">Dialog title, usually the field name.</param>
    /// <param name="Text">The stored text; the dialog is rendered only if it contains HTML.</param>
    /// <param name="Field">Analytics name of the field (<c>project_description</c>, <c>data_description</c>).</param>
    /// <param name="ProjectId">Project of the text; sent to Umami only as <c>project_id_hash</c>.</param>
    public sealed record FormattedTextDialogViewModel(string Id, string Title, string? Text, string Field, int ProjectId);
}
