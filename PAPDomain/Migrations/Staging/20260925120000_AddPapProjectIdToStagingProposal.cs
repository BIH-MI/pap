using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PAP.Domain.DAL;

#nullable disable

namespace PAP.Domain.Migrations.Staging
{
    [DbContext(typeof(StagingContext))]
    [Migration("20260925120000_AddPapProjectIdToStagingProposal")]
    public partial class AddPapProjectIdToStagingProposal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PapProjectId",
                schema: "PAP",
                table: "StagingProposal",
                type: "integer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PapProjectId",
                schema: "PAP",
                table: "StagingProposal");
        }
    }
}
