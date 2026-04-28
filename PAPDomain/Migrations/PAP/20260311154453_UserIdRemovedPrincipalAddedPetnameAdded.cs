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

#nullable disable

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class UserIdRemovedPrincipalAddedPetnameAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserID",
                schema: "PAP",
                table: "Persons",
                newName: "PrincipalId");

            migrationBuilder.AddColumn<string>(
                name: "PetName",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PrincipalType",
                schema: "PAP",
                table: "Persons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Persons_PrincipalType_PrincipalId",
                schema: "PAP",
                table: "Persons",
                columns: new[] { "PrincipalType", "PrincipalId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Persons_PrincipalType_PrincipalId",
                schema: "PAP",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "PetName",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "PrincipalType",
                schema: "PAP",
                table: "Persons");

            migrationBuilder.RenameColumn(
                name: "PrincipalId",
                schema: "PAP",
                table: "Persons",
                newName: "UserID");
        }
    }
}
