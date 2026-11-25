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

using System.Security.Claims;

namespace PAP.Web.Services.BackgroundServices
{
    public class BackgroundExecutionContextAccessor : IBackgroundExecutionContextAccessor
    {
        private static readonly AsyncLocal<ClaimsPrincipal?> PrincipalSlot = new();
        private static readonly AsyncLocal<string?> TenantSlot = new();

        public ClaimsPrincipal? Principal
        {
            get => PrincipalSlot.Value;
            set => PrincipalSlot.Value = value;
        }

        public string? TenantId
        {
            get => TenantSlot.Value;
            set => TenantSlot.Value = value;
        }

        public IDisposable BeginScope(ClaimsPrincipal principal, string tenantId)
        {
            var oldPrincipal = Principal;
            var oldTenant = TenantId;

            Principal = principal;
            TenantId = tenantId;

            return new ResetScope(this, oldPrincipal, oldTenant);
        }

        private sealed class ResetScope : IDisposable
        {
            private readonly BackgroundExecutionContextAccessor _accessor;
            private readonly ClaimsPrincipal? _oldPrincipal;
            private readonly string? _oldTenant;

            public ResetScope(
                BackgroundExecutionContextAccessor accessor,
                ClaimsPrincipal? oldPrincipal,
                string? oldTenant)
            {
                _accessor = accessor;
                _oldPrincipal = oldPrincipal;
                _oldTenant = oldTenant;
            }

            public void Dispose()
            {
                _accessor.Principal = _oldPrincipal;
                _accessor.TenantId = _oldTenant;
            }
        }
    }
}
