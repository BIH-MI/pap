using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class QuantityAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantityId",
                schema: "PAP",
                table: "MaterialRequests",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Quantity",
                schema: "PAP",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quantity", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequests_QuantityId",
                schema: "PAP",
                table: "MaterialRequests",
                column: "QuantityId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequests_Quantity_QuantityId",
                schema: "PAP",
                table: "MaterialRequests",
                column: "QuantityId",
                principalSchema: "PAP",
                principalTable: "Quantity",
                principalColumn: "Id");

            // Add quantities if they doesn't exist
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM ""PAP"".""Quantity"") THEN
                        INSERT INTO ""PAP"".""Quantity"" (""Name"") VALUES
                            ('uL'),
                            ('mL'),
                            ('cL'),
                            ('pc');
                    END IF;
                END
                $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialRequests_Quantity_QuantityId",
                schema: "PAP",
                table: "MaterialRequests");

            migrationBuilder.DropTable(
                name: "Quantity",
                schema: "PAP");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequests_QuantityId",
                schema: "PAP",
                table: "MaterialRequests");

            migrationBuilder.DropColumn(
                name: "QuantityId",
                schema: "PAP",
                table: "MaterialRequests");
        }
    }
}