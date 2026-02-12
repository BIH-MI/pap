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
    public partial class FurtherDataRequestMetaDataAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HpcRequired",
                schema: "PAP",
                table: "DataRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DataCategory",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataCategory", x => new { x.DataRequestId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_DataCategory_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalSchema: "PAP",
                        principalTable: "DataRequests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataFinanciation",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataFinanciation", x => new { x.DataRequestId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_DataFinanciation_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalSchema: "PAP",
                        principalTable: "DataRequests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataParticipation",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataParticipation", x => new { x.DataRequestId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_DataParticipation_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalSchema: "PAP",
                        principalTable: "DataRequests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataProjectKind",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProjectKind", x => new { x.DataRequestId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_DataProjectKind_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalSchema: "PAP",
                        principalTable: "DataRequests",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataScope",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataScope", x => new { x.DataRequestId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_DataScope_DataRequests_DataRequestId",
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
                name: "DataCategory",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataFinanciation",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataParticipation",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataProjectKind",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataScope",
                schema: "PAP");

            migrationBuilder.DropColumn(
                name: "HpcRequired",
                schema: "PAP",
                table: "DataRequests");
        }
    }
}