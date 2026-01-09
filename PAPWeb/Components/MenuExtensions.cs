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

namespace PAP.Web.Components
{
    public static class MenuExtensions
    {
        public static MenuModel AddChild(this MenuModel father, MenuModel child)
        {
            if (child.SortOrder == 0)
            {
                child.SortOrder = father.Children.Keys.Max() + 1;
            }

            child.Father = father;
            father.Children.Add(child.SortOrder, child);
            father.BadgeCount += child.BadgeCount;
            return father;
        }

        public static SortedDictionary<int, MenuModel> AddMenuItem(this SortedDictionary<int, MenuModel> menu, MenuModel menuItem)
        {
            if (menuItem.SortOrder == 0)
            {
                menuItem.SortOrder = menu.Keys.Max() + 1;
            }

            menu.Add(menuItem.SortOrder, menuItem);
            return menu;
        }

        public static MenuModel RequirePermission(this MenuModel model, string permission)
        {
            model.SetPermission(permission);
            return model;
        }
    }
}