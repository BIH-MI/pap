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
    public partial class EnumItemOtherRemoved_otherTextAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FinanciationOther",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegalBasisOther",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectKindOther",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScopeOther",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Centrums_Name",
                schema: "PAP",
                table: "Centrums",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Centrums_Name",
                schema: "PAP",
                table: "Centrums");

            migrationBuilder.DropColumn(
                name: "FinanciationOther",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "LegalBasisOther",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProjectKindOther",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ScopeOther",
                schema: "PAP",
                table: "Projects");
        }
    }
}