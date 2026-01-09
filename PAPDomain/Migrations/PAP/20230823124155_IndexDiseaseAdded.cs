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
    public partial class IndexDiseaseAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IXX_Disease_Description",
                schema: "PAP",
                table: "Diseases",
                column: "Description");

            migrationBuilder.CreateIndex(
                name: "IXX_Disease_Name",
                schema: "PAP",
                table: "Diseases",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IXX_Disease_Description",
                schema: "PAP",
                table: "Diseases");

            migrationBuilder.DropIndex(
                name: "IXX_Disease_Name",
                schema: "PAP",
                table: "Diseases");
        }
    }
}