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
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Material;
using Riok.Mapperly.Abstractions;

namespace PAP.Web.Models.Mappers
{
    /// <summary>Material, material list and data requests of a project.</summary>
    [Mapper]
    public static partial class MaterialMapper
    {
        // Select lists

        public static Dictionary<string, int> DiseaseOptions(IEnumerable<Disease> diseases)
            => SelectOptions.Of(diseases, d => d.Name + "-" + d.Description, d => d.ID);

        public static Dictionary<string, int> MaterialOptions(IEnumerable<Material> materials)
            => SelectOptions.Of(materials, m => m.Description, m => m.ID);

        public static Dictionary<string, int> QuantityOptions(IEnumerable<Quantity> quantities)
            => SelectOptions.Of(quantities, q => q.Name, q => q.Id);

        // Material requests

        [MapProperty(nameof(MaterialRequest.ID), nameof(MaterialRequestViewModel.RequestId))]
        [MapProperty(nameof(MaterialRequest.Status), nameof(MaterialRequestViewModel.Status), Use = nameof(StatusText))]
        [MapPropertyFromSource(nameof(MaterialRequestViewModel.AliquotUnitName), Use = nameof(AliquotUnitName))]
        [MapPropertyFromSource(nameof(MaterialRequestViewModel.MaterialName), Use = nameof(MaterialName))]
        [MapPropertyFromSource(nameof(MaterialRequestViewModel.MaterialDescription), Use = nameof(MaterialDescription))]
        [MapPropertyFromSource(nameof(MaterialRequestViewModel.DiseaseName), Use = nameof(DiseaseName))]
        [MapPropertyFromSource(nameof(MaterialRequestViewModel.DiseaseDescription), Use = nameof(DiseaseDescription))]
        [MapProperty(nameof(MaterialRequest.MaterialOther), nameof(MaterialRequestViewModel.MaterialOther), Use = nameof(NullableText))]
        public static partial MaterialRequestViewModel ToMaterialRequest(MaterialRequest request);

        [IncludeMappingConfiguration(nameof(ToMaterialRequest))]
        [MapPropertyFromSource(nameof(IndexMaterialRequestViewModel.ProjectName), Use = nameof(ProjectName))]
        [MapPropertyFromSource(nameof(IndexMaterialRequestViewModel.ProjectID), Use = nameof(ProjectId))]
        public static partial IndexMaterialRequestViewModel ToIndexMaterialRequest(MaterialRequest request);

        public static List<CreateMateriaListViewModel> ToCreateMaterialList(IEnumerable<MaterialRequest> requests)
            => requests.Select(ToCreateMaterialListEntry).ToList();

        [IncludeMappingConfiguration(nameof(ToMaterialRequest))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.Added))]
        [MapPropertyFromSource(nameof(CreateMateriaListViewModel.SelectedDiseaseID), Use = nameof(DiseaseId))]
        [MapPropertyFromSource(nameof(CreateMateriaListViewModel.SelectedMaterialID), Use = nameof(MaterialId))]
        [MapPropertyFromSource(nameof(CreateMateriaListViewModel.SelectedAliquotUnitID), Use = nameof(QuantityId))]
        public static partial CreateMateriaListViewModel ToCreateMaterialListEntry(MaterialRequest request);

        /// <summary>
        /// A material request from the list of the creation form. The material is referenced by its id; disease and
        /// aliquot unit are set by the caller. An unknown status text results in the first status (Created).
        /// </summary>
        public static MaterialRequest FromCreateMaterialList(CreateMateriaListViewModel model)
        {
            var request = new MaterialRequest
            {
                ID = model.RequestId,
                Status = StatusFromText(model.Status),
                DateCreated = model.DateCreated,
                Material = new Material { ID = model.SelectedMaterialID, Name = model.MaterialName, Description = model.MaterialDescription },
            };
            // values missing in the form keep the defaults of the new request
            if (model.Comment != null) request.Comment = model.Comment;
            if (model.NumCases != null) request.NumCases = model.NumCases;
            if (model.NumSamples != null) request.NumSamples = model.NumSamples;
            if (model.AliquotAmount != null) request.AliquotAmount = model.AliquotAmount;
            if (model.MaterialOther != null) request.MaterialOther = model.MaterialOther;
            return request;
        }

        /// <summary>Takes over the list of already added materials of the creation form.</summary>
        [MapProperty(nameof(CreateMaterialViewModel.ID), nameof(CreateMateriaListViewModel.RequestId))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.Added))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.DateCreated))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.Status))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.DiseaseName))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.DiseaseDescription))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.MaterialName))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.MaterialDescription))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.SelectedDiseaseID))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.SelectedMaterialID))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.SelectedAliquotUnitID))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.NumCases))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.NumSamples))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.AliquotAmount))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.AliquotUnitName))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.Comment))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.MaterialOther))]
        public static partial CreateMateriaListViewModel FromCreateMaterial(CreateMaterialViewModel model);

        /// <summary>A new entry of the material list from the creation form; free text only for "other material".</summary>
        [MapValue(nameof(CreateMateriaListViewModel.Status), Use = nameof(CreatedStatusText))]
        [MapPropertyFromSource(nameof(CreateMateriaListViewModel.MaterialOther), Use = nameof(MaterialOtherIfSelected))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.Added))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.DateCreated))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.DiseaseName))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.DiseaseDescription))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.MaterialName))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.MaterialDescription))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.RequestId))]
        [MapperIgnoreTarget(nameof(CreateMateriaListViewModel.AliquotUnitName))]
        public static partial CreateMateriaListViewModel FromCreateMaterialForm(CreateMaterialFormViewModel model);

        // Material list requests (uploaded sample file)

        [MapProperty(nameof(MaterialListRequest.ID), nameof(MaterialListRequestViewModel.RequestId))]
        [MapProperty(nameof(MaterialListRequest.Status), nameof(MaterialListRequestViewModel.Status), Use = nameof(StatusText))]
        [MapPropertyFromSource(nameof(MaterialListRequestViewModel.SampleFileName), Use = nameof(SampleFileName))]
        [MapperIgnoreTarget(nameof(MaterialListRequestViewModel.SampleFile))]
        public static partial MaterialListRequestViewModel ToMaterialListRequest(MaterialListRequest request);

        [IncludeMappingConfiguration(nameof(ToMaterialListRequest))]
        [MapPropertyFromSource(nameof(IndexMaterialListRequestViewModel.ProjectName), Use = nameof(ProjectName))]
        [MapPropertyFromSource(nameof(IndexMaterialListRequestViewModel.ProjectID), Use = nameof(ProjectId))]
        public static partial IndexMaterialListRequestViewModel ToIndexMaterialListRequest(MaterialListRequest request);

        // Data requests

        [MapProperty(nameof(DataRequest.ID), nameof(DataRequestViewModel.RequestId))]
        [MapProperty(nameof(DataRequest.Status), nameof(DataRequestViewModel.Status), Use = nameof(StatusText))]
        [MapPropertyFromSource(nameof(DataRequestViewModel.ProjectId), Use = nameof(ProjectId))]
        public static partial DataRequestViewModel ToDataRequest(DataRequest request);

        [IncludeMappingConfiguration(nameof(ToDataRequest))]
        [MapPropertyFromSource(nameof(IndexDataRequestViewModel.ProjectName), Use = nameof(ProjectName))]
        [MapPropertyFromSource(nameof(IndexDataRequestViewModel.ProjectID), Use = nameof(ProjectId))]
        public static partial IndexDataRequestViewModel ToIndexDataRequest(DataRequest request);

        /// <summary>
        /// The data request of the edit form. The project is referenced by its id only; the status must be the name of
        /// a <see cref="RequestStatus"/> value.
        /// </summary>
        public static DataRequest FromDataRequest(DataRequestViewModel model, int dataRequestId)
        {
            var request = MapDataRequest(model);
            request.Project = new Project { ID = model.ProjectId };
            foreach (var category in model.DataCategory)
                request.DataCategory.Add(MetaMapper.ToDataCategory(category, dataRequestId));
            return request;
        }

        [MapProperty(nameof(DataRequestViewModel.RequestId), nameof(DataRequest.ID))]
        [MapProperty(nameof(DataRequestViewModel.Status), nameof(DataRequest.Status), Use = nameof(StatusFromName))]
        [MapperIgnoreSource(nameof(DataRequestViewModel.ProjectId))]
        [MapperIgnoreSource(nameof(DataRequestViewModel.DataCategory))]
        [MapperIgnoreTarget(nameof(DataRequest.Project))]
        [MapperIgnoreTarget(nameof(DataRequest.DataCategory))]
        private static partial DataRequest MapDataRequest(DataRequestViewModel model);

        // Helpers

        private static Category ToCategory(DataCategory category) => category.MetaDate;

        [UserMapping(Default = false)]
        private static string StatusText(RequestStatus status) => status.GetDisplayName();

        private static RequestStatus StatusFromText(string? text)
            => Enum.GetValues<RequestStatus>().FirstOrDefault(e => e.GetDisplayName().Equals(text));

        /// <summary>
        /// The status by its name. A new request has no status yet; an empty name gives the default value, as AutoMapper
        /// did (the controller sets the status afterwards).
        /// </summary>
        [UserMapping(Default = false)]
        private static RequestStatus StatusFromName(string? name)
            => string.IsNullOrEmpty(name) ? default : Enum.Parse<RequestStatus>(name);

        private static string CreatedStatusText() => RequestStatus.Created.GetDisplayName();

        private static string AliquotUnitName(MaterialRequest request) => request.Quantity != null ? request.Quantity.Name : string.Empty;

        private static int? DiseaseId(MaterialRequest request) => request.Disease?.ID;

        private static int? QuantityId(MaterialRequest request) => request.Quantity?.Id;

        private static string MaterialOtherIfSelected(CreateMaterialFormViewModel model)
            => model.SelectedMaterialID == int.MaxValue ? model.MaterialOther! : null!;

        // Navigation properties are declared non-nullable but may not be loaded; as before, a missing one yields
        // null or 0 instead of an exception. Some view model texts are declared non-nullable but receive null.

        [UserMapping(Default = false)]
        private static string NullableText(string? text) => text!;

        private static string MaterialName(MaterialRequest request) => request.Material?.Name!;

        private static string MaterialDescription(MaterialRequest request) => request.Material?.Description!;

        private static int MaterialId(MaterialRequest request) => request.Material?.ID ?? 0;

        private static string? DiseaseName(MaterialRequest request) => request.Disease?.Name;

        private static string DiseaseDescription(MaterialRequest request) => request.Disease?.Description!;

        private static string SampleFileName(MaterialListRequest request) => request.File?.FileName!;

        private static string ProjectName(Request request) => request.Project?.Name!;

        private static int ProjectId(Request request) => request.Project?.ID ?? 0;
    }
}
