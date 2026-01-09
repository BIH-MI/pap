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

namespace PAP.Web.Extensions
{
    public static class OperationOptionExtensions
    {
        public const string DATAREQUESTID = "DataRequestId";
        public const string PROJECTID = "ProjectId";

        private static int GetId(IMappingOperationOptions options, string key)
        {
            if (options.Items.ContainsKey(key) && options.Items[key] is int value)
            {
                return value;
            }

            return 0;
        }

        public static int GetRequestId(this IMappingOperationOptions options)
        {
            return GetId(options, DATAREQUESTID);
        }

        public static void SetRequestId(this IMappingOperationOptions options, int requestId = 0)
        {
            options.Items[DATAREQUESTID] = requestId;
        }

        public static int GetProjectId(this IMappingOperationOptions options)
        {
            return GetId(options, PROJECTID);
        }

        public static void SetProjectId(this IMappingOperationOptions options, int projectId = 0)
        {
            options.Items[PROJECTID] = projectId;
        }
    }
}