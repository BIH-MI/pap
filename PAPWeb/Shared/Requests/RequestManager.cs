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

using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Projects;
using System.Collections.Generic;

namespace PAP.Web.Shared.Requests
{
    public class RequestManager(ProjectManager projectManager, IServiceScopeFactory scopeFactory = null) : ManagerBase<PAPContext, RequestStore>(scopeFactory)
    {
        private readonly ProjectManager _projectManager = projectManager;

        public async Task<List<Material>> GetMaterialsAsync()
        {
            return await Store.GetMaterialsAsync();
        }

        public async Task<List<Disease>> GetDiseasesAsync()
        {
            return await Store.GetDiseasesAsync();
        }

        public async Task<Material> GetMaterialAsync(int id)
        {
            return await Store.GetMaterialAsync(id);
        }

        public async Task<Disease> GetDiseaseAsync(int id)
        {
            return await Store.GetDiseaseAsync(id);
        }

        public async Task<List<DataRequest>> GetDataRequestsForProjectAsync(int projectId, params RequestStatus[] status)
        {
            return await Store.GetDataRequestsForProjectAsync(projectId, status: status);
        }
        public async Task<List<MaterialListRequest>> GetMaterialListRequestsForProjectAsync(int projectId, params RequestStatus[] status)
        {
            return await Store.GetMaterialListRequestsForProjectAsync(projectId, status: status);
        }

        public async Task<int> DeleteMaterialListRequestAsync(int materialListRequest)
        {
            return await Store.DeleteMaterialListRequestAsync(materialListRequest);
        }

        public async Task<List<MaterialRequest>> GetMaterialRequestsForProjectAsync(int projectId, params RequestStatus[] status)
        {
            return await Store.GetMaterialRequestsForProjectAsync(projectId, status: status);
        }

        public async Task<MaterialRequest> GetMaterialRequestsByIdAsync(int materialRequest)
        {
            return await Store.GetMaterialRequestsByIdAsync(materialRequest);
        }

        public async Task<int> DeleteMaterialRequestsByIdAsync(int materialRequest)
        {
            return await Store.DeleteMaterialRequestsByIdAsync(materialRequest);
        }
        public async Task<int> AddMaterialListRequestAsync(int projectId, MaterialListRequest request)
        {
            return await Store.AddMaterialListRequestAsync(projectId, request);
        }

        public async Task<int> AddMaterialRequestAsync(int projectId, MaterialRequest request)
        {
            return await Store.AddMaterialRequestAsync(projectId, request);
        }

        public async Task<int> AddDataRequestAsync(int projectId, DataRequest request)
        {
            return await Store.AddDataRequestAsync(projectId, request);
        }

        public async Task<int> UpdateDataRequestAsync(int projectId, DataRequest request)
        {
            return await Store.UpdateDataRequestAsync(projectId, request);
        }

        public async Task<int> AddMaterialAbstractionAsync(int projectId, MaterialAbstraction abstraction)
        {
            return await Store.AddMaterialAbstractionAsync(projectId, abstraction);
        }

        public async Task<int> AddDataAbstractionAsync(int projectId, DataAbstraction abstraction)
        {
            return await Store.AddDataAbstractionAsync(projectId, abstraction);
        }

        public async Task<int> SetMaterialRequestStatusAsync(int materialRequestId, RequestStatus status)
        {
            return await Store.SetMaterialRequestStatusAsync(materialRequestId, status);
        }

        public async Task<int> SetDataRequestStatusAsync(int dataRequestId, RequestStatus status)
        {
            return await Store.SetDataRequestStatusAsync(dataRequestId, status);
        }

        public async Task<List<Quantity>> GetAliquotUnitsAsync()
        {
            return await Store.GetAliquotUnitsAsync();
        }

        public async Task<Quantity?> GetAliquotUnitAsync(int id)
        {
            return await Store.GetAliquotUnitAsync(id);
        }

        /*
        public Task<Request> Create(Request request)
        {
            return Store.Create(request);
        }

        public Task<Request> Get(int requestId)
        {
            return Store.Get(requestId);
        }

        public async Task<Request> Update(Request request)
        {
            var dbRequest = await Get(request.Id);
            if (dbRequest.Definition == request.Definition
                && dbRequest.DecisionComment == request.DecisionComment
                && dbRequest.VotingResult == request.VotingResult)
            {
                return dbRequest;
            }

            dbRequest.Definition = request.Definition;
            dbRequest.DecisionComment = request.DecisionComment;
            dbRequest.VotingResult = request.VotingResult;

            return await Store.Update(dbRequest);
        }

        public async Task<Request> SetStatus(int requestId, RequestStatus status)
        {
            var (updated, request) = await Store.SetStatus(requestId, status);

            // if not updated or status is undecided, directly return
            if (!updated || request.Status == RequestStatus.Undecided) return request;

            var otherRequests = await Store.GetAllByProjectIdAsync(request.ProjectId);
            var allResolved = otherRequests.All(r => r.Status != RequestStatus.Undecided);
            if (allResolved)
            {
                // update project status if all requests are resolved
                await _projectManager.SetStatus(request.ProjectId, ProjectStatus.Active);
            }

            return request;
        }

        */
    }
}