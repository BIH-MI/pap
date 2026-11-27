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

using AutoMapper;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Extensions;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.Profiles;
using PAP.Web.Models.RedCap;
using PAP.Web.Models.ViewModels.Committee;
using PAP.Web.Models.ViewModels.File;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Models.ViewModels.User;
using PAPIntegration.Contracts;

namespace PAP.Web.Test.Mapping
{
    /// <summary>Reference implementation: the AutoMapper calls exactly as made by the controllers and services.</summary>
    public class AutoMapperUnderTest(IMapper mapper) : IMappingUnderTest
    {
        // Enums
        public virtual string EnumToText(Enum value) => mapper.Map<string>(value);
        public virtual KeyValuePair<string, string> ProjectStatusToPair(ProjectStatus status) => mapper.Map<KeyValuePair<string, string>>(status);
        public virtual IDictionary<string, string> VoteStatusOptions() => mapper.Map<IDictionary<string, string>>(Enum.GetValues(typeof(VoteStatus)));
        public virtual ProjectLegalBasis ToProjectLegalBasis(LegalBasis value, int projectId) => mapper.Map<ProjectLegalBasis>(value, o => o.SetProjectId(projectId));
        public virtual LegalBasis FromProjectLegalBasis(ProjectLegalBasis value) => mapper.Map<LegalBasis>(value);
        public virtual ProjectFinanciation ToProjectFinanciation(Financiation value, int projectId) => mapper.Map<ProjectFinanciation>(value, o => o.SetProjectId(projectId));
        public virtual Financiation FromProjectFinanciation(ProjectFinanciation value) => mapper.Map<Financiation>(value);
        public virtual ProjectScope ToProjectScope(Scope value, int projectId) => mapper.Map<ProjectScope>(value, o => o.SetProjectId(projectId));
        public virtual Scope FromProjectScope(ProjectScope value) => mapper.Map<Scope>(value);
        public virtual PProjectKind ToProjectKind(ProjectKind value, int projectId) => mapper.Map<PProjectKind>(value, o => o.SetProjectId(projectId));
        public virtual ProjectKind FromProjectKind(PProjectKind value) => mapper.Map<ProjectKind>(value);
        public virtual DataCategory ToDataCategory(Category value, int requestId) => mapper.Map<DataCategory>(value, o => o.SetRequestId(requestId));
        public virtual Category FromDataCategory(DataCategory value) => mapper.Map<Category>(value);

        // Project
        public virtual AttachmentViewModel ToAttachment(PAPFile file) => mapper.Map<AttachmentViewModel>(file);
        public virtual FileViewModel ToFile(PAPFile file) => mapper.Map<FileViewModel>(file);
        public virtual ProjectTimelineViewModel ToTimeline(ProjectTimeline timeline) => mapper.Map<ProjectTimelineViewModel>(timeline);
        public virtual EditProjectViewModel ToEditProject(Project project) => mapper.Map<EditProjectViewModel>(project);
        public virtual Project FromEditProject(EditProjectViewModel model, int projectId) => mapper.Map<Project>(model, o => o.SetProjectId(projectId));
        public virtual CreateProjectViewModel ToCreateProject(Project project) => mapper.Map<CreateProjectViewModel>(project);
        public virtual Project FromCreateProject(CreateProjectViewModel model) => mapper.Map<Project>(model, o => o.SetProjectId());
        public virtual BaseProjectViewModel ToBaseProject(Project project) => mapper.Map<BaseProjectViewModel>(project);
        public virtual DetailsProjectAttachmentViewModel ToProjectAttachments(Project project) => mapper.Map<DetailsProjectAttachmentViewModel>(project);
        public virtual InDepthProjectViewModel ToInDepthProject(Project project) => mapper.Map<InDepthProjectViewModel>(project);
        public virtual List<IndexProjectViewModel> ToIndexProjects(List<Project> projects, string currentUserEmail)
            => mapper.Map<List<IndexProjectViewModel>>(projects, o => o.Items[ProjectProfile.CURRENTUSEREMAIL] = currentUserEmail);
        public virtual AssignCoordinatorsProjectViewModel ToAssignCoordinators(Project project) => mapper.Map<AssignCoordinatorsProjectViewModel>(project);
        public virtual DetailsProjectRequesterViewModel ToProjectRequester(Project project) => mapper.Map<DetailsProjectRequesterViewModel>(project);
        public virtual DetailsProjectViewModel ToProjectDetails(Project project) => mapper.Map<DetailsProjectViewModel>(project);

        // Material and data requests
        // Select lists: intentional change of the migration. AutoMapper threw for duplicate keys; now the first entry is
        // kept. The entries themselves still come from AutoMapper.
        public virtual Dictionary<string, int> DiseaseOptions(IReadOnlyList<Disease> diseases) => FirstPerKey<Disease, string, int>(diseases);
        public virtual Dictionary<string, int> MaterialOptions(List<Material> materials) => FirstPerKey<Material, string, int>(materials);
        public virtual Dictionary<string, int> QuantityOptions(List<Quantity> quantities) => FirstPerKey<Quantity, string, int>(quantities);

        private Dictionary<TKey, TValue> FirstPerKey<T, TKey, TValue>(IEnumerable<T> items) where TKey : notnull
            => SelectOptions.Of(items.Select(i => mapper.Map<KeyValuePair<TKey, TValue>>(i)), p => p.Key, p => p.Value);
        public virtual MaterialRequestViewModel ToMaterialRequest(MaterialRequest request) => mapper.Map<MaterialRequestViewModel>(request);
        public virtual MaterialListRequestViewModel ToMaterialListRequest(MaterialListRequest request) => mapper.Map<MaterialListRequestViewModel>(request);
        public virtual List<CreateMateriaListViewModel> ToCreateMaterialList(List<MaterialRequest> requests) => mapper.Map<List<CreateMateriaListViewModel>>(requests);
        public virtual MaterialRequest FromCreateMaterialList(CreateMateriaListViewModel model) => mapper.Map<MaterialRequest>(model);
        public virtual ProjectRecord ToProjectRecord(DataRequest request) => mapper.Map<ProjectRecord>(request);
        public virtual DataRequestViewModel ToDataRequest(DataRequest request, int requestId) => mapper.Map<DataRequestViewModel>(request, o => o.SetRequestId(requestId));
        public virtual DataRequest FromDataRequest(DataRequestViewModel model, int requestId) => mapper.Map<DataRequest>(model, o => o.SetRequestId(requestId));
        public virtual IndexDataRequestViewModel ToIndexDataRequest(DataRequest request) => mapper.Map<IndexDataRequestViewModel>(request);
        public virtual ProjectTemplate ToProjectTemplate(DataRequest request) => mapper.Map<ProjectTemplate>(request);
        public virtual IndexMaterialRequestViewModel ToIndexMaterialRequest(MaterialRequest request) => mapper.Map<IndexMaterialRequestViewModel>(request);
        public virtual IndexMaterialListRequestViewModel ToIndexMaterialListRequest(MaterialListRequest request) => mapper.Map<IndexMaterialListRequestViewModel>(request);
        public virtual CreateMateriaListViewModel FromCreateMaterial(CreateMaterialViewModel model) => mapper.Map<CreateMateriaListViewModel>(model);
        public virtual CreateMateriaListViewModel FromCreateMaterialForm(CreateMaterialFormViewModel model) => mapper.Map<CreateMateriaListViewModel>(model);

        // Committee
        public virtual CommitteeCommentViewModel ToCommitteeComment(CommitteeComment comment) => mapper.Map<CommitteeCommentViewModel>(comment);
        public virtual CommitteeMemberViewModel ToCommitteeMember(Person person) => mapper.Map<CommitteeMemberViewModel>(person);
        public virtual BaseCommitteeViewModel ToBaseCommittee(Project project) => mapper.Map<BaseCommitteeViewModel>(project);
        public virtual IEnumerable<IndexCommitteeViewModel> ToIndexCommittees(List<Project> projects, string currentUserEmail)
            => mapper.Map<IEnumerable<IndexCommitteeViewModel>>(projects, o => o.Items[CommitteeProfile.CURRENTUSEREMAIL] = currentUserEmail);
        public virtual CreateCommitteeCommentViewModel ToCreateCommitteeComment(Project project) => mapper.Map<CreateCommitteeCommentViewModel>(project);
        public virtual DetailsCommitteeViewModel ToCommitteeDetails(Project project) => mapper.Map<DetailsCommitteeViewModel>(project);
        public virtual OpenCommitteeViewModel ToOpenCommittee(Project project) => mapper.Map<OpenCommitteeViewModel>(project);
        public virtual CloseCommitteeViewModel ToCloseCommittee(Project project) => mapper.Map<CloseCommitteeViewModel>(project);
        public virtual ReminderCommitteeViewModel ToReminderCommittee(Project project) => mapper.Map<ReminderCommitteeViewModel>(project);
        public virtual KeyValuePair<string, string> VoteStatusToPair(VoteStatus status) => mapper.Map<KeyValuePair<string, string>>(status);
        public virtual VoteViewModel ToVote(Vote vote) => mapper.Map<VoteViewModel>(vote);
        public virtual CreateVoteViewModel? ToCreateVote(Vote? vote) => mapper.Map<CreateVoteViewModel>(vote);
        public virtual Vote FromCreateVote(CreateVoteViewModel model) => mapper.Map<Vote>(model);
        public virtual ReminderVoteViewModel ToReminderVote(Vote vote) => mapper.Map<ReminderVoteViewModel>(vote);

        // Users, roles, tenants, persons
        public virtual EditUserViewModel ToEditUser(ApplicationUser user) => mapper.Map<ApplicationUser, EditUserViewModel>(user);
        public virtual ApplicationUser FromEditUser(EditUserViewModel model, ApplicationUser existing) => mapper.Map(model, existing);
        public virtual UserDetailsViewModel ToUserDetails(ApplicationUser user) => mapper.Map<ApplicationUser, UserDetailsViewModel>(user);
        public virtual IEnumerable<UserViewModel> ToUsers(IEnumerable<ApplicationUser> users) => mapper.Map<IEnumerable<ApplicationUser>, IEnumerable<UserViewModel>>(users);
        public virtual RoleViewModel ToRole(ApplicationRole role) => mapper.Map<ApplicationRole, RoleViewModel>(role);
        public virtual EditRoleViewModel ToEditRole(ApplicationRole role) => mapper.Map<ApplicationRole, EditRoleViewModel>(role);
        public virtual ApplicationRole FromEditRole(EditRoleViewModel model, ApplicationRole existing) => mapper.Map(model, existing);
        public virtual EditTenantViewModel ToEditTenant(ApplicationTenant tenant) => mapper.Map<ApplicationTenant, EditTenantViewModel>(tenant);
        public virtual ApplicationTenant FromEditTenant(EditTenantViewModel model, ApplicationTenant existing) => mapper.Map(model, existing);
        public virtual Dictionary<int, string> PersonOptions(List<Person> persons) => FirstPerKey<Person, int, string>(persons);
        public virtual UserDetailsViewModel AddPersonToUserDetails(Person person, UserDetailsViewModel existing) => mapper.Map(person, existing);
        public virtual EditUserViewModel AddPersonToEditUser(Person person, EditUserViewModel existing) => mapper.Map(person, existing);
        public virtual Person FromEditUserToPerson(EditUserViewModel model, Person existing) => mapper.Map(model, existing);

        // FDPG staging import
        public virtual Project FromProjectImport(ProjectImportPayload payload) => mapper.Map<Project>(payload);
        public virtual DataRequest FromDataRequestImport(DataRequestImportPayload payload) => mapper.Map<DataRequest>(payload);
    }
}
