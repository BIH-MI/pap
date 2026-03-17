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

using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Request;
using PAP.Web.Shared.Common;
using System.Threading;
using Project = PAP.Domain.Models.PAP.Request.Project;
using UserModels = PAP.Domain.Models.PAP.User;

namespace PAP.Web.Shared.Requests
{
    public class RequestStore : StoreBase<PAPContext>
    {
        private DbSet<Project> Projects => Context.Set<Project>();
        private DbSet<Disease> Diseases => Context.Set<Disease>();
        private DbSet<Material> Materials => Context.Set<Material>();
        private DbSet<MaterialRequest> MaterialRequests => Context.Set<MaterialRequest>();
        private DbSet<MaterialListRequest> MaterialListRequests => Context.Set<MaterialListRequest>();
        private DbSet<Quantity> Quantities => Context.Set<Quantity>();
        private DbSet<DataRequest> DataRequests => Context.Set<DataRequest>();
        private DbSet<DataAbstraction> DataAbstractions => Context.Set<DataAbstraction>();

        public async Task<List<Disease>> GetDiseasesAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Diseases.ToListAsync(cancellationToken);
        }

        public async Task<List<Material>> GetMaterialsAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Materials.ToListAsync(cancellationToken);
        }

        public async Task<Disease> GetDiseaseAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Diseases.FindAsync([id], cancellationToken: cancellationToken);
        }

        public async Task<Material> GetMaterialAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await Materials.FindAsync([id], cancellationToken: cancellationToken);
        }

        public async Task<List<DataRequest>> GetDataRequestsForProjectAsync(int projectId, CancellationToken cancellationToken = default, params RequestStatus[] status)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var query = DataRequests.Where(r => r.Project != null && r.Project.ID == projectId);

            if (status != null && status.Length > 0)
            {
                query = query.Where(r => status.Contains(r.Status));
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<int> DeleteMaterialListRequestAsync(int materialListRequest, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var req = await MaterialListRequests.FirstOrDefaultAsync(r => r.ID == materialListRequest, cancellationToken: cancellationToken);
            if (req != null) MaterialListRequests.Remove(req);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<List<MaterialListRequest>> GetMaterialListRequestsForProjectAsync(int projectId, CancellationToken cancellationToken = default, params RequestStatus[] status)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var query = MaterialListRequests.Where(r => r.Project != null && r.Project.ID == projectId);

            if (status != null && status.Length > 0)
            {
                query = query.Where(r => status.Contains(r.Status));
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<int> AddMaterialListRequestAsync(int id, MaterialListRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var p = await Projects.FindAsync([id, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(id));
            p.MaterialListRequests.Add(request);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<List<MaterialRequest>> GetMaterialRequestsForProjectAsync(int projectId, CancellationToken cancellationToken = default, params RequestStatus[] status)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var query = MaterialRequests.Where(r => r.Project != null && r.Project.ID == projectId);

            if (status != null && status.Length > 0)
            {
                query = query.Where(r => status.Contains(r.Status));
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<MaterialRequest> GetMaterialRequestsByIdAsync(int materialRequest, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            return await MaterialRequests.Where(r => r.ID == materialRequest).FirstOrDefaultAsync(cancellationToken: cancellationToken);
        }

        public async Task<int> DeleteMaterialRequestsByIdAsync(int materialRequest, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var req = await MaterialRequests.Where(r => r.ID == materialRequest).FirstOrDefaultAsync(cancellationToken: cancellationToken);
            if (req != null) MaterialRequests.Remove(req);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddMaterialRequestAsync(int id, MaterialRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var p = await Projects.FindAsync([id, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(id));
            p.MaterialRequests.Add(request);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddDataRequestAsync(int projectId, DataRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var p = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(projectId));
            p.DataRequests.Add(request);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> UpdateDataRequestAsync(int projectId, DataRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var p = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(projectId));
            var r = p.DataRequests.SingleOrDefault(r => r.ID == request.ID) ?? throw new ArgumentNullException(nameof(request));

            r.Status = request.Status;
            r.DataDescription = request.DataDescription;
            r.CTONo = request.CTONo;
            r.Comment = request.Comment;
            r.HpcRequired = request.HpcRequired;

            r.DataCategory.Clear();
            r.DataCategory = request.DataCategory;

            r.DataProtection = request.DataProtection;

            // r.EthicsApplication = request.EthicsApplication;
            r.Pseudonymization = request.Pseudonymization;

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddMaterialAbstractionAsync(int projectId, MaterialAbstraction abstraction, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var p = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(projectId));

            // abstraction.ID = 0;
            p.MaterialAbstractions.Add(abstraction);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddDataAbstractionAsync(int projectId, DataAbstraction abstraction, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ThrowIfDisposed();

            var p = await Projects.FindAsync([projectId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(projectId));

            abstraction.Project = p;
            abstraction.ID = 0;
            await DataAbstractions.AddAsync(abstraction, cancellationToken);

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> SetMaterialRequestStatusAsync(int materialRequestId, RequestStatus status, CancellationToken cancellationToken = default)
        {
            var request = await MaterialRequests.FindAsync([materialRequestId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(materialRequestId));
            request.Status = status;

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> SetMaterialListRequestStatusAsync(int materialListRequestId, RequestStatus status, CancellationToken cancellationToken = default)
        {
            var request = await MaterialListRequests.FindAsync([materialListRequestId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(materialRequestId));
            request.Status = status;

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<int> SetDataRequestStatusAsync(int dataRequestId, RequestStatus status, CancellationToken cancellationToken = default)
        {
            var request = await DataRequests.FindAsync([dataRequestId, cancellationToken], cancellationToken: cancellationToken) ?? throw new ArgumentNullException(nameof(dataRequestId));
            request.Status = status;

            return await SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Quantity>> GetAliquotUnitsAsync()
        {
            return await Quantities.ToListAsync();
        }

        public async Task<Quantity?> GetAliquotUnitAsync(int Id)
        {
            return await Quantities.FindAsync(Id);
        }
    }
}