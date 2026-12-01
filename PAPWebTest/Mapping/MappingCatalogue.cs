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
using System.Text;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Models.ViewModels.User;
using PAPIntegration.Contracts;
using VoteViewModels = PAP.Web.Models.ViewModels.Committee;

namespace PAP.Web.Test.Mapping
{
    /// <summary>
    /// All mapping cases with their input variants. Each case produces one snapshot file with a section per variant.
    /// </summary>
    public static class MappingCatalogue
    {
        private static readonly (FillMode Mode, int Seed)[] Variants = [(FillMode.Full, 1), (FillMode.Full, 2), (FillMode.Full, 3), (FillMode.Sparse, 1)];

        public static IEnumerable<object[]> CaseNames => Cases.Keys.Order(StringComparer.Ordinal).Select(name => new object[] { name });

        public static readonly IReadOnlyDictionary<string, Func<IMappingUnderTest, string>> Cases = new Dictionary<string, Func<IMappingUnderTest, string>>
        {
            // Enums
            ["Enum.ToText"] = m => Run(AllEnums().Select(e => ($"{e.GetType().Name}.{e}", (Func<object?>)(() => m.EnumToText(e))))),
            ["Enum.ProjectStatusPair"] = m => Run(Enum.GetValues<ProjectStatus>().Select(e => (e.ToString(), (Func<object?>)(() => m.ProjectStatusToPair(e))))),
            ["Enum.VoteStatusPair"] = m => Run(Enum.GetValues<VoteStatus>().Select(e => (e.ToString(), (Func<object?>)(() => m.VoteStatusToPair(e))))),
            ["Enum.VoteStatusOptions"] = m => Run([("all", () => m.VoteStatusOptions())]),
            ["Meta.LegalBasis"] = m => Run(Enum.GetValues<LegalBasis>().Select(e => (e.ToString(), (Func<object?>)(() => m.ToProjectLegalBasis(e, 7))))),
            ["Meta.LegalBasisBack"] = m => Run(Enum.GetValues<LegalBasis>().Select(e => (e.ToString(), (Func<object?>)(() => m.FromProjectLegalBasis(new ProjectLegalBasis { MetaDate = e, ProjectId = 7 }))))),
            ["Meta.Financiation"] = m => Run(Enum.GetValues<Financiation>().Select(e => (e.ToString(), (Func<object?>)(() => m.ToProjectFinanciation(e, 7))))),
            ["Meta.FinanciationBack"] = m => Run(Enum.GetValues<Financiation>().Select(e => (e.ToString(), (Func<object?>)(() => m.FromProjectFinanciation(new ProjectFinanciation { MetaDate = e, ProjectId = 7 }))))),
            ["Meta.Scope"] = m => Run(Enum.GetValues<Scope>().Select(e => (e.ToString(), (Func<object?>)(() => m.ToProjectScope(e, 0))))),
            ["Meta.ScopeBack"] = m => Run(Enum.GetValues<Scope>().Select(e => (e.ToString(), (Func<object?>)(() => m.FromProjectScope(new ProjectScope { MetaDate = e, ProjectId = 7 }))))),
            ["Meta.ProjectKind"] = m => Run(Enum.GetValues<ProjectKind>().Select(e => (e.ToString(), (Func<object?>)(() => m.ToProjectKind(e, 7))))),
            ["Meta.ProjectKindBack"] = m => Run(Enum.GetValues<ProjectKind>().Select(e => (e.ToString(), (Func<object?>)(() => m.FromProjectKind(new PProjectKind { MetaDate = e, ProjectId = 7 }))))),
            ["Meta.DataCategory"] = m => Run(Enum.GetValues<Category>().Select(e => (e.ToString(), (Func<object?>)(() => m.ToDataCategory(e, 9))))),
            ["Meta.DataCategoryBack"] = m => Run(Enum.GetValues<Category>().Select(e => (e.ToString(), (Func<object?>)(() => m.FromDataCategory(new DataCategory { MetaDate = e, DataRequestId = 9 }))))),

            // Project
            ["Project.Attachment"] = m => Each<PAPFile>(m.ToAttachment),
            ["Project.File"] = m => Each<PAPFile>(m.ToFile),
            ["Project.Timeline"] = m => Each<ProjectTimeline>(m.ToTimeline),
            ["Project.ToEdit"] = m => Each<Project>(m.ToEditProject),
            ["Project.FromEdit"] = m => Each<EditProjectViewModel>(model => m.FromEditProject(model, 7),
                ("project id 0", () => m.FromEditProject(F<EditProjectViewModel>(FillMode.Full, 1), 0)),
                ("other centre", () =>
                {
                    var model = F<EditProjectViewModel>(FillMode.Full, 2);
                    model.CentrumsId = byte.MaxValue;
                    return m.FromEditProject(model, 7);
                })),
            ["Project.ToCreate"] = m => Each<Project>(m.ToCreateProject, ("new project", () => m.ToCreateProject(new Project()))),
            ["Project.FromCreate"] = m => Each<CreateProjectViewModel>(m.FromCreateProject,
                ("other centre", () =>
                {
                    var model = F<CreateProjectViewModel>(FillMode.Full, 2);
                    model.CentrumsId = byte.MaxValue;
                    return m.FromCreateProject(model);
                })),
            ["Project.Base"] = m => Each<Project>(m.ToBaseProject),
            ["Project.Attachments"] = m => Each<Project>(m.ToProjectAttachments),
            ["Project.InDepth"] = m => Each<Project>(m.ToInDepthProject),
            ["Project.Index"] = m => WithEmails(m.ToIndexProjects, ("draft of the current requester", () =>
            {
                var project = F<Project>(FillMode.Full, 3);
                project.Status = ProjectStatus.Draft;
                var first = project.Timeline.First();
                project.Timeline.Clear();
                project.Timeline.Add(first);
                return m.ToIndexProjects([project], project.Requester.Email);
            })),
            ["Project.AssignCoordinators"] = m => Each<Project>(m.ToAssignCoordinators),
            ["Project.Requester"] = m => Each<Project>(m.ToProjectRequester, ("service principal requester", () =>
            {
                var project = F<Project>(FillMode.Full, 2);
                project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
                return m.ToProjectRequester(project);
            })),
            ["Project.Details"] = m => Each<Project>(m.ToProjectDetails),

            // Material and data requests
            ["Material.DiseaseOptions"] = m => Run([
                ("full", () => m.DiseaseOptions(Many<Disease>().AsReadOnly())),
                ("duplicate names", () => m.DiseaseOptions(Duplicates<Disease>(d => { d.Name = "Same"; d.Description = "Same"; }).AsReadOnly()))]),
            ["Material.MaterialOptions"] = m => Run([
                ("full", () => m.MaterialOptions(Many<Material>())),
                ("duplicate names", () => m.MaterialOptions(Duplicates<Material>(x => x.Description = "Same")))]),
            ["Material.QuantityOptions"] = m => Run([
                ("full", () => m.QuantityOptions(Many<Quantity>())),
                ("duplicate names", () => m.QuantityOptions(Duplicates<Quantity>(x => x.Name = "Same")))]),
            ["Material.Request"] = m => Each<MaterialRequest>(m.ToMaterialRequest),
            ["Material.ListRequest"] = m => Each<MaterialListRequest>(m.ToMaterialListRequest),
            ["Material.ToCreateList"] = m => Run(Variants.Select(v => (Label(v), (Func<object?>)(() => m.ToCreateMaterialList(
                [F<MaterialRequest>(v.Mode, v.Seed), F<MaterialRequest>(v.Mode, v.Seed + 4)]))))),
            ["Material.FromCreateList"] = m => Each<CreateMateriaListViewModel>(m.FromCreateMaterialList, ("status as display name", () =>
            {
                var model = F<CreateMateriaListViewModel>(FillMode.Full, 3);
                model.Status = RequestStatus.Created.GetDisplayName();
                return m.FromCreateMaterialList(model);
            })),
            ["Data.ProjectRecord"] = m => Each<DataRequest>(m.ToProjectRecord, ("service principal with long description", () =>
            {
                var request = F<DataRequest>(FillMode.Full, 2);
                request.Project.Requester.PrincipalType = PrincipalType.ServicePrincipal;
                request.Project.Description = new string('x', 300);
                return m.ToProjectRecord(request);
            })),
            ["Data.Request"] = m => Each<DataRequest>(r => m.ToDataRequest(r, 9)),
            ["Data.FromRequest"] = m => Each<DataRequestViewModel>(model => m.FromDataRequest(model, 9),
                prepare: (model, seed) => model.Status = Pick<RequestStatus>(seed).ToString(),
                extras: [("status as display name", () =>
                {
                    var model = F<DataRequestViewModel>(FillMode.Full, 1);
                    model.Status = Pick<RequestStatus>(1).GetDisplayName();
                    return m.FromDataRequest(model, 9);
                }),
                // a new request: the form has no status yet
                ("no status", () =>
                {
                    var model = F<DataRequestViewModel>(FillMode.Full, 1);
                    model.Status = null!;
                    return m.FromDataRequest(model, 9);
                })]),
            ["Data.IndexRequest"] = m => Each<DataRequest>(m.ToIndexDataRequest),
            ["Data.ProjectTemplate"] = m => Each<DataRequest>(m.ToProjectTemplate),
            ["Material.IndexRequest"] = m => Each<MaterialRequest>(m.ToIndexMaterialRequest),
            ["Material.IndexListRequest"] = m => Each<MaterialListRequest>(m.ToIndexMaterialListRequest),
            ["Material.FromCreate"] = m => Each<CreateMaterialViewModel>(m.FromCreateMaterial),
            ["Material.FromCreateForm"] = m => Each<CreateMaterialFormViewModel>(m.FromCreateMaterialForm, ("other material", () =>
            {
                var model = F<CreateMaterialFormViewModel>(FillMode.Full, 1);
                model.SelectedMaterialID = int.MaxValue;
                return m.FromCreateMaterialForm(model);
            })),

            // Committee
            ["Committee.Comment"] = m => Each<CommitteeComment>(m.ToCommitteeComment),
            ["Committee.Member"] = m => Each<Person>(m.ToCommitteeMember),
            ["Committee.Base"] = m => Each<Project>(m.ToBaseCommittee),
            ["Committee.Index"] = m => WithEmails((projects, email) => m.ToIndexCommittees(projects, email), ("current committee member", () =>
            {
                var project = F<Project>(FillMode.Full, 3);
                project.Status = ProjectStatus.InCommittee;
                return m.ToIndexCommittees([project], project.CommitteeMembers.FirstOrDefault()?.Email ?? "no member");
            })),
            ["Committee.CreateComment"] = m => Each<Project>(m.ToCreateCommitteeComment),
            ["Committee.Details"] = m => Each<Project>(m.ToCommitteeDetails),
            ["Committee.Open"] = m => Each<Project>(m.ToOpenCommittee),
            ["Committee.Close"] = m => Each<Project>(m.ToCloseCommittee),
            ["Committee.Reminder"] = m => Each<Project>(m.ToReminderCommittee),
            ["Committee.Vote"] = m => Each<Vote>(m.ToVote),
            ["Committee.ToCreateVote"] = m => Each<Vote>(v => m.ToCreateVote(v), ("no vote", () => m.ToCreateVote(null))),
            ["Committee.FromCreateVote"] = m => Each<VoteViewModels.CreateVoteViewModel>(m.FromCreateVote,
                prepare: (model, seed) => model.Status = Pick<VoteStatus>(seed).ToString(),
                extras: [("nothing selected", () =>
                {
                    var model = F<VoteViewModels.CreateVoteViewModel>(FillMode.Full, 1);
                    model.Status = null!;
                    return m.FromCreateVote(model);
                })]),
            ["Committee.ReminderVote"] = m => Each<Vote>(m.ToReminderVote),

            // Users, roles, tenants, persons
            ["User.ToEdit"] = m => Each<ApplicationUser>(m.ToEditUser),
            ["User.FromEdit"] = m => Each<EditUserViewModel>(model => m.FromEditUser(model, ObjectFiller.CreateShallow<ApplicationUser>(5))),
            ["User.Details"] = m => Each<ApplicationUser>(m.ToUserDetails),
            ["User.List"] = m => Run(Variants.Select(v => (Label(v), (Func<object?>)(() => m.ToUsers(
                [F<ApplicationUser>(v.Mode, v.Seed), F<ApplicationUser>(v.Mode, v.Seed + 4)]))))),
            ["Role.ToView"] = m => Each<ApplicationRole>(m.ToRole),
            ["Role.ToEdit"] = m => Each<ApplicationRole>(m.ToEditRole),
            ["Role.FromEdit"] = m => Each<EditRoleViewModel>(model => m.FromEditRole(model, ObjectFiller.CreateShallow<ApplicationRole>(5))),
            ["Tenant.ToEdit"] = m => Each<ApplicationTenant>(m.ToEditTenant),
            ["Tenant.FromEdit"] = m => Each<EditTenantViewModel>(model => m.FromEditTenant(model, ObjectFiller.CreateShallow<ApplicationTenant>(5)),
                ("blank description", () =>
                {
                    var model = F<EditTenantViewModel>(FillMode.Full, 1);
                    model.Description = "   ";
                    return m.FromEditTenant(model, ObjectFiller.CreateShallow<ApplicationTenant>(5));
                })),
            ["Person.Options"] = m => Run([
                ("full", () => m.PersonOptions(Many<Person>())),
                ("duplicate ids", () => m.PersonOptions(Duplicates<Person>(p => p.ID = 4)))]),
            ["Person.ToUserDetails"] = m => Each<Person>(p => m.AddPersonToUserDetails(p, F<UserDetailsViewModel>(FillMode.Full, 5))),
            ["Person.ToEditUser"] = m => Each<Person>(p => m.AddPersonToEditUser(p, F<EditUserViewModel>(FillMode.Full, 5))),
            ["Person.FromEditUser"] = m => Each<EditUserViewModel>(model => m.FromEditUserToPerson(model, ObjectFiller.CreateShallow<Person>(5))),

            // FDPG staging import
            ["Staging.Project"] = m => Each<ProjectImportPayload>(m.FromProjectImport, ("html and enum lists", () =>
            {
                var payload = F<ProjectImportPayload>(FillMode.Full, 1);
                payload.Description = "<p>Text <script>alert(1)</script><b>bold</b></p>";
                payload.FinanciationOther = "<i>Other</i>";
                payload.Financiation = [Financiation.Other.ToString(), "unknown", Financiation.Other.ToString().ToLowerInvariant()];
                payload.ProjectKind = [ProjectKind.Other.ToString(), "unknown"];
                return m.FromProjectImport(payload);
            })),
            ["Staging.DataRequest"] = m => Each<DataRequestImportPayload>(m.FromDataRequestImport, ("html description", () =>
            {
                var payload = F<DataRequestImportPayload>(FillMode.Full, 1);
                payload.DataDescription = "<p>Data <img src=x onerror=alert(1)></p>";
                return m.FromDataRequestImport(payload);
            })),
        };

        private static string Run(IEnumerable<(string Label, Func<object?> Map)> variants) => SnapshotWriter.Run(variants);

        /// <summary>Maps the standard variants of <typeparamref name="TSource"/> plus the given special inputs.</summary>
        private static string Each<TSource>(Func<TSource, object?> map, params (string Label, Func<object?> Map)[] extras)
            => Each(map, null, extras);

        /// <summary>As above; <paramref name="prepare"/> turns generated values into realistic ones (e.g. valid status names).</summary>
        private static string Each<TSource>(Func<TSource, object?> map, Action<TSource, int>? prepare, params (string Label, Func<object?> Map)[] extras)
            => Run(Variants.Select(v => (Label(v), (Func<object?>)(() =>
            {
                var source = F<TSource>(v.Mode, v.Seed);
                prepare?.Invoke(source, v.Seed);
                return map(source);
            }))).Concat(extras));

        private static TEnum Pick<TEnum>(int seed) where TEnum : struct, Enum
        {
            var values = Enum.GetValues<TEnum>();
            return values[seed % values.Length];
        }

        /// <summary>Project lists for different current users: the requester, a coordinator or committee member, and an outsider.</summary>
        private static string WithEmails(Func<List<Project>, string, object?> map, params (string Label, Func<object?> Map)[] extras)
        {
            var variants = new List<(string, Func<object?>)>();
            foreach (var seed in new[] { 1, 2 })
            {
                foreach (var email in new[] { $"Email_{seed}", $"Email_{seed * 10 + 1}", "other@example.test" })
                    variants.Add(($"seed {seed}, user {email}", () => map([F<Project>(FillMode.Full, seed), F<Project>(FillMode.Full, seed + 4)], email)));
            }
            variants.Add(("sparse project", () => map([F<Project>(FillMode.Sparse, 1)], "Email_1")));
            variants.AddRange(extras);
            return Run(variants);
        }

        private static string Label((FillMode Mode, int Seed) variant) => $"{variant.Mode} {variant.Seed}";

        private static T F<T>(FillMode mode, int seed) => ObjectFiller.Create<T>(mode, seed);

        private static List<T> Many<T>() => [F<T>(FillMode.Full, 1), F<T>(FillMode.Full, 2), F<T>(FillMode.Full, 3)];

        private static List<T> Duplicates<T>(Action<T> makeEqual)
        {
            var items = Many<T>();
            items.ForEach(makeEqual);
            return items;
        }

        private static IEnumerable<Enum> AllEnums()
            => typeof(ProjectStatus).Assembly.GetTypes()
                .Where(t => t.IsEnum && t.IsPublic && t.Namespace?.StartsWith("PAP.Domain.Models", StringComparison.Ordinal) == true)
                .OrderBy(t => t.FullName, StringComparer.Ordinal)
                .SelectMany(t => Enum.GetValues(t).Cast<Enum>());
    }
}
