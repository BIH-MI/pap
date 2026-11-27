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

using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Html;
using PAPIntegration.Contracts;
using Riok.Mapperly.Abstractions;

namespace PAP.Web.Models.Mappers
{
    /// <summary>
    /// Projects and data requests imported through the staging interface (FDPG). The import always starts as a draft
    /// of the requester; HTML in texts is sanitized before it is stored.
    /// </summary>
    [Mapper]
    public static partial class StagingImportMapper
    {
        // the sanitizer is stateless and thread-safe
        private static readonly ImportedHtmlSanitizer HtmlSanitizer = new();

        public static Project ToProject(ProjectImportPayload payload)
        {
            var project = MapProject(payload);
            foreach (var value in ParseAll<Financiation>(payload.Financiation))
                project.Financiation.Add(new ProjectFinanciation { MetaDate = value });
            foreach (var value in ParseAll<ProjectKind>(payload.ProjectKind))
                project.ProjectKind.Add(new PProjectKind { MetaDate = value });
            return project;
        }

        [MapProperty(nameof(ProjectImportPayload.Description), nameof(Project.Description), Use = nameof(SanitizeHtml))]
        [MapProperty(nameof(ProjectImportPayload.FinanciationOther), nameof(Project.FinanciationOther), Use = nameof(StripHtml))]
        [MapProperty(nameof(ProjectImportPayload.DateCreatedUtc), nameof(Project.DateCreated), Use = nameof(CreatedOrNow))]
        [MapValue(nameof(Project.Status), ProjectStatus.Draft)]
        [MapValue(nameof(Project.RequesterIsPI), true)]
        [MapperIgnoreSource(nameof(ProjectImportPayload.Status))]
        [MapperIgnoreSource(nameof(ProjectImportPayload.Financiation))]
        [MapperIgnoreSource(nameof(ProjectImportPayload.ProjectKind))]
        [MapperIgnoreTarget(nameof(Project.ID))]
        [MapperIgnoreTarget(nameof(Project.PublicID))]
        [MapperIgnoreTarget(nameof(Project.Position))]
        [MapperIgnoreTarget(nameof(Project.Financiation))]
        [MapperIgnoreTarget(nameof(Project.ProjectKind))]
        [MapperIgnoreTarget(nameof(Project.Requester))]
        [MapperIgnoreTarget(nameof(Project.Tenant))]
        [MapperIgnoreTarget(nameof(Project.Files))]
        [MapperIgnoreTarget(nameof(Project.DataRequests))]
        [MapperIgnoreTarget(nameof(Project.Timeline))]
        [MapperIgnoreTarget(nameof(Project.StudyCode))]
        [MapperIgnoreTarget(nameof(Project.CentrumId))]
        [MapperIgnoreTarget(nameof(Project.Centrum))]
        [MapperIgnoreTarget(nameof(Project.LegalBasisOther))]
        [MapperIgnoreTarget(nameof(Project.ScopeOther))]
        [MapperIgnoreTarget(nameof(Project.ContributingInstitution))]
        [MapperIgnoreTarget(nameof(Project.Superior))]
        [MapperIgnoreTarget(nameof(Project.SuperiorEmail))]
        [MapperIgnoreTarget(nameof(Project.ResearchPartner))]
        [MapperIgnoreTarget(nameof(Project.ConsentDetails))]
        [MapperIgnoreTarget(nameof(Project.InternalComment))]
        [MapperIgnoreTarget(nameof(Project.VoteDeadline))]
        [MapperIgnoreTarget(nameof(Project.Coordinators))]
        [MapperIgnoreTarget(nameof(Project.CommitteeMembers))]
        [MapperIgnoreTarget(nameof(Project.MaterialRequests))]
        [MapperIgnoreTarget(nameof(Project.MaterialListRequests))]
        [MapperIgnoreTarget(nameof(Project.Votes))]
        [MapperIgnoreTarget(nameof(Project.PersonLabels))]
        [MapperIgnoreTarget(nameof(Project.LastReminder))]
        [MapperIgnoreTarget(nameof(Project.CommitteeComments))]
        [MapperIgnoreTarget(nameof(Project.LegalBasis))]
        [MapperIgnoreTarget(nameof(Project.Scope))]
        [MapperIgnoreTarget(nameof(Project.PrimaryCoordinator))]
        [MapperIgnoreTarget(nameof(Project.SecondaryCoordinator))]
        private static partial Project MapProject(ProjectImportPayload payload);

        [MapProperty(nameof(DataRequestImportPayload.DataDescription), nameof(DataRequest.DataDescription), Use = nameof(SanitizeRequiredHtml))]
        [MapProperty(nameof(DataRequestImportPayload.DateCreatedUtc), nameof(DataRequest.DateCreated), Use = nameof(CreatedOrNow))]
        [MapValue(nameof(DataRequest.DataProtection), DataProtection.InVote)]
        [MapValue(nameof(DataRequest.Status), RequestStatus.Requested)]
        [MapperIgnoreSource(nameof(DataRequestImportPayload.DataProtection))]
        [MapperIgnoreSource(nameof(DataRequestImportPayload.Status))]
        [MapperIgnoreTarget(nameof(DataRequest.ID))]
        [MapperIgnoreTarget(nameof(DataRequest.Project))]
        [MapperIgnoreTarget(nameof(DataRequest.Pseudonymization))]
        [MapperIgnoreTarget(nameof(DataRequest.HpcRequired))]
        [MapperIgnoreTarget(nameof(DataRequest.DataCategory))]
        [MapperIgnoreTarget(nameof(DataRequest.Comment))]
        public static partial DataRequest ToDataRequest(DataRequestImportPayload payload);

        /// <summary>Interface texts may contain HTML (FDPG). It is stored only after sanitizing with the allowlist; plain text stays unchanged.</summary>
        [UserMapping(Default = false)]
        private static string? SanitizeHtml(string? text)
            => HtmlSanitizer.ContainsHtml(text) ? HtmlSanitizer.Sanitize(text) : text;

        /// <summary>
        /// <see cref="SanitizeHtml"/> for a target declared non-nullable: a missing text is passed on as null, as
        /// before, instead of throwing during the mapping.
        /// </summary>
        [UserMapping(Default = false)]
        private static string SanitizeRequiredHtml(string? text) => SanitizeHtml(text)!;

        /// <summary>Removes HTML tags from interface texts that are shown as single values.</summary>
        [UserMapping(Default = false)]
        private static string? StripHtml(string? text)
            => HtmlSanitizer.ContainsHtml(text) ? HtmlSanitizer.ToPlainText(text) : text;

        [UserMapping(Default = false)]
        private static DateTimeOffset CreatedOrNow(DateTimeOffset? created) => created ?? DateTimeOffset.UtcNow;

        /// <summary>Enum values by name (case-insensitive); unknown values are skipped.</summary>
        private static IEnumerable<TEnum> ParseAll<TEnum>(IEnumerable<string>? values) where TEnum : struct, Enum
            => (values ?? []).Select(v => (Ok: Enum.TryParse<TEnum>(v, true, out var parsed), Value: parsed))
                .Where(p => p.Ok).Select(p => p.Value);
    }
}
