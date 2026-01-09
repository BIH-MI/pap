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
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class CentrumAddedMoveEnumEntitiesMoreAttributesAdded2Project : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataFinanciation",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataLegalBasis",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataProjectKind",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataScope",
                schema: "PAP");

            migrationBuilder.RenameColumn(
                name: "Institute",
                schema: "PAP",
                table: "Projects",
                newName: "SuperiorEmail");

            migrationBuilder.AddColumn<int>(
                name: "CentrumId",
                schema: "PAP",
                table: "Projects",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CentrumOther",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ContributingInstitution",
                schema: "PAP",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsInternal",
                schema: "PAP",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequesterIsPI",
                schema: "PAP",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ResearchDetails",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResearchPartner",
                schema: "PAP",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Centrums",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Centrums", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Financiation",
                schema: "PAP",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Financiation", x => new { x.ProjectId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_Financiation_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LegalBasis",
                schema: "PAP",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalBasis", x => new { x.ProjectId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_LegalBasis_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectKind",
                schema: "PAP",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectKind", x => new { x.ProjectId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_ProjectKind_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Scope",
                schema: "PAP",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scope", x => new { x.ProjectId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_Scope_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CentrumId",
                schema: "PAP",
                table: "Projects",
                column: "CentrumId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Centrums_CentrumId",
                schema: "PAP",
                table: "Projects",
                column: "CentrumId",
                principalSchema: "PAP",
                principalTable: "Centrums",
                principalColumn: "ID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Centrums_CentrumId",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropTable(
                name: "Centrums",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Financiation",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "LegalBasis",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "ProjectKind",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Scope",
                schema: "PAP");

            migrationBuilder.DropIndex(
                name: "IX_Projects_CentrumId",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CentrumId",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CentrumOther",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ContributingInstitution",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsInternal",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "RequesterIsPI",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ResearchDetails",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ResearchPartner",
                schema: "PAP",
                table: "Projects");

            migrationBuilder.RenameColumn(
                name: "SuperiorEmail",
                schema: "PAP",
                table: "Projects",
                newName: "Institute");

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
                name: "DataLegalBasis",
                schema: "PAP",
                columns: table => new
                {
                    DataRequestId = table.Column<int>(type: "integer", nullable: false),
                    MetaDate = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataLegalBasis", x => new { x.DataRequestId, x.MetaDate });
                    table.ForeignKey(
                        name: "FK_DataLegalBasis_DataRequests_DataRequestId",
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
    }
}