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
    public partial class LegalBasisAsOneToManyDataRequestApplied : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DataLegalBasis",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    LegalBasis = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataLegalBasis", x => new { x.DataRequestId, x.LegalBasis });
                    table.ForeignKey(
                        name: "FK_DataLegalBasis_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalSchema: "PAP",
                        principalTable: "DataRequests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataLegalBasis",
                schema: "PAP");
        }
    }
}