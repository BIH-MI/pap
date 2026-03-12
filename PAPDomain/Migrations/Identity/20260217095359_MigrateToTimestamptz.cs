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

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class MigrateToTimestamptz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var columns = new[] {
                "UpdatedAt",
                "LastPasswordChangedDate",
                "LastLoginDate",
                "LastActivityDate",
                "DateCreated"
            };

            foreach (var column in columns)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""User"" 
                ALTER COLUMN ""{column}"" TYPE timestamp with time zone 
                USING (""{column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var columns = new[] {
                "UpdatedAt",
                "LastPasswordChangedDate",
                "LastLoginDate",
                "LastActivityDate",
                "DateCreated"
            };

            foreach (var column in columns)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""User"" 
                ALTER COLUMN ""{column}"" TYPE timestamp without time zone 
                USING (""{column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }
    }
}
