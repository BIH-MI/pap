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
using PAP.Domain.Models.PAP.User;
using PAP.Web.Extensions;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.RedCap;
using PAP.Web.Shared.Projects;

namespace PAP.Web.Models.Mappers
{
    /// <summary>
    /// Transfers an approved data request to the downstream systems: the REDCap project record and the GitLab project
    /// template. Both identify the project by its hashed id.
    /// </summary>
    /// <remarks>The methods are virtual so that tests of the transfer can replace the records.</remarks>
    public class DataRequestExportMapper(IntHasher hasher)
    {
        public const string NoOrganisation = "Keine Einrichtung angegeben";

        public virtual ProjectRecord ToProjectRecord(DataRequest src)
        {
            var external = src.Project.Requester.PrincipalType == PrincipalType.ServicePrincipal;
            var desc = string.IsNullOrWhiteSpace(src.Project.Description)
                || (external && src.Project.Description.Trim() == "Siehe Anlage Projektantrag")
                ? string.Empty : src.Project.Description;
            var primaryCoordinator = src.Project.PrimaryCoordinator;
            var secondaryCoordinator = src.Project.SecondaryCoordinator;
            var hasExternalPi = !string.IsNullOrWhiteSpace(src.Project.Superior)
                && !string.IsNullOrWhiteSpace(src.Project.SuperiorEmail);

            return new ProjectRecord
            {
                record_id = hasher.HashInt(src.Project.ID),

                title = src.Project.Name[..Math.Min(src.Project.Name.Length, 255)],
                akronym = src.Project.PetName!,
                short_desc = desc.Length > 255 ? "Siehe Beschreibung!"
                    : desc.Length > 0 ? desc
                    : src.Project.DescriptionFiles.Any() || src.Project.ProposalPdfFile is not null ? "Siehe beigefügte Projektbeschreibung." : string.Empty,
                desc = desc.Length <= 255 ? "" : desc,

                contact_pi_email = external ? (hasExternalPi ? src.Project.SuperiorEmail! : primaryCoordinator?.Email ?? "")
                    : src.Project.RequesterIsPI ? src.Project.Requester.Email : src.Project.SuperiorEmail ?? "",
                contact_pi = external ? (hasExternalPi ? src.Project.Superior! : primaryCoordinator?.FullName ?? "")
                    : src.Project.RequesterIsPI ? src.Project.Requester.FullName : src.Project.Superior ?? "",
                org_other = OrgOther(src.Project),
                contact_email = external ? primaryCoordinator?.Email ?? "" : src.Project.Requester.Email,
                contact = external ? primaryCoordinator?.FullName ?? "" : src.Project.Requester.FullName,
                contact2_email = external ? secondaryCoordinator?.Email ?? "" : "",
                contact2 = external ? secondaryCoordinator?.FullName ?? "" : "",

                // data protection and ethics
                legal_basis_other = string.IsNullOrEmpty(src.Project.LegalBasisOther)
                    ? DisplayNames(src.Project.LegalBasis.Select(l => l.MetaDate))
                    : src.Project.LegalBasisOther,

                ethics_clearance = src.Project.EthicsCommitteeLater || src.Project.EthicsFiles.Any() ? "yes" : "no",

                privacy_clearance = src.DataProtection switch
                {
                    DataProtection.NotApplicable => "no",
                    DataProtection.InVote => "unconfirmed",
                    DataProtection.PositiveVote => "yes",
                    _ => "unknown"
                },
                privacy_clearance_cto_code = src.CTONo ?? "",
                privacy_clearance_no_need = Convert.ToInt32(src.DataProtection) == 0
                    ? "Nicht benötigt"
                    : "",

                pseudo_type = src.Pseudonymization switch
                {
                    Pseudonymization.PseudonymsDefined => "1",
                    Pseudonymization.PSeudonymsCreate => "2",
                    _ => "0"
                },
                pseudo_no_need = src.Pseudonymization switch
                {
                    Pseudonymization.AnonymousData => "AnonymousData",
                    Pseudonymization.SyntheticData => "SyntheticData",
                    Pseudonymization.PSeudonymsCreate => string.Empty,
                    Pseudonymization.PseudonymsDefined => string.Empty,
                    _ => "no pseudonyms"
                },

                // financiation, scope, kind
                financing_other = string.IsNullOrEmpty(src.Project.FinanciationOther)
                    ? DisplayNames(src.Project.Financiation.Select(l => l.MetaDate))
                    : src.Project.FinanciationOther,

                scope_other = string.IsNullOrEmpty(src.Project.ScopeOther)
                    ? DisplayNames(src.Project.Scope.Select(l => l.MetaDate))
                    : src.Project.ScopeOther,

                type_other = string.IsNullOrEmpty(src.Project.ProjectKindOther)
                    ? DisplayNames(src.Project.ProjectKind.Select(l => l.MetaDate))
                    : src.Project.ProjectKindOther,

                // data categories and HPC
                data_categories_other = DisplayNames(src.DataCategory.Select(l => l.MetaDate))
                    + "\nDatenbeschreibung:\n" + src.DataDescription,
                hpc_needed = src.HpcRequired ? "1" : "0"
            };
        }

        public virtual ProjectTemplate ToProjectTemplate(DataRequest src) => new()
        {
            RecordId = hasher.HashInt(src.Project.ID),
            Title = src.Project.Name,
            Akronym = src.Project.PetName!,
            ShortDesc = src.Project.Description!,
            HdpInvolvement = DisplayNames(src.Project.ProjectKind.Select(p => p.MetaDate)),
            PseudoType = src.Pseudonymization is { } pseudonymization ? EnumText.Of(pseudonymization) : null!,
            HpcNeeded = src.HpcRequired.ToString(),
            Contact1 = new ContactInfo
            {
                Name = src.Project.Superior ?? "",
                Email = src.Project.SuperiorEmail ?? "",
                AD = ""
            },
            Contact2 = new ContactInfo
            {
                Name = src.Project.Requester.FullName,
                Email = src.Project.Requester.Email,
                AD = ""
            },
            LegalBasis = DisplayNames(src.Project.LegalBasis.Select(l => l.MetaDate)),
            EthicsClearance = src.Project.EthicsCommitteeLater.ToString(),
            PrivacyClearance = src.DataProtection.HasValue ? src.DataProtection.Value.GetDisplayName() : "",
            PrivacyClearanceCtoCode = src.CTONo!,
            Tbc = src.DataDescription,
            DataCategories = DisplayNames(src.DataCategory.Select(d => d.MetaDate)),
        };

        /// <summary>
        /// Text for "other organisation" (org is always "other"): the centre, else the free text, else
        /// <see cref="NoOrganisation"/>, because REDCap requires a value.
        /// </summary>
        public static string OrgOther(Project project)
        {
            var name = project.Centrum?.Name ?? project.CentrumOther;
            return string.IsNullOrWhiteSpace(name) ? NoOrganisation : name;
        }

        private static string DisplayNames<TEnum>(IEnumerable<TEnum> values) where TEnum : struct, Enum
            => string.Join(", ", values.Select(v => v.GetDisplayName()));
    }
}
