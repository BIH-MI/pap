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
    public partial class IndexAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserRoleTenant_UserId",
                schema: "PAP",
                table: "UserRoleTenant");

            migrationBuilder.RenameIndex(
                name: "IX_UserRoleTenant_TenantId",
                schema: "PAP",
                table: "UserRoleTenant",
                newName: "IX_UserRoleTenants_TenantId");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                schema: "PAP",
                table: "PreviousPassword",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleTenants_User_Tenant",
                schema: "PAP",
                table: "UserRoleTenant",
                columns: new[] { "UserId", "TenantId" });

            migrationBuilder.CreateIndex(
                name: "IX_Role_Name",
                schema: "PAP",
                table: "Role",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PreviousPassword_ApplicationUserId",
                schema: "PAP",
                table: "PreviousPassword",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PreviousPassword_User_ApplicationUserId",
                schema: "PAP",
                table: "PreviousPassword",
                column: "ApplicationUserId",
                principalSchema: "PAP",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PreviousPassword_User_ApplicationUserId",
                schema: "PAP",
                table: "PreviousPassword");

            migrationBuilder.DropIndex(
                name: "IX_UserRoleTenants_User_Tenant",
                schema: "PAP",
                table: "UserRoleTenant");

            migrationBuilder.DropIndex(
                name: "IX_Role_Name",
                schema: "PAP",
                table: "Role");

            migrationBuilder.DropIndex(
                name: "IX_PreviousPassword_ApplicationUserId",
                schema: "PAP",
                table: "PreviousPassword");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                schema: "PAP",
                table: "PreviousPassword");

            migrationBuilder.RenameIndex(
                name: "IX_UserRoleTenants_TenantId",
                schema: "PAP",
                table: "UserRoleTenant",
                newName: "IX_UserRoleTenant_TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleTenant_UserId",
                schema: "PAP",
                table: "UserRoleTenant",
                column: "UserId");
        }
    }
}
