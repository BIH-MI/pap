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

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class ServicePrincipalAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServicePrincipal",
                schema: "PAP",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ClientId = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePrincipal", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServicePrincipalRoleTenant",
                schema: "PAP",
                columns: table => new
                {
                    ServicePrincipalId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePrincipalRoleTenant", x => new { x.RoleId, x.ServicePrincipalId, x.TenantId });
                    table.ForeignKey(
                        name: "FK_ServicePrincipalRoleTenant_Role_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PAP",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServicePrincipalRoleTenant_ServicePrincipal_ServicePrincipa~",
                        column: x => x.ServicePrincipalId,
                        principalSchema: "PAP",
                        principalTable: "ServicePrincipal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServicePrincipalRoleTenant_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "PAP",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServicePrincipalRoleTenants_ServicePrincipal_Tenant",
                schema: "PAP",
                table: "ServicePrincipalRoleTenant",
                columns: new[] { "ServicePrincipalId", "TenantId" });

            migrationBuilder.CreateIndex(
                name: "IX_ServicePrincipalRoleTenants_TenantId",
                schema: "PAP",
                table: "ServicePrincipalRoleTenant",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServicePrincipalRoleTenant",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "ServicePrincipal",
                schema: "PAP");
        }
    }
}
