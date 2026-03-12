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
    public partial class PersonListsAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonLists",
                schema: "PAP",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonLists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonPersonList",
                schema: "PAP",
                columns: table => new
                {
                    MembersID = table.Column<int>(type: "integer", nullable: false),
                    PersonListId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonPersonList", x => new { x.MembersID, x.PersonListId });
                    table.ForeignKey(
                        name: "FK_PersonPersonList_PersonLists_PersonListId",
                        column: x => x.PersonListId,
                        principalSchema: "PAP",
                        principalTable: "PersonLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonPersonList_Persons_MembersID",
                        column: x => x.MembersID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonPersonList_PersonListId",
                schema: "PAP",
                table: "PersonPersonList",
                column: "PersonListId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonPersonList",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "PersonLists",
                schema: "PAP");
        }
    }
}