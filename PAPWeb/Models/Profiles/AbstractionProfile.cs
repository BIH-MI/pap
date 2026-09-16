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
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Models.ViewModels.Abstraction;
using PAP.Web.Models.ViewModels.Material;

namespace PAP.Web.Models.Profiles
{
    public class AbstractionProfile : Profile
    {
        public AbstractionProfile()
        {
            CreateMap<MaterialAbstraction, MaterialAbstractionViewModel>()
                .ForMember(dest => dest.RequesterComment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.DiseaseName, opt => opt.MapFrom(src => src.Disease != null ? src.Disease.Name : null))
                ;

            CreateMap<Project, DataAbstractionViewModel>()
                .ForMember(dest => dest.ProjectId, opt => opt.MapFrom(src => src.ID))
                .ForMember(dest => dest.DataDescription, opt => opt.MapFrom(src => src.DataRequests.Any() ? src.DataRequests.Last().DataDescription : string.Empty))
                .ForMember(dest => dest.RequesterComment, opt => opt.MapFrom(src => src.DataRequests.Any() ? src.DataRequests.Last().Comment : string.Empty))
                ;

            CreateMap<Project, IndexAbstractionViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.Abstractions, opt => opt.MapFrom(src => src.MaterialAbstractions))
                .ForMember(dest => dest.ReportFileID, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.AbstractionReport)
                            .Select(x => x.ID)
                            .Cast<int?>()
                            .FirstOrDefault()))
                .ForMember(dest => dest.ReportFileName, opt => opt.MapFrom(
                        src => src.Files.Where(x => x.FileType == FileType.AbstractionReport)
                            .Select(x => x.FileName)
                            .FirstOrDefault()))
                            ;

            CreateMap<MaterialAbstraction, CreateMateriaListViewModel>()
                .ForMember(dest => dest.SelectedDiseaseID, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedMaterialID, opt => opt.Ignore())
                .ForMember(dest => dest.Added, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.RequestId, opt => opt.Ignore())
                .ForMember(dest => dest.AliquotUnitName, opt => opt.Ignore())
                .ForMember(dest => dest.SelectedAliquotUnitID, opt => opt.Ignore())
                .ForMember(dest => dest.MaterialOther, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<DataAbstractionViewModel, DataAbstraction>()
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.RequesterComment))
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.ProjectId))
                .ForMember((dest) => dest.Project, opt => opt.Ignore())
                .ReverseMap()
                ;
        }
    }
}
