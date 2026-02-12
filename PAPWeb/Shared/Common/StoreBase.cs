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

using Microsoft.EntityFrameworkCore;

namespace PAP.Web.Shared.Common
{
    public class StoreBase<TContext> : DisposableBase<TContext>
        where TContext : DbContext
    {
        public TContext Context { get; init; }

        protected StoreBase()
        {
        }

        protected async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await Context.SaveChangesAsync(cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposed || Context is null)
                return;

            if (disposing)
            {
                Context.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}