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
    public partial class ID_customized_reminder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Reminder",
                schema: "PAP",
                table: "Reminder");

            migrationBuilder.AlterColumn<int>(
                name: "ID",
                schema: "PAP",
                table: "Reminder",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reminder",
                schema: "PAP",
                table: "Reminder",
                column: "ID");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Project_ID",
                schema: "PAP",
                table: "Reminder",
                column: "Project_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Reminder",
                schema: "PAP",
                table: "Reminder");

            migrationBuilder.DropIndex(
                name: "IX_Reminder_Project_ID",
                schema: "PAP",
                table: "Reminder");

            migrationBuilder.AlterColumn<int>(
                name: "ID",
                schema: "PAP",
                table: "Reminder",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reminder",
                schema: "PAP",
                table: "Reminder",
                columns: new[] { "Project_ID", "Person_ID" });
        }
    }
}