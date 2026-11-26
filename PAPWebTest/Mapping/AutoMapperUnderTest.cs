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
    public sealed class AutoMapperUnderTest(IMapper mapper) : IMappingUnderTest
    {
        // Enums
        public string EnumToText(Enum value) => mapper.Map<string>(value);
        public KeyValuePair<string, string> ProjectStatusToPair(ProjectStatus status) => mapper.Map<KeyValuePair<string, string>>(status);
        public IDictionary<string, string> VoteStatusOptions() => mapper.Map<IDictionary<string, string>>(Enum.GetValues(typeof(VoteStatus)));
        public ProjectLegalBasis ToProjectLegalBasis(LegalBasis value, int projectId) => mapper.Map<ProjectLegalBasis>(value, o => o.SetProjectId(projectId));
        public LegalBasis FromProjectLegalBasis(ProjectLegalBasis value) => mapper.Map<LegalBasis>(value);
        public ProjectFinanciation ToProjectFinanciation(Financiation value, int projectId) => mapper.Map<ProjectFinanciation>(value, o => o.SetProjectId(projectId));
        public Financiation FromProjectFinanciation(ProjectFinanciation value) => mapper.Map<Financiation>(value);
        public ProjectScope ToProjectScope(Scope value, int projectId) => mapper.Map<ProjectScope>(value, o => o.SetProjectId(projectId));
        public Scope FromProjectScope(ProjectScope value) => mapper.Map<Scope>(value);
        public PProjectKind ToProjectKind(ProjectKind value, int projectId) => mapper.Map<PProjectKind>(value, o => o.SetProjectId(projectId));
        public ProjectKind FromProjectKind(PProjectKind value) => mapper.Map<ProjectKind>(value);
        public DataCategory ToDataCategory(Category value, int requestId) => mapper.Map<DataCategory>(value, o => o.SetRequestId(requestId));
        public Category FromDataCategory(DataCategory value) => mapper.Map<Category>(value);

        // Project
        public AttachmentViewModel ToAttachment(PAPFile file) => mapper.Map<AttachmentViewModel>(file);
        public FileViewModel ToFile(PAPFile file) => mapper.Map<FileViewModel>(file);
        public ProjectTimelineViewModel ToTimeline(ProjectTimeline timeline) => mapper.Map<ProjectTimelineViewModel>(timeline);
        public EditProjectViewModel ToEditProject(Project project) => mapper.Map<EditProjectViewModel>(project);
        public Project FromEditProject(EditProjectViewModel model, int projectId) => mapper.Map<Project>(model, o => o.SetProjectId(projectId));
        public CreateProjectViewModel ToCreateProject(Project project) => mapper.Map<CreateProjectViewModel>(project);
        public Project FromCreateProject(CreateProjectViewModel model) => mapper.Map<Project>(model, o => o.SetProjectId());
        public BaseProjectViewModel ToBaseProject(Project project) => mapper.Map<BaseProjectViewModel>(project);
        public DetailsProjectAttachmentViewModel ToProjectAttachments(Project project) => mapper.Map<DetailsProjectAttachmentViewModel>(project);
        public InDepthProjectViewModel ToInDepthProject(Project project) => mapper.Map<InDepthProjectViewModel>(project);
        public List<IndexProjectViewModel> ToIndexProjects(List<Project> projects, string currentUserEmail)
            => mapper.Map<List<IndexProjectViewModel>>(projects, o => o.Items[ProjectProfile.CURRENTUSEREMAIL] = currentUserEmail);
        public AssignCoordinatorsProjectViewModel ToAssignCoordinators(Project project) => mapper.Map<AssignCoordinatorsProjectViewModel>(project);
        public DetailsProjectRequesterViewModel ToProjectRequester(Project project) => mapper.Map<DetailsProjectRequesterViewModel>(project);
        public DetailsProjectViewModel ToProjectDetails(Project project) => mapper.Map<DetailsProjectViewModel>(project);

        // Material and data requests
        public Dictionary<string, int> DiseaseOptions(IReadOnlyList<Disease> diseases) => mapper.Map<Dictionary<string, int>>(diseases);
        public Dictionary<string, int> MaterialOptions(List<Material> materials) => mapper.Map<Dictionary<string, int>>(materials);
        public Dictionary<string, int> QuantityOptions(List<Quantity> quantities) => mapper.Map<Dictionary<string, int>>(quantities);
        public MaterialRequestViewModel ToMaterialRequest(MaterialRequest request) => mapper.Map<MaterialRequestViewModel>(request);
        public MaterialListRequestViewModel ToMaterialListRequest(MaterialListRequest request) => mapper.Map<MaterialListRequestViewModel>(request);
        public List<CreateMateriaListViewModel> ToCreateMaterialList(List<MaterialRequest> requests) => mapper.Map<List<CreateMateriaListViewModel>>(requests);
        public MaterialRequest FromCreateMaterialList(CreateMateriaListViewModel model) => mapper.Map<MaterialRequest>(model);
        public ProjectRecord ToProjectRecord(DataRequest request) => mapper.Map<ProjectRecord>(request);
        public DataRequestViewModel ToDataRequest(DataRequest request, int requestId) => mapper.Map<DataRequestViewModel>(request, o => o.SetRequestId(requestId));
        public DataRequest FromDataRequest(DataRequestViewModel model, int requestId) => mapper.Map<DataRequest>(model, o => o.SetRequestId(requestId));
        public IndexDataRequestViewModel ToIndexDataRequest(DataRequest request) => mapper.Map<IndexDataRequestViewModel>(request);
        public ProjectTemplate ToProjectTemplate(DataRequest request) => mapper.Map<ProjectTemplate>(request);
        public IndexMaterialRequestViewModel ToIndexMaterialRequest(MaterialRequest request) => mapper.Map<IndexMaterialRequestViewModel>(request);
        public IndexMaterialListRequestViewModel ToIndexMaterialListRequest(MaterialListRequest request) => mapper.Map<IndexMaterialListRequestViewModel>(request);
        public CreateMateriaListViewModel FromCreateMaterial(CreateMaterialViewModel model) => mapper.Map<CreateMateriaListViewModel>(model);
        public CreateMateriaListViewModel FromCreateMaterialForm(CreateMaterialFormViewModel model) => mapper.Map<CreateMateriaListViewModel>(model);

        // Committee
        public CommitteeCommentViewModel ToCommitteeComment(CommitteeComment comment) => mapper.Map<CommitteeCommentViewModel>(comment);
        public CommitteeMemberViewModel ToCommitteeMember(Person person) => mapper.Map<CommitteeMemberViewModel>(person);
        public BaseCommitteeViewModel ToBaseCommittee(Project project) => mapper.Map<BaseCommitteeViewModel>(project);
        public IEnumerable<IndexCommitteeViewModel> ToIndexCommittees(List<Project> projects, string currentUserEmail)
            => mapper.Map<IEnumerable<IndexCommitteeViewModel>>(projects, o => o.Items[CommitteeProfile.CURRENTUSEREMAIL] = currentUserEmail);
        public CreateCommitteeCommentViewModel ToCreateCommitteeComment(Project project) => mapper.Map<CreateCommitteeCommentViewModel>(project);
        public DetailsCommitteeViewModel ToCommitteeDetails(Project project) => mapper.Map<DetailsCommitteeViewModel>(project);
        public OpenCommitteeViewModel ToOpenCommittee(Project project) => mapper.Map<OpenCommitteeViewModel>(project);
        public CloseCommitteeViewModel ToCloseCommittee(Project project) => mapper.Map<CloseCommitteeViewModel>(project);
        public ReminderCommitteeViewModel ToReminderCommittee(Project project) => mapper.Map<ReminderCommitteeViewModel>(project);
        public KeyValuePair<string, string> VoteStatusToPair(VoteStatus status) => mapper.Map<KeyValuePair<string, string>>(status);
        public VoteViewModel ToVote(Vote vote) => mapper.Map<VoteViewModel>(vote);
        public CreateVoteViewModel? ToCreateVote(Vote? vote) => mapper.Map<CreateVoteViewModel>(vote);
        public Vote FromCreateVote(CreateVoteViewModel model) => mapper.Map<Vote>(model);
        public ReminderVoteViewModel ToReminderVote(Vote vote) => mapper.Map<ReminderVoteViewModel>(vote);

        // Users, roles, tenants, persons
        public EditUserViewModel ToEditUser(ApplicationUser user) => mapper.Map<ApplicationUser, EditUserViewModel>(user);
        public ApplicationUser FromEditUser(EditUserViewModel model, ApplicationUser existing) => mapper.Map(model, existing);
        public UserDetailsViewModel ToUserDetails(ApplicationUser user) => mapper.Map<ApplicationUser, UserDetailsViewModel>(user);
        public IEnumerable<UserViewModel> ToUsers(IEnumerable<ApplicationUser> users) => mapper.Map<IEnumerable<ApplicationUser>, IEnumerable<UserViewModel>>(users);
        public RoleViewModel ToRole(ApplicationRole role) => mapper.Map<ApplicationRole, RoleViewModel>(role);
        public EditRoleViewModel ToEditRole(ApplicationRole role) => mapper.Map<ApplicationRole, EditRoleViewModel>(role);
        public ApplicationRole FromEditRole(EditRoleViewModel model, ApplicationRole existing) => mapper.Map(model, existing);
        public EditTenantViewModel ToEditTenant(ApplicationTenant tenant) => mapper.Map<ApplicationTenant, EditTenantViewModel>(tenant);
        public ApplicationTenant FromEditTenant(EditTenantViewModel model, ApplicationTenant existing) => mapper.Map(model, existing);
        public Dictionary<int, string> PersonOptions(List<Person> persons) => mapper.Map<Dictionary<int, string>>(persons);
        public UserDetailsViewModel AddPersonToUserDetails(Person person, UserDetailsViewModel existing) => mapper.Map(person, existing);
        public EditUserViewModel AddPersonToEditUser(Person person, EditUserViewModel existing) => mapper.Map(person, existing);
        public Person FromEditUserToPerson(EditUserViewModel model, Person existing) => mapper.Map(model, existing);

        // FDPG staging import
        public Project FromProjectImport(ProjectImportPayload payload) => mapper.Map<Project>(payload);
        public DataRequest FromDataRequestImport(DataRequestImportPayload payload) => mapper.Map<DataRequest>(payload);
    }
}
