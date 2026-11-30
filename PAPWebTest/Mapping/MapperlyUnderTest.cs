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

using Microsoft.Extensions.DependencyInjection;
using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.GitLab;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.RedCap;
using PAP.Domain.Models.PAP.Files;
using PAP.Web.Models.ViewModels.Committee;
using PAP.Web.Models.ViewModels.File;
using PAP.Web.Models.ViewModels.Project;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Models.ViewModels.Tenant;
using PAP.Web.Models.ViewModels.User;
using PAPIntegration.Contracts;

namespace PAP.Web.Test.Mapping
{
    /// <summary>
    /// The Mapperly mappers, called the way the controllers and services call them.
    /// </summary>
    public class MapperlyUnderTest(IServiceProvider services) : IMappingUnderTest
    {
        private T Get<T>() where T : notnull => services.GetRequiredService<T>();

        // Enums
        public string EnumToText(Enum value) => EnumText.Of(value);
        public KeyValuePair<string, string> ProjectStatusToPair(ProjectStatus status) => EnumText.Pair(status);
        public IDictionary<string, string> VoteStatusOptions() => EnumText.Options<VoteStatus>();
        public ProjectLegalBasis ToProjectLegalBasis(LegalBasis value, int projectId) => MetaMapper.ToLegalBasis(value, projectId);
        public LegalBasis FromProjectLegalBasis(ProjectLegalBasis value) => value.MetaDate;
        public ProjectFinanciation ToProjectFinanciation(Financiation value, int projectId) => MetaMapper.ToFinanciation(value, projectId);
        public Financiation FromProjectFinanciation(ProjectFinanciation value) => value.MetaDate;
        public ProjectScope ToProjectScope(Scope value, int projectId) => MetaMapper.ToScope(value, projectId);
        public Scope FromProjectScope(ProjectScope value) => value.MetaDate;
        public PProjectKind ToProjectKind(ProjectKind value, int projectId) => MetaMapper.ToProjectKind(value, projectId);
        public ProjectKind FromProjectKind(PProjectKind value) => value.MetaDate;
        public DataCategory ToDataCategory(Category value, int requestId) => MetaMapper.ToDataCategory(value, requestId);
        public Category FromDataCategory(DataCategory value) => value.MetaDate;
        public KeyValuePair<string, string> VoteStatusToPair(VoteStatus status) => EnumText.Pair(status);

        // Project
        public AttachmentViewModel ToAttachment(PAPFile file) => ProjectMapper.ToAttachment(file);
        public FileViewModel ToFile(PAPFile file) => ProjectMapper.ToFile(file);
        public ProjectTimelineViewModel ToTimeline(ProjectTimeline timeline) => ProjectMapper.ToTimeline(timeline);
        public EditProjectViewModel ToEditProject(Project project) => Get<ProjectFormMapper>().ToEditProjectAsync(project).GetAwaiter().GetResult();
        public Project FromEditProject(EditProjectViewModel model, int projectId) => ProjectMapper.FromEditProject(model, projectId);
        public CreateProjectViewModel ToCreateProject(Project project) => Get<ProjectFormMapper>().ToCreateProject(project);
        public Project FromCreateProject(CreateProjectViewModel model) => ProjectMapper.FromCreateProject(model);
        public BaseProjectViewModel ToBaseProject(Project project) => ProjectMapper.ToBaseProject(project);
        public DetailsProjectAttachmentViewModel ToProjectAttachments(Project project) => ProjectMapper.ToProjectAttachments(project);
        public InDepthProjectViewModel ToInDepthProject(Project project) => ProjectMapper.ToInDepthProject(project);
        public List<IndexProjectViewModel> ToIndexProjects(List<Project> projects, string currentUserEmail) => ProjectMapper.ToIndexProjects(projects, currentUserEmail);
        public AssignCoordinatorsProjectViewModel ToAssignCoordinators(Project project) => ProjectMapper.ToAssignCoordinators(project);
        public DetailsProjectRequesterViewModel ToProjectRequester(Project project) => ProjectMapper.ToProjectRequester(project);
        public DetailsProjectViewModel ToProjectDetails(Project project) => ProjectMapper.ToProjectDetails(project);

        // Material and data requests
        public Dictionary<string, int> DiseaseOptions(IReadOnlyList<Disease> diseases) => MaterialMapper.DiseaseOptions(diseases);
        public Dictionary<string, int> MaterialOptions(List<Material> materials) => MaterialMapper.MaterialOptions(materials);
        public Dictionary<string, int> QuantityOptions(List<Quantity> quantities) => MaterialMapper.QuantityOptions(quantities);
        public MaterialRequestViewModel ToMaterialRequest(MaterialRequest request) => MaterialMapper.ToMaterialRequest(request);
        public MaterialListRequestViewModel ToMaterialListRequest(MaterialListRequest request) => MaterialMapper.ToMaterialListRequest(request);
        public List<CreateMateriaListViewModel> ToCreateMaterialList(List<MaterialRequest> requests) => MaterialMapper.ToCreateMaterialList(requests);
        public MaterialRequest FromCreateMaterialList(CreateMateriaListViewModel model) => MaterialMapper.FromCreateMaterialList(model);
        public ProjectRecord ToProjectRecord(DataRequest request) => Get<DataRequestExportMapper>().ToProjectRecord(request);
        public DataRequestViewModel ToDataRequest(DataRequest request, int requestId) => MaterialMapper.ToDataRequest(request);
        public DataRequest FromDataRequest(DataRequestViewModel model, int requestId) => MaterialMapper.FromDataRequest(model, requestId);
        public IndexDataRequestViewModel ToIndexDataRequest(DataRequest request) => MaterialMapper.ToIndexDataRequest(request);
        public ProjectTemplate ToProjectTemplate(DataRequest request) => Get<DataRequestExportMapper>().ToProjectTemplate(request);
        public IndexMaterialRequestViewModel ToIndexMaterialRequest(MaterialRequest request) => MaterialMapper.ToIndexMaterialRequest(request);
        public IndexMaterialListRequestViewModel ToIndexMaterialListRequest(MaterialListRequest request) => MaterialMapper.ToIndexMaterialListRequest(request);
        public CreateMateriaListViewModel FromCreateMaterial(CreateMaterialViewModel model) => MaterialMapper.FromCreateMaterial(model);
        public CreateMateriaListViewModel FromCreateMaterialForm(CreateMaterialFormViewModel model) => MaterialMapper.FromCreateMaterialForm(model);

        // Committee
        public CommitteeCommentViewModel ToCommitteeComment(CommitteeComment comment) => CommitteeMapper.ToCommitteeComment(comment);
        public CommitteeMemberViewModel ToCommitteeMember(Person person) => CommitteeMapper.ToCommitteeMember(person);
        public BaseCommitteeViewModel ToBaseCommittee(Project project) => CommitteeMapper.ToBaseCommittee(project);
        public IEnumerable<IndexCommitteeViewModel> ToIndexCommittees(List<Project> projects, string currentUserEmail) => CommitteeMapper.ToIndexCommittees(projects, currentUserEmail);
        public CreateCommitteeCommentViewModel ToCreateCommitteeComment(Project project) => CommitteeMapper.ToCreateCommitteeComment(project);
        public DetailsCommitteeViewModel ToCommitteeDetails(Project project) => CommitteeMapper.ToCommitteeDetails(project);
        public OpenCommitteeViewModel ToOpenCommittee(Project project) => CommitteeMapper.ToOpenCommittee(project);
        public CloseCommitteeViewModel ToCloseCommittee(Project project) => CommitteeMapper.ToCloseCommittee(project);
        public ReminderCommitteeViewModel ToReminderCommittee(Project project) => CommitteeMapper.ToReminderCommittee(project);
        public VoteViewModel ToVote(Vote vote) => CommitteeMapper.ToVote(vote);
        public CreateVoteViewModel? ToCreateVote(Vote? vote) => CommitteeMapper.ToCreateVote(vote);
        public Vote FromCreateVote(CreateVoteViewModel model) => CommitteeMapper.FromCreateVote(model);
        public ReminderVoteViewModel ToReminderVote(Vote vote) => CommitteeMapper.ToReminderVote(vote);

        // Users, roles, tenants, persons
        public EditUserViewModel ToEditUser(ApplicationUser user) => UserMapper.ToEditUser(user);
        public ApplicationUser FromEditUser(EditUserViewModel model, ApplicationUser existing)
        {
            UserMapper.UpdateUser(model, existing);
            return existing;
        }
        public UserDetailsViewModel ToUserDetails(ApplicationUser user) => UserMapper.ToUserDetails(user);
        public IEnumerable<UserViewModel> ToUsers(IEnumerable<ApplicationUser> users) => UserMapper.ToUsers(users);
        public RoleViewModel ToRole(ApplicationRole role) => UserMapper.ToRole(role);
        public EditRoleViewModel ToEditRole(ApplicationRole role) => UserMapper.ToEditRole(role);
        public ApplicationRole FromEditRole(EditRoleViewModel model, ApplicationRole existing)
        {
            UserMapper.UpdateRole(model, existing);
            return existing;
        }
        public EditTenantViewModel ToEditTenant(ApplicationTenant tenant) => UserMapper.ToEditTenant(tenant);
        public ApplicationTenant FromEditTenant(EditTenantViewModel model, ApplicationTenant existing)
        {
            UserMapper.UpdateTenant(model, existing);
            return existing;
        }
        public Dictionary<int, string> PersonOptions(List<Person> persons) => PersonMapper.ToOptions(persons);
        public UserDetailsViewModel AddPersonToUserDetails(Person person, UserDetailsViewModel existing)
        {
            PersonMapper.AddToUserDetails(person, existing);
            return existing;
        }
        public EditUserViewModel AddPersonToEditUser(Person person, EditUserViewModel existing)
        {
            PersonMapper.AddToEditUser(person, existing);
            return existing;
        }
        public Person FromEditUserToPerson(EditUserViewModel model, Person existing)
        {
            PersonMapper.UpdatePerson(model, existing);
            return existing;
        }

        // FDPG staging import
        public Project FromProjectImport(ProjectImportPayload payload) => StagingImportMapper.ToProject(payload);
        public DataRequest FromDataRequestImport(DataRequestImportPayload payload) => StagingImportMapper.ToDataRequest(payload);
    }
}
