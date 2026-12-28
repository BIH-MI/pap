using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PAP.Domain.DAL;

#nullable disable

namespace PAP.Domain.Migrations.Staging
{
    /// <summary>
    /// A proposal of a source system is staged once per tenant (P2). Until now only the worker checked this in code,
    /// so two workers running at the same time could stage the same proposal twice. Fails if duplicates exist; find
    /// them first with docs/maintenance/P2_staging_duplicates_report.sql.
    /// </summary>
    [DbContext(typeof(StagingContext))]
    [Migration("20261228130000_UniqueStagingProposalPerSource")]
    public partial class UniqueStagingProposalPerSource : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StagingProposal_TenantId_SourceSystem_ExternalRequestId",
                schema: "PAP",
                table: "StagingProposal",
                columns: new[] { "TenantId", "SourceSystem", "ExternalRequestId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StagingProposal_TenantId_SourceSystem_ExternalRequestId",
                schema: "PAP",
                table: "StagingProposal");
        }
    }
}
