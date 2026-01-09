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
    public partial class Te2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialAbstractions_Diseases_DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions");

            migrationBuilder.AlterColumn<int>(
                name: "DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialAbstractions_Diseases_DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions",
                column: "DiseaseID",
                principalSchema: "PAP",
                principalTable: "Diseases",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialAbstractions_Diseases_DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions");

            migrationBuilder.AlterColumn<int>(
                name: "DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialAbstractions_Diseases_DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions",
                column: "DiseaseID",
                principalSchema: "PAP",
                principalTable: "Diseases",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}