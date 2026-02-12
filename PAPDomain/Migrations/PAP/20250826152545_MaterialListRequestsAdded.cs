using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using System;

#nullable disable

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class MaterialListRequestsAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaterialListRequests",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FileId = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<byte>(type: "smallint", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialListRequests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MaterialListRequests_Files_FileId",
                        column: x => x.FileId,
                        principalSchema: "PAP",
                        principalTable: "Files",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialListRequests_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialListRequests_FileId",
                schema: "PAP",
                table: "MaterialListRequests",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialListRequests_ProjectID",
                schema: "PAP",
                table: "MaterialListRequests",
                column: "ProjectID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialListRequests",
                schema: "PAP");
        }
    }
}