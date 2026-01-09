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
    public partial class Te : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailTypePersons",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "EmailTypes",
                schema: "PAP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmailTypes",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Deactivatable = table.Column<bool>(type: "boolean", nullable: false),
                    Delay = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTypes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "EmailTypePersons",
                schema: "PAP",
                columns: table => new
                {
                    PersonID = table.Column<int>(type: "integer", nullable: false),
                    EmailTypeID = table.Column<int>(type: "integer", nullable: false),
                    Deactivated = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTypePersons", x => new { x.EmailTypeID, x.PersonID });
                    table.ForeignKey(
                        name: "FK_EmailTypePersons_EmailTypes_EmailTypeID",
                        column: x => x.EmailTypeID,
                        principalSchema: "PAP",
                        principalTable: "EmailTypes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmailTypePersons_Persons_PersonID",
                        column: x => x.PersonID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailTypePersons_PersonID",
                schema: "PAP",
                table: "EmailTypePersons",
                column: "PersonID");
        }
    }
}