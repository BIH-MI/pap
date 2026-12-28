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

using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Models.ViewModels.File;
using PAP.Web.Models.ViewModels.Material;
using PAP.Web.Models.ViewModels.Project;
using Riok.Mapperly.Abstractions;

namespace PAP.Web.Models.Mappers
{
    /// <summary>
    /// Projects: forms, overview, details and files. The parts of the forms that need services (tenant name, centre
    /// list) are added by <see cref="ProjectFormMapper"/>.
    /// </summary>
    [Mapper]
    public static partial class ProjectMapper
    {
        /// <summary>Id of the "other centre" entry of the centre list; the centre is then given as free text.</summary>
        public const int OtherCentrumId = byte.MaxValue;

        // Files and timeline

        [MapperIgnoreTarget(nameof(AttachmentViewModel.UploadedFile))]
        public static partial AttachmentViewModel ToAttachment(PAPFile file);

        [MapProperty(nameof(PAPFile.FileName), nameof(FileViewModel.Name))]
        [MapProperty(nameof(PAPFile.ID), nameof(FileViewModel.Id))]
        [MapperIgnoreTarget(nameof(FileViewModel.LabelColor))]
        [MapperIgnoreTarget(nameof(FileViewModel.SizeBytes))]
        [MapperIgnoreTarget(nameof(FileViewModel.ReadOnly))]
        [MapperIgnoreTarget(nameof(FileViewModel.Hint))]
        public static partial FileViewModel ToFile(PAPFile file);

        [MapProperty(nameof(ProjectTimeline.Comment), nameof(ProjectTimelineViewModel.Comment), Use = nameof(Text))]
        [MapProperty(nameof(ProjectTimeline.Person), nameof(ProjectTimelineViewModel.Person), Use = nameof(SamePerson))]
        public static partial ProjectTimelineViewModel ToTimeline(ProjectTimeline timeline);

        // Forms

        /// <summary>The edit form without tenant name and centre list, see <see cref="ProjectFormMapper.ToEditProjectAsync"/>.</summary>
        public static EditProjectViewModel ToEditProject(Project project)
        {
            var model = MapEditProject(project);
            if (!string.IsNullOrEmpty(project.CentrumOther))
                model.CentrumsId = OtherCentrumId;
            return model;
        }

        [MapProperty(nameof(Project.ID), nameof(EditProjectViewModel.Id))]
        [MapperIgnoreTarget(nameof(EditProjectViewModel.Tenant))]
        [MapperIgnoreTarget(nameof(EditProjectViewModel.CentrumsList))]
        [MapperIgnoreTarget(nameof(EditProjectViewModel.EthicsCommitteeFiles))]
        [MapperIgnoreTarget(nameof(EditProjectViewModel.DescriptionFiles))]
        [MapPropertyFromSource(nameof(EditProjectViewModel.EthicsCommitteeFileNames), Use = nameof(EthicsCommitteeFileNames))]
        [MapPropertyFromSource(nameof(EditProjectViewModel.DescriptionFileNames), Use = nameof(DescriptionFileNames))]
        [MapPropertyFromSource(nameof(EditProjectViewModel.ProposalPdfFileName), Use = nameof(ProposalPdfFileName))]
        [MapPropertyFromSource(nameof(EditProjectViewModel.CentrumsId), Use = nameof(CentrumId))]
        [MapProperty(nameof(Project.SuperiorEmail), nameof(EditProjectViewModel.SuperiorEmailComfirm))]
        [MapPropertyFromSource(nameof(EditProjectViewModel.RequesterIsServicePrincipal), Use = nameof(RequesterIsServicePrincipal))]
        [MapProperty(nameof(Project.StudyCode), nameof(EditProjectViewModel.StudyCode), Use = nameof(Text))]
        private static partial EditProjectViewModel MapEditProject(Project project);

        /// <summary>Applies the edit form to a new project with the given id (the caller copies the values to the stored project).</summary>
        public static Project FromEditProject(EditProjectViewModel model, int projectId)
        {
            var project = MapFromEditProject(model);
            ApplyFormValues(project, model.CentrumsId, model.PetName, projectId,
                model.LegalBasis, model.Financiation, model.Scope, model.ProjectKind);
            return project;
        }

        [MapperIgnoreTarget(nameof(Project.Tenant))]
        [MapperIgnoreTarget(nameof(Project.CentrumId))]
        [MapperIgnoreTarget(nameof(Project.PetName))]
        [MapperIgnoreTarget(nameof(Project.LegalBasis))]
        [MapperIgnoreTarget(nameof(Project.Financiation))]
        [MapperIgnoreTarget(nameof(Project.Scope))]
        [MapperIgnoreTarget(nameof(Project.ProjectKind))]
        [MapperIgnoreTarget(nameof(Project.ID))]
        [MapperIgnoreTarget(nameof(Project.PublicID))]
        [MapperIgnoreTarget(nameof(Project.DateCreated))]
        [MapperIgnoreTarget(nameof(Project.Status))]
        [MapperIgnoreTarget(nameof(Project.InternalComment))]
        [MapperIgnoreTarget(nameof(Project.VoteDeadline))]
        [MapperIgnoreTarget(nameof(Project.Centrum))]
        [MapperIgnoreTarget(nameof(Project.Requester))]
        [MapperIgnoreTarget(nameof(Project.PrimaryCoordinator))]
        [MapperIgnoreTarget(nameof(Project.SecondaryCoordinator))]
        [MapperIgnoreTarget(nameof(Project.DataRequests))]
        [MapperIgnoreTarget(nameof(Project.MaterialRequests))]
        [MapperIgnoreTarget(nameof(Project.MaterialListRequests))]
        [MapperIgnoreTarget(nameof(Project.Votes))]
        [MapperIgnoreTarget(nameof(Project.PersonLabels))]
        [MapperIgnoreTarget(nameof(Project.LastReminder))]
        [MapperIgnoreTarget(nameof(Project.Files))]
        [MapperIgnoreTarget(nameof(Project.Timeline))]
        [MapperIgnoreTarget(nameof(Project.CommitteeComments))]
        [MapperIgnoreSource(nameof(EditProjectViewModel.DescriptionFiles))]
        [MapperIgnoreSource(nameof(EditProjectViewModel.EthicsCommitteeFiles))]
        private static partial Project MapFromEditProject(EditProjectViewModel model);

        /// <summary>The create form without centre list, see <see cref="ProjectFormMapper.ToCreateProject"/>.</summary>
        [MapperIgnoreTarget(nameof(CreateProjectViewModel.SuperiorEmailComfirm))]
        [MapperIgnoreTarget(nameof(CreateProjectViewModel.CentrumsId))]
        [MapperIgnoreTarget(nameof(CreateProjectViewModel.CentrumsList))]
        [MapperIgnoreTarget(nameof(CreateProjectViewModel.EthicsCommitteeFiles))]
        [MapperIgnoreTarget(nameof(CreateProjectViewModel.DescriptionFiles))]
        [MapperIgnoreTarget(nameof(CreateProjectViewModel.RequesterIsPI))]
        [MapProperty(nameof(Project.StudyCode), nameof(CreateProjectViewModel.StudyCode), Use = nameof(Text))]
        public static partial CreateProjectViewModel ToCreateProject(Project project);

        /// <summary>A new project from the create form.</summary>
        public static Project FromCreateProject(CreateProjectViewModel model)
        {
            var project = MapFromCreateProject(model);
            ApplyFormValues(project, model.CentrumsId, model.PetName, 0,
                model.LegalBasis, model.Financiation, model.Scope, model.ProjectKind);
            return project;
        }

        [MapperIgnoreTarget(nameof(Project.CentrumId))]
        [MapperIgnoreTarget(nameof(Project.PetName))]
        [MapperIgnoreTarget(nameof(Project.LegalBasis))]
        [MapperIgnoreTarget(nameof(Project.Financiation))]
        [MapperIgnoreTarget(nameof(Project.Scope))]
        [MapperIgnoreTarget(nameof(Project.ProjectKind))]
        [MapperIgnoreTarget(nameof(Project.ID))]
        [MapperIgnoreTarget(nameof(Project.PublicID))]
        [MapperIgnoreTarget(nameof(Project.DateCreated))]
        [MapperIgnoreTarget(nameof(Project.Status))]
        [MapperIgnoreTarget(nameof(Project.InternalComment))]
        [MapperIgnoreTarget(nameof(Project.VoteDeadline))]
        [MapperIgnoreTarget(nameof(Project.Centrum))]
        [MapperIgnoreTarget(nameof(Project.Requester))]
        [MapperIgnoreTarget(nameof(Project.PrimaryCoordinator))]
        [MapperIgnoreTarget(nameof(Project.SecondaryCoordinator))]
        [MapperIgnoreTarget(nameof(Project.DataRequests))]
        [MapperIgnoreTarget(nameof(Project.MaterialRequests))]
        [MapperIgnoreTarget(nameof(Project.MaterialListRequests))]
        [MapperIgnoreTarget(nameof(Project.Votes))]
        [MapperIgnoreTarget(nameof(Project.PersonLabels))]
        [MapperIgnoreTarget(nameof(Project.LastReminder))]
        [MapperIgnoreTarget(nameof(Project.Files))]
        [MapperIgnoreTarget(nameof(Project.Timeline))]
        [MapperIgnoreTarget(nameof(Project.CommitteeComments))]
        [MapperIgnoreSource(nameof(CreateProjectViewModel.DescriptionFiles))]
        [MapperIgnoreSource(nameof(CreateProjectViewModel.EthicsCommitteeFiles))]
        private static partial Project MapFromCreateProject(CreateProjectViewModel model);

        /// <summary>
        /// Values of the create and edit form that need more than copying: the centre ("other centre" means free
        /// text), the pet name in lower case, the multi-select values and the "other" texts, which are only kept if
        /// "other" is selected.
        /// </summary>
        private static void ApplyFormValues(Project project, int? centrumsId, string? petName, int projectId,
            IEnumerable<LegalBasis> legalBasis, IEnumerable<Financiation> financiation, IEnumerable<Scope> scope, IEnumerable<ProjectKind> projectKind)
        {
            project.PetName = petName?.ToLower();

            project.CentrumId = centrumsId == OtherCentrumId ? null : centrumsId;
            if (centrumsId != OtherCentrumId)
                project.CentrumOther = null;

            foreach (var value in legalBasis)
                project.LegalBasis.Add(MetaMapper.ToLegalBasis(value, projectId));
            foreach (var value in financiation)
                project.Financiation.Add(MetaMapper.ToFinanciation(value, projectId));
            foreach (var value in scope)
                project.Scope.Add(MetaMapper.ToScope(value, projectId));
            foreach (var value in projectKind)
                project.ProjectKind.Add(MetaMapper.ToProjectKind(value, projectId));

            if (!legalBasis.Contains(LegalBasis.Other))
                project.LegalBasisOther = null;
            if (!financiation.Contains(Financiation.Other))
                project.FinanciationOther = null;
            if (!scope.Contains(Scope.Other))
                project.ScopeOther = null;
            if (!projectKind.Contains(ProjectKind.Other))
                project.ProjectKindOther = null;
        }

        // Views

        [MapperIgnoreTarget(nameof(BaseProjectViewModel.Actions))]
        [MapProperty(nameof(Project.PetName), nameof(BaseProjectViewModel.PetName), Use = nameof(Text))]
        public static partial BaseProjectViewModel ToBaseProject(Project project);

        [MapperIgnoreTarget(nameof(DetailsProjectAttachmentViewModel.Actions))]
        [MapProperty(nameof(Project.PetName), nameof(DetailsProjectAttachmentViewModel.PetName), Use = nameof(Text))]
        [MapPropertyFromSource(nameof(DetailsProjectAttachmentViewModel.Attachments), Use = nameof(ProjectAttachments))]
        [MapPropertyFromSource(nameof(DetailsProjectAttachmentViewModel.ImportedAttachments), Use = nameof(ImportedAttachments))]
        public static partial DetailsProjectAttachmentViewModel ToProjectAttachments(Project project);

        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.Actions))]
        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.IsAccessable))]
        [MapProperty(nameof(Project.PetName), nameof(InDepthProjectViewModel.PetName), Use = nameof(Text))]
        [MapProperty(nameof(Project.Superior), nameof(InDepthProjectViewModel.Superior), Use = nameof(Text))]
        [MapProperty(nameof(Project.StudyCode), nameof(InDepthProjectViewModel.StudyCode), Use = nameof(Text))]
        [MapProperty(nameof(Project.CentrumOther), nameof(InDepthProjectViewModel.CentrumOther), Use = nameof(Text))]
        [MapProperty(nameof(Project.Position), nameof(InDepthProjectViewModel.Position), Use = nameof(Text))]
        [MapProperty(nameof(Project.Description), nameof(InDepthProjectViewModel.Description), Use = nameof(Text))]
        [MapProperty(nameof(Project.InternalComment), nameof(InDepthProjectViewModel.InternalComment), Use = nameof(Text))]
        [MapPropertyFromSource(nameof(InDepthProjectViewModel.Centrum), Use = nameof(CentrumName))]
        [MapPropertyFromSource(nameof(InDepthProjectViewModel.LastStatusChangeDate), Use = nameof(LastStatusChangeDate))]
        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.DescriptionFiles))]
        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.EthicsCommitteeFiles))]
        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.ProposalPdfFiles))]
        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.FeasibilityQueryFiles))]
        [MapperIgnoreTarget(nameof(InDepthProjectViewModel.DataRequestDescriptionFiles))]
        [MapProperty(nameof(Project.Assigned), nameof(InDepthProjectViewModel.IsAssigned))]
        [MapPropertyFromSource(nameof(InDepthProjectViewModel.MessagesCount), Use = nameof(MessagesCount))]
        [MapPropertyFromSource(nameof(InDepthProjectViewModel.PrimaryCoordinatorFullname), Use = nameof(PrimaryCoordinatorName))]
        [MapPropertyFromSource(nameof(InDepthProjectViewModel.SecondaryCoordinatorFullName), Use = nameof(SecondaryCoordinatorName))]
        private static partial InDepthProjectViewModel MapInDepthProject(Project project);

        public static InDepthProjectViewModel ToInDepthProject(Project project) => WithFiles(MapInDepthProject(project), project);

        /// <summary>The files of the detail views, by type (the overview does not show them).</summary>
        private static T WithFiles<T>(T model, Project project) where T : InDepthProjectViewModel
        {
            model.DescriptionFiles = FilesOf(project, FileType.ProjectDescription).Select(ToFile).ToList();
            model.EthicsCommitteeFiles = FilesOf(project, FileType.EthicsCommittee).Select(ToFile).ToList();
            model.ProposalPdfFiles = FilesOf(project, FileType.ProposalPdf).Select(ToFile).ToList();
            model.FeasibilityQueryFiles = FilesOf(project, FileType.FeasibilityQuery).Select(ToFile).ToList();
            model.DataRequestDescriptionFiles = FilesOf(project, FileType.DataRequestDescription).Select(ToFile).ToList();
            return model;
        }

        /// <summary>The project overview; access and deletion depend on the current user.</summary>
        public static List<IndexProjectViewModel> ToIndexProjects(IEnumerable<Project> projects, string currentUserEmail)
            => projects.Select(p => ToIndexProject(p, currentUserEmail)).ToList();

        public static IndexProjectViewModel ToIndexProject(Project project, string currentUserEmail)
        {
            var model = MapIndexProject(project);
            // the requester always sees their projects
            model.IsAccessable = !project.Assigned
                || project.Coordinators.Append(project.Requester).Any(u => u != null && u.Email.Equals(currentUserEmail));
            // only a draft that was never submitted can be deleted (P2), same rule as DeleteProject
            model.Isdeletable = !project.WasSubmitted
                && project.Requester.Email.Equals(currentUserEmail);
            return model;
        }

        // only the values of the list: no metadata, files or requests are read (each would be loaded per project)
        [MapperIgnoreTarget(nameof(IndexProjectViewModel.IsAccessable))]
        [MapperIgnoreTarget(nameof(IndexProjectViewModel.Isdeletable))]
        [MapProperty(nameof(Project.CentrumOther), nameof(IndexProjectViewModel.CentrumOther), Use = nameof(Text))]
        [MapPropertyFromSource(nameof(IndexProjectViewModel.Centrum), Use = nameof(CentrumName))]
        [MapPropertyFromSource(nameof(IndexProjectViewModel.LastStatusChangeDate), Use = nameof(LastStatusChangeDate))]
        [MapPropertyFromSource(nameof(IndexProjectViewModel.RequesterPersonFullName), Use = nameof(RequesterName))]
        private static partial IndexProjectViewModel MapIndexProject(Project project);

        [MapperIgnoreTarget(nameof(AssignCoordinatorsProjectViewModel.Actions))]
        [MapValue(nameof(AssignCoordinatorsProjectViewModel.SelectedPrimaryCoordinatorID), 0)]
        [MapValue(nameof(AssignCoordinatorsProjectViewModel.SelectedSecondaryCoordinatorID), 0)]
        [MapperIgnoreTarget(nameof(AssignCoordinatorsProjectViewModel.Coordinator))]
        [MapProperty(nameof(Project.PetName), nameof(AssignCoordinatorsProjectViewModel.PetName), Use = nameof(Text))]
        public static partial AssignCoordinatorsProjectViewModel ToAssignCoordinators(Project project);

        [MapPropertyFromSource(nameof(DetailsProjectRequesterViewModel.PersonFullName), Use = nameof(RequesterName))]
        [MapPropertyFromSource(nameof(DetailsProjectRequesterViewModel.PersonEmail), Use = nameof(RequesterEmail))]
        [MapPropertyFromSource(nameof(DetailsProjectRequesterViewModel.PersonTelephoneNumber), Use = nameof(RequesterTelephoneNumber))]
        [MapPropertyFromSource(nameof(DetailsProjectRequesterViewModel.Centrum), Use = nameof(CentrumName))]
        [MapPropertyFromSource(nameof(DetailsProjectRequesterViewModel.IsServicePrincipal), Use = nameof(RequesterIsServicePrincipal))]
        [MapProperty(nameof(Project.Position), nameof(DetailsProjectRequesterViewModel.PositionName), Use = nameof(Text))]
        [MapProperty(nameof(Project.Superior), nameof(DetailsProjectRequesterViewModel.Superior), Use = nameof(Text))]
        [MapProperty(nameof(Project.SuperiorEmail), nameof(DetailsProjectRequesterViewModel.SuperiorEmail), Use = nameof(Text))]
        [MapProperty(nameof(Project.CentrumOther), nameof(DetailsProjectRequesterViewModel.CentrumOther), Use = nameof(Text))]
        public static partial DetailsProjectRequesterViewModel ToProjectRequester(Project project);

        [IncludeMappingConfiguration(nameof(MapInDepthProject))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.Data), Use = nameof(DataRequests))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.ProjectAttachments), Use = nameof(ProjectAttachmentList))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.VotesCluster), Use = nameof(VotesCluster))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.Requester), Use = nameof(ToProjectRequester))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.Materials), Use = nameof(MaterialRequests))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.SampleLists), Use = nameof(MaterialListRequests))]
        [MapPropertyFromSource(nameof(DetailsProjectViewModel.Timeline), Use = nameof(OrderedTimeline))]
        private static partial DetailsProjectViewModel MapProjectDetails(Project project);

        public static DetailsProjectViewModel ToProjectDetails(Project project) => WithFiles(MapProjectDetails(project), project);

        // Helpers. Navigation properties may not be loaded; as before, a missing one yields null or 0.
        // Some view model texts are declared non-nullable but receive null.

        [UserMapping(Default = false)]
        private static string Text(string? text) => text!;

        [UserMapping(Default = false)]
        private static Person SamePerson(Person? person) => person!;

        private static LegalBasis ToLegalBasis(ProjectLegalBasis meta) => meta.MetaDate;
        private static Financiation ToFinanciation(ProjectFinanciation meta) => meta.MetaDate;
        private static Scope ToScope(ProjectScope meta) => meta.MetaDate;
        private static ProjectKind ToProjectKind(PProjectKind meta) => meta.MetaDate;

        private static IEnumerable<PAPFile> FilesOf(Project project, FileType type) => project.Files.Where(x => x.FileType == type);

        private static List<string> EthicsCommitteeFileNames(Project project)
            => FilesOf(project, FileType.EthicsCommittee).Select(x => x.FileName).ToList();

        private static List<string> DescriptionFileNames(Project project)
            => FilesOf(project, FileType.ProjectDescription).Select(x => x.FileName).ToList();

        private static string? ProposalPdfFileName(Project project)
            => FilesOf(project, FileType.ProposalPdf).Select(x => x.FileName).FirstOrDefault();


        private static IEnumerable<AttachmentViewModel> ProjectAttachments(Project project)
            => FilesOf(project, FileType.ProjectAttachment).Select(ToAttachment).ToList();

        private static List<AttachmentViewModel> ProjectAttachmentList(Project project)
            => FilesOf(project, FileType.ProjectAttachment).Select(ToAttachment).ToList();

        private static IEnumerable<AttachmentViewModel> ImportedAttachments(Project project)
            => project.Files
                .Where(x => x.FileType == FileType.FeasibilityQuery || x.FileType == FileType.DataRequestDescription)
                .OrderBy(x => x.FileType)
                .Select(ToAttachment).ToList();

        private static int? CentrumId(Project project) => project.Centrum?.ID;

        private static string CentrumName(Project project) => project.Centrum?.Name!;

        private static bool RequesterIsServicePrincipal(Project project) => project.Requester?.PrincipalType == PrincipalType.ServicePrincipal;

        private static string RequesterName(Project project) => project.Requester?.FullName!;

        private static string RequesterEmail(Project project) => project.Requester?.Email!;

        private static string RequesterTelephoneNumber(Project project) => project.Requester?.TelephoneNumber!;

        private static string PrimaryCoordinatorName(Project project) => project.PrimaryCoordinator?.FullName!;

        private static string SecondaryCoordinatorName(Project project) => project.SecondaryCoordinator?.FullName!;

        private static DateTimeOffset LastStatusChangeDate(Project project)
            => project.LatestTimelineEntry != null ? project.LatestTimelineEntry.CreationDate : project.DateCreated;

        private static int MessagesCount(Project project) => project.Messages.Count();

        private static List<IndexDataRequestViewModel> DataRequests(Project project)
            => project.DataRequests.Select(MaterialMapper.ToIndexDataRequest).ToList();

        private static List<IndexMaterialRequestViewModel> MaterialRequests(Project project)
            => project.MaterialRequests.Select(MaterialMapper.ToIndexMaterialRequest).ToList();

        private static List<IndexMaterialListRequestViewModel> MaterialListRequests(Project project)
            => project.MaterialListRequests.Select(MaterialMapper.ToIndexMaterialListRequest).ToList();

        private static List<KeyValuePair<DateTimeOffset, List<ViewModels.Committee.VoteViewModel>>> VotesCluster(Project project)
            => CommitteeMapper.VotesCluster(project);

        private static List<ProjectTimelineViewModel> OrderedTimeline(Project project)
            => project.Timeline.OrderBy(t => t.CreationDate).Select(ToTimeline).ToList();
    }
}
