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

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class UserRoleTenantAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserRoleTenant",
                schema: "PAP",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoleTenant", x => new { x.RoleId, x.UserId, x.TenantId });
                    table.ForeignKey(
                        name: "FK_UserRoleTenant_Role_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PAP",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoleTenant_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "PAP",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoleTenant_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "PAP",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleTenant_TenantId",
                schema: "PAP",
                table: "UserRoleTenant",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleTenant_UserId",
                schema: "PAP",
                table: "UserRoleTenant",
                column: "UserId");

            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.tables 
                        WHERE table_schema = 'PAP' AND table_name = 'UserRole'
                    ) THEN
                    INSERT INTO ""PAP"".""UserRoleTenant"" (""UserId"", ""RoleId"", ""TenantId"")
                    SELECT ur.""UserId"", ur.""RoleId"", utm.""TenantsId""
                    FROM ""PAP"".""UserRole"" ur
                    JOIN ""PAP"".""UserTenants"" utm ON ur.""UserId"" = utm.""UsersId""
                    LEFT JOIN ""PAP"".""UserRoleTenant"" newurt
                        ON newurt.""UserId"" = ur.""UserId"" AND newurt.""RoleId"" = ur.""RoleId"" AND newurt.""TenantId"" = utm.""TenantsId""
                    WHERE newurt.""UserId"" IS NULL;
                END IF;
                END $$;
            ");

            migrationBuilder.DropTable(
                name: "UserRole",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "UserTenants",
                schema: "PAP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserRole",
                schema: "PAP",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => new { x.RoleId, x.UserId });
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PAP",
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "PAP",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTenants",
                schema: "PAP",
                columns: table => new
                {
                    TenantsId = table.Column<string>(type: "text", nullable: false),
                    UsersId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTenants", x => new { x.TenantsId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_UserTenants_Tenant_TenantsId",
                        column: x => x.TenantsId,
                        principalSchema: "PAP",
                        principalTable: "Tenant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserTenants_User_UsersId",
                        column: x => x.UsersId,
                        principalSchema: "PAP",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_UserId",
                schema: "PAP",
                table: "UserRole",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTenants_UsersId",
                schema: "PAP",
                table: "UserTenants",
                column: "UsersId");

            migrationBuilder.Sql(@"

                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.tables 
                        WHERE table_schema = 'PAP' AND table_name = 'UserRoleTenant'
                    ) THEN

                    INSERT INTO ""PAP"".""UserRole"" (""UserId"", ""RoleId"")
                    SELECT DISTINCT ""UserId"", ""RoleId""
                    FROM ""PAP"".""UserRoleTenant"";

                    INSERT INTO ""PAP"".""UserTenants"" (""UsersId"", ""TenantsId"")
                    SELECT DISTINCT ""UserId"", ""TenantId""
                    FROM ""PAP"".""UserRoleTenant"";
                END IF;
                END $$;
            ");

            migrationBuilder.DropTable(
                name: "UserRoleTenant",
                schema: "PAP");
        }
    }
}