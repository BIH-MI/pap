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

using PAP.Domain.Models.Identity;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.GitLab;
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
    /// <summary>
    /// Every mapping operation of PAPWeb, called the way the application calls it. The snapshots were recorded with
    /// AutoMapper before the migration; the Mapperly implementation must keep producing them.
    /// </summary>
    public interface IMappingUnderTest
    {
        // Enums
        string EnumToText(Enum value);
        KeyValuePair<string, string> ProjectStatusToPair(ProjectStatus status);
        IDictionary<string, string> VoteStatusOptions();
        ProjectLegalBasis ToProjectLegalBasis(LegalBasis value, int projectId);
        LegalBasis FromProjectLegalBasis(ProjectLegalBasis value);
        ProjectFinanciation ToProjectFinanciation(Financiation value, int projectId);
        Financiation FromProjectFinanciation(ProjectFinanciation value);
        ProjectScope ToProjectScope(Scope value, int projectId);
        Scope FromProjectScope(ProjectScope value);
        PProjectKind ToProjectKind(ProjectKind value, int projectId);
        ProjectKind FromProjectKind(PProjectKind value);
        DataCategory ToDataCategory(Category value, int requestId);
        Category FromDataCategory(DataCategory value);

        // Project
        AttachmentViewModel ToAttachment(PAPFile file);
        FileViewModel ToFile(PAPFile file);
        ProjectTimelineViewModel ToTimeline(ProjectTimeline timeline);
        EditProjectViewModel ToEditProject(Project project);
        Project FromEditProject(EditProjectViewModel model, int projectId);
        CreateProjectViewModel ToCreateProject(Project project);
        Project FromCreateProject(CreateProjectViewModel model);
        BaseProjectViewModel ToBaseProject(Project project);
        DetailsProjectAttachmentViewModel ToProjectAttachments(Project project);
        InDepthProjectViewModel ToInDepthProject(Project project);
        List<IndexProjectViewModel> ToIndexProjects(List<Project> projects, string currentUserEmail);
        AssignCoordinatorsProjectViewModel ToAssignCoordinators(Project project);
        DetailsProjectRequesterViewModel ToProjectRequester(Project project);
        DetailsProjectViewModel ToProjectDetails(Project project);

        // Material and data requests
        Dictionary<string, int> DiseaseOptions(IReadOnlyList<Disease> diseases);
        Dictionary<string, int> MaterialOptions(List<Material> materials);
        Dictionary<string, int> QuantityOptions(List<Quantity> quantities);
        MaterialRequestViewModel ToMaterialRequest(MaterialRequest request);
        MaterialListRequestViewModel ToMaterialListRequest(MaterialListRequest request);
        List<CreateMateriaListViewModel> ToCreateMaterialList(List<MaterialRequest> requests);
        MaterialRequest FromCreateMaterialList(CreateMateriaListViewModel model);
        ProjectRecord ToProjectRecord(DataRequest request);
        DataRequestViewModel ToDataRequest(DataRequest request, int requestId);
        DataRequest FromDataRequest(DataRequestViewModel model, int requestId);
        IndexDataRequestViewModel ToIndexDataRequest(DataRequest request);
        ProjectTemplate ToProjectTemplate(DataRequest request);
        IndexMaterialRequestViewModel ToIndexMaterialRequest(MaterialRequest request);
        IndexMaterialListRequestViewModel ToIndexMaterialListRequest(MaterialListRequest request);
        CreateMateriaListViewModel FromCreateMaterial(CreateMaterialViewModel model);
        CreateMateriaListViewModel FromCreateMaterialForm(CreateMaterialFormViewModel model);

        // Committee
        CommitteeCommentViewModel ToCommitteeComment(CommitteeComment comment);
        CommitteeMemberViewModel ToCommitteeMember(Person person);
        BaseCommitteeViewModel ToBaseCommittee(Project project);
        IEnumerable<IndexCommitteeViewModel> ToIndexCommittees(List<Project> projects, string currentUserEmail);
        CreateCommitteeCommentViewModel ToCreateCommitteeComment(Project project);
        DetailsCommitteeViewModel ToCommitteeDetails(Project project);
        OpenCommitteeViewModel ToOpenCommittee(Project project);
        CloseCommitteeViewModel ToCloseCommittee(Project project);
        ReminderCommitteeViewModel ToReminderCommittee(Project project);
        KeyValuePair<string, string> VoteStatusToPair(VoteStatus status);
        VoteViewModel ToVote(Vote vote);
        CreateVoteViewModel? ToCreateVote(Vote? vote);
        Vote FromCreateVote(CreateVoteViewModel model);
        ReminderVoteViewModel ToReminderVote(Vote vote);

        // Users, roles, tenants, persons
        EditUserViewModel ToEditUser(ApplicationUser user);
        ApplicationUser FromEditUser(EditUserViewModel model, ApplicationUser existing);
        UserDetailsViewModel ToUserDetails(ApplicationUser user);
        IEnumerable<UserViewModel> ToUsers(IEnumerable<ApplicationUser> users);
        RoleViewModel ToRole(ApplicationRole role);
        EditRoleViewModel ToEditRole(ApplicationRole role);
        ApplicationRole FromEditRole(EditRoleViewModel model, ApplicationRole existing);
        EditTenantViewModel ToEditTenant(ApplicationTenant tenant);
        ApplicationTenant FromEditTenant(EditTenantViewModel model, ApplicationTenant existing);
        Dictionary<int, string> PersonOptions(List<Person> persons);
        UserDetailsViewModel AddPersonToUserDetails(Person person, UserDetailsViewModel existing);
        EditUserViewModel AddPersonToEditUser(Person person, EditUserViewModel existing);
        Person FromEditUserToPerson(EditUserViewModel model, Person existing);

        // FDPG staging import
        Project FromProjectImport(ProjectImportPayload payload);
        DataRequest FromDataRequestImport(DataRequestImportPayload payload);
    }
}
