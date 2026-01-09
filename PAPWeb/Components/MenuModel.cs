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

using PAP.Web.Shared.Claims;

namespace PAP.Web.Components
{
    public class MenuModel
    {
        public MenuModel()
        {
            Id = Guid.NewGuid().ToString();
            _permission = PAPClaimTypes.Permission;
        }

        public string Id { get; init; }
        public string Name { get; set; } = string.Empty;
        public bool IsDisabled { get; set; } = false;
        public bool HasPermisson { get { return _permission != PAPClaimTypes.Permission; } }
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public object Parameter { get; set; } = new();
        public int BadgeCount { get; set; }
        public bool Opened { get; set; } = false;
        public int SortOrder { get; set; }
        public virtual MenuModel? Father { get; set; }
        public virtual SortedDictionary<int, MenuModel> Children { get; set; } = new(new DuplicateKeyComparer<int>());

        private string _permission;
        public void SetPermission(string permission) { _permission = permission; }
        public string GetPermission() { return _permission; }
    }
}