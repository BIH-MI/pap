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
    /// The Mapperly mappers, called the way the controllers and services call them. During the migration, operations
    /// that are not ported yet fall back to the AutoMapper reference implementation.
    /// </summary>
    public class MapperlyUnderTest(IMapper mapper, IServiceProvider services) : AutoMapperUnderTest(mapper)
    {
        private T Get<T>() where T : notnull => services.GetRequiredService<T>();

        // Enums
        public override string EnumToText(Enum value) => EnumText.Of(value);
        public override KeyValuePair<string, string> ProjectStatusToPair(ProjectStatus status) => EnumText.Pair(status);
        public override IDictionary<string, string> VoteStatusOptions() => EnumText.Options<VoteStatus>();
        public override ProjectLegalBasis ToProjectLegalBasis(LegalBasis value, int projectId) => MetaMapper.ToLegalBasis(value, projectId);
        public override LegalBasis FromProjectLegalBasis(ProjectLegalBasis value) => value.MetaDate;
        public override ProjectFinanciation ToProjectFinanciation(Financiation value, int projectId) => MetaMapper.ToFinanciation(value, projectId);
        public override Financiation FromProjectFinanciation(ProjectFinanciation value) => value.MetaDate;
        public override ProjectScope ToProjectScope(Scope value, int projectId) => MetaMapper.ToScope(value, projectId);
        public override Scope FromProjectScope(ProjectScope value) => value.MetaDate;
        public override PProjectKind ToProjectKind(ProjectKind value, int projectId) => MetaMapper.ToProjectKind(value, projectId);
        public override ProjectKind FromProjectKind(PProjectKind value) => value.MetaDate;
        public override DataCategory ToDataCategory(Category value, int requestId) => MetaMapper.ToDataCategory(value, requestId);
        public override Category FromDataCategory(DataCategory value) => value.MetaDate;
        public override KeyValuePair<string, string> VoteStatusToPair(VoteStatus status) => EnumText.Pair(status);

        // Project
        public override AttachmentViewModel ToAttachment(PAPFile file) => ProjectMapper.ToAttachment(file);
        public override FileViewModel ToFile(PAPFile file) => ProjectMapper.ToFile(file);
        public override ProjectTimelineViewModel ToTimeline(ProjectTimeline timeline) => ProjectMapper.ToTimeline(timeline);
        public override EditProjectViewModel ToEditProject(Project project) => Get<ProjectFormMapper>().ToEditProjectAsync(project).GetAwaiter().GetResult();
        public override Project FromEditProject(EditProjectViewModel model, int projectId) => ProjectMapper.FromEditProject(model, projectId);
        public override CreateProjectViewModel ToCreateProject(Project project) => Get<ProjectFormMapper>().ToCreateProject(project);
        public override Project FromCreateProject(CreateProjectViewModel model) => ProjectMapper.FromCreateProject(model);
        public override BaseProjectViewModel ToBaseProject(Project project) => ProjectMapper.ToBaseProject(project);
        public override DetailsProjectAttachmentViewModel ToProjectAttachments(Project project) => ProjectMapper.ToProjectAttachments(project);
        public override InDepthProjectViewModel ToInDepthProject(Project project) => ProjectMapper.ToInDepthProject(project);
        public override List<IndexProjectViewModel> ToIndexProjects(List<Project> projects, string currentUserEmail) => ProjectMapper.ToIndexProjects(projects, currentUserEmail);
        public override AssignCoordinatorsProjectViewModel ToAssignCoordinators(Project project) => ProjectMapper.ToAssignCoordinators(project);
        public override DetailsProjectRequesterViewModel ToProjectRequester(Project project) => ProjectMapper.ToProjectRequester(project);
        public override DetailsProjectViewModel ToProjectDetails(Project project) => ProjectMapper.ToProjectDetails(project);

        // Material and data requests
        public override Dictionary<string, int> DiseaseOptions(IReadOnlyList<Disease> diseases) => MaterialMapper.DiseaseOptions(diseases);
        public override Dictionary<string, int> MaterialOptions(List<Material> materials) => MaterialMapper.MaterialOptions(materials);
        public override Dictionary<string, int> QuantityOptions(List<Quantity> quantities) => MaterialMapper.QuantityOptions(quantities);
        public override MaterialRequestViewModel ToMaterialRequest(MaterialRequest request) => MaterialMapper.ToMaterialRequest(request);
        public override MaterialListRequestViewModel ToMaterialListRequest(MaterialListRequest request) => MaterialMapper.ToMaterialListRequest(request);
        public override List<CreateMateriaListViewModel> ToCreateMaterialList(List<MaterialRequest> requests) => MaterialMapper.ToCreateMaterialList(requests);
        public override MaterialRequest FromCreateMaterialList(CreateMateriaListViewModel model) => MaterialMapper.FromCreateMaterialList(model);
        public override ProjectRecord ToProjectRecord(DataRequest request) => Get<DataRequestExportMapper>().ToProjectRecord(request);
        public override DataRequestViewModel ToDataRequest(DataRequest request, int requestId) => MaterialMapper.ToDataRequest(request);
        public override DataRequest FromDataRequest(DataRequestViewModel model, int requestId) => MaterialMapper.FromDataRequest(model, requestId);
        public override IndexDataRequestViewModel ToIndexDataRequest(DataRequest request) => MaterialMapper.ToIndexDataRequest(request);
        public override ProjectTemplate ToProjectTemplate(DataRequest request) => Get<DataRequestExportMapper>().ToProjectTemplate(request);
        public override IndexMaterialRequestViewModel ToIndexMaterialRequest(MaterialRequest request) => MaterialMapper.ToIndexMaterialRequest(request);
        public override IndexMaterialListRequestViewModel ToIndexMaterialListRequest(MaterialListRequest request) => MaterialMapper.ToIndexMaterialListRequest(request);
        public override CreateMateriaListViewModel FromCreateMaterial(CreateMaterialViewModel model) => MaterialMapper.FromCreateMaterial(model);
        public override CreateMateriaListViewModel FromCreateMaterialForm(CreateMaterialFormViewModel model) => MaterialMapper.FromCreateMaterialForm(model);

        // Committee
        public override CommitteeCommentViewModel ToCommitteeComment(CommitteeComment comment) => CommitteeMapper.ToCommitteeComment(comment);
        public override CommitteeMemberViewModel ToCommitteeMember(Person person) => CommitteeMapper.ToCommitteeMember(person);
        public override BaseCommitteeViewModel ToBaseCommittee(Project project) => CommitteeMapper.ToBaseCommittee(project);
        public override IEnumerable<IndexCommitteeViewModel> ToIndexCommittees(List<Project> projects, string currentUserEmail) => CommitteeMapper.ToIndexCommittees(projects, currentUserEmail);
        public override CreateCommitteeCommentViewModel ToCreateCommitteeComment(Project project) => CommitteeMapper.ToCreateCommitteeComment(project);
        public override DetailsCommitteeViewModel ToCommitteeDetails(Project project) => CommitteeMapper.ToCommitteeDetails(project);
        public override OpenCommitteeViewModel ToOpenCommittee(Project project) => CommitteeMapper.ToOpenCommittee(project);
        public override CloseCommitteeViewModel ToCloseCommittee(Project project) => CommitteeMapper.ToCloseCommittee(project);
        public override ReminderCommitteeViewModel ToReminderCommittee(Project project) => CommitteeMapper.ToReminderCommittee(project);
        public override VoteViewModel ToVote(Vote vote) => CommitteeMapper.ToVote(vote);
        public override CreateVoteViewModel? ToCreateVote(Vote? vote) => CommitteeMapper.ToCreateVote(vote);
        public override Vote FromCreateVote(CreateVoteViewModel model) => CommitteeMapper.FromCreateVote(model);
        public override ReminderVoteViewModel ToReminderVote(Vote vote) => CommitteeMapper.ToReminderVote(vote);

        // Users, roles, tenants, persons
        public override EditUserViewModel ToEditUser(ApplicationUser user) => UserMapper.ToEditUser(user);
        public override ApplicationUser FromEditUser(EditUserViewModel model, ApplicationUser existing)
        {
            UserMapper.UpdateUser(model, existing);
            return existing;
        }
        public override UserDetailsViewModel ToUserDetails(ApplicationUser user) => UserMapper.ToUserDetails(user);
        public override IEnumerable<UserViewModel> ToUsers(IEnumerable<ApplicationUser> users) => UserMapper.ToUsers(users);
        public override RoleViewModel ToRole(ApplicationRole role) => UserMapper.ToRole(role);
        public override EditRoleViewModel ToEditRole(ApplicationRole role) => UserMapper.ToEditRole(role);
        public override ApplicationRole FromEditRole(EditRoleViewModel model, ApplicationRole existing)
        {
            UserMapper.UpdateRole(model, existing);
            return existing;
        }
        public override EditTenantViewModel ToEditTenant(ApplicationTenant tenant) => UserMapper.ToEditTenant(tenant);
        public override ApplicationTenant FromEditTenant(EditTenantViewModel model, ApplicationTenant existing)
        {
            UserMapper.UpdateTenant(model, existing);
            return existing;
        }
        public override Dictionary<int, string> PersonOptions(List<Person> persons) => PersonMapper.ToOptions(persons);
        public override UserDetailsViewModel AddPersonToUserDetails(Person person, UserDetailsViewModel existing)
        {
            PersonMapper.AddToUserDetails(person, existing);
            return existing;
        }
        public override EditUserViewModel AddPersonToEditUser(Person person, EditUserViewModel existing)
        {
            PersonMapper.AddToEditUser(person, existing);
            return existing;
        }
        public override Person FromEditUserToPerson(EditUserViewModel model, Person existing)
        {
            PersonMapper.UpdatePerson(model, existing);
            return existing;
        }

        // FDPG staging import
        public override Project FromProjectImport(ProjectImportPayload payload) => StagingImportMapper.ToProject(payload);
        public override DataRequest FromDataRequestImport(DataRequestImportPayload payload) => StagingImportMapper.ToDataRequest(payload);
    }
}
