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

using System.Collections.Concurrent;

namespace PAP.Web.Shared.Authorization.Access
{
    /// <summary>
    /// Generation counters for the cached effective access (single application instance, in-memory).
    /// A cache entry is only valid for the generations it was read with; incrementing makes it unreachable.
    /// </summary>
    public class AccessCacheInvalidator
    {
        private long _global;
        private readonly ConcurrentDictionary<string, long> _users = new(StringComparer.Ordinal);

        public long GlobalGeneration => Interlocked.Read(ref _global);

        public long UserGeneration(string userId) => _users.TryGetValue(userId, out var generation) ? generation : 0;

        /// <summary>Role definitions or role permissions changed: affects many users.</summary>
        public void InvalidateAll() => Interlocked.Increment(ref _global);

        public void InvalidateUser(string userId) => _users.AddOrUpdate(userId, 1, (_, generation) => generation + 1);
    }
}
