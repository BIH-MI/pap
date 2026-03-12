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

using Microsoft.EntityFrameworkCore.Migrations;

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class MigrateToTimestamptz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var migrations = new (string Table, string Column)[]
            {
                ("Votes", "DateVoted"),
                ("Votes", "DateCreated"),
                ("Reminder", "DateCreated"),
                ("ProjectTimeline", "CreationDate"),
                ("Projects", "VoteDeadline"),
                ("Projects", "DateCreated"),
                ("Persons", "LastUpdated"),
                ("MaterialRequests", "DateCreated"),
                ("MaterialListRequests", "DateCreated"),
                ("MaterialAbstractions", "DateCreated"),
                ("Files", "UploadDate"),
                ("DataRequests", "DateCreated"),
                ("DataAbstractions", "DateCreated"),
                ("CommitteeComments", "DateCreated")
            };

            foreach (var m in migrations)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""{m.Table}"" 
                ALTER COLUMN ""{m.Column}"" TYPE timestamp with time zone 
                USING (""{m.Column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var migrations = new (string Table, string Column)[]
            {
                ("Votes", "DateVoted"),
                ("Votes", "DateCreated"),
                ("Reminder", "DateCreated"),
                ("ProjectTimeline", "CreationDate"),
                ("Projects", "VoteDeadline"),
                ("Projects", "DateCreated"),
                ("Persons", "LastUpdated"),
                ("MaterialRequests", "DateCreated"),
                ("MaterialListRequests", "DateCreated"),
                ("MaterialAbstractions", "DateCreated"),
                ("Files", "UploadDate"),
                ("DataRequests", "DateCreated"),
                ("DataAbstractions", "DateCreated"),
                ("CommitteeComments", "DateCreated")
            };

            foreach (var m in migrations)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""{m.Table}"" 
                ALTER COLUMN ""{m.Column}"" TYPE timestamp without time zone 
                USING (""{m.Column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }
    }
}
