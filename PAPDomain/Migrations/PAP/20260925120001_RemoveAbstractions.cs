using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PAP.Domain.Migrations.PAP
{
    /// <inheritdoc />
    public partial class RemoveAbstractions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataAbstractions",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "MaterialAbstractions",
                schema: "PAP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DataAbstractions",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectID = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    DataDescription = table.Column<string>(type: "text", nullable: false),
                    DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataAbstractions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DataAbstractions_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MaterialAbstractions",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DiseaseID = table.Column<int>(type: "integer", nullable: true),
                    MaterialID = table.Column<int>(type: "integer", nullable: false),
                    ProjectID = table.Column<int>(type: "integer", nullable: false),
                    AliquotAmount = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: true),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    NumCases = table.Column<int>(type: "integer", nullable: true),
                    NumSamples = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialAbstractions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MaterialAbstractions_Diseases_DiseaseID",
                        column: x => x.DiseaseID,
                        principalSchema: "PAP",
                        principalTable: "Diseases",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_MaterialAbstractions_Materials_MaterialID",
                        column: x => x.MaterialID,
                        principalSchema: "PAP",
                        principalTable: "Materials",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialAbstractions_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataAbstractions_ProjectID",
                schema: "PAP",
                table: "DataAbstractions",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialAbstractions_DiseaseID",
                schema: "PAP",
                table: "MaterialAbstractions",
                column: "DiseaseID");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialAbstractions_MaterialID",
                schema: "PAP",
                table: "MaterialAbstractions",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialAbstractions_ProjectID",
                schema: "PAP",
                table: "MaterialAbstractions",
                column: "ProjectID");
        }
    }
}
