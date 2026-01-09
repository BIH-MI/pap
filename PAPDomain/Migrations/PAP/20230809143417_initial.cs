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
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "PAP");

            migrationBuilder.CreateTable(
                name: "Diseases",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diseases", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "EmailTypes",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Delay = table.Column<int>(type: "integer", nullable: false),
                    Deactivatable = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTypes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Materials",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TelephoneNumber = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    AcademicTitle = table.Column<byte>(type: "smallint", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UserID = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.ID);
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

            migrationBuilder.CreateTable(
                name: "Messages",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DateRead = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Subject = table.Column<string>(type: "text", nullable: true),
                    Text = table.Column<string>(type: "text", nullable: false),
                    SenderID = table.Column<int>(type: "integer", nullable: false),
                    ReceiverID = table.Column<int>(type: "integer", nullable: false),
                    ParentID = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Messages_Messages_ParentID",
                        column: x => x.ParentID,
                        principalSchema: "PAP",
                        principalTable: "Messages",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Messages_Persons_ReceiverID",
                        column: x => x.ReceiverID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Persons_SenderID",
                        column: x => x.SenderID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PublicID = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Institute = table.Column<string>(type: "text", nullable: false),
                    Superior = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EthicsCommitteeLater = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<byte>(type: "smallint", nullable: false),
                    Tenant = table.Column<string>(type: "text", nullable: false),
                    InternalComment = table.Column<string>(type: "text", nullable: true),
                    RequesterID = table.Column<int>(type: "integer", nullable: false),
                    PrimaryCoordinatorID = table.Column<int>(type: "integer", nullable: true),
                    SecondaryCoordinatorID = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Projects_Persons_PrimaryCoordinatorID",
                        column: x => x.PrimaryCoordinatorID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Projects_Persons_RequesterID",
                        column: x => x.RequesterID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Projects_Persons_SecondaryCoordinatorID",
                        column: x => x.SecondaryCoordinatorID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "CommitteeComments",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    AuthorID = table.Column<int>(type: "integer", nullable: false),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitteeComments", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CommitteeComments_Persons_AuthorID",
                        column: x => x.AuthorID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommitteeComments_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DataAbstractions",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DataDescription = table.Column<string>(type: "text", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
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
                name: "DataRequests",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DataDescription = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<byte>(type: "smallint", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataRequests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DataRequests_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Files",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Content = table.Column<byte[]>(type: "bytea", nullable: false),
                    FileType = table.Column<byte>(type: "smallint", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ProjectID = table.Column<int>(type: "integer", nullable: false),
                    UploaderPersonID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Files_Persons_UploaderPersonID",
                        column: x => x.UploaderPersonID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Files_Projects_ProjectID",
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
                    NumCases = table.Column<int>(type: "integer", nullable: true),
                    NumSamples = table.Column<int>(type: "integer", nullable: true),
                    MaterialID = table.Column<int>(type: "integer", nullable: false),
                    DiseaseID = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialAbstractions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MaterialAbstractions_Diseases_DiseaseID",
                        column: x => x.DiseaseID,
                        principalSchema: "PAP",
                        principalTable: "Diseases",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateTable(
                name: "MaterialRequests",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NumCases = table.Column<int>(type: "integer", nullable: true),
                    NumSamples = table.Column<int>(type: "integer", nullable: true),
                    MaterialID = table.Column<int>(type: "integer", nullable: false),
                    DiseaseID = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<byte>(type: "smallint", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialRequests", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MaterialRequests_Diseases_DiseaseID",
                        column: x => x.DiseaseID,
                        principalSchema: "PAP",
                        principalTable: "Diseases",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialRequests_Materials_MaterialID",
                        column: x => x.MaterialID,
                        principalSchema: "PAP",
                        principalTable: "Materials",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialRequests_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectTimeline",
                schema: "PAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<byte>(type: "smallint", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectTimeline", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ProjectTimeline_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reminder",
                schema: "PAP",
                columns: table => new
                {
                    Project_ID = table.Column<int>(type: "integer", nullable: false),
                    Person_ID = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminder", x => new { x.Project_ID, x.Person_ID });
                    table.ForeignKey(
                        name: "FK_Reminder_Persons_Person_ID",
                        column: x => x.Person_ID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reminder_Projects_Project_ID",
                        column: x => x.Project_ID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Votes",
                schema: "PAP",
                columns: table => new
                {
                    Project_ID = table.Column<int>(type: "integer", nullable: false),
                    Person_ID = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DateVoted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Status = table.Column<byte>(type: "smallint", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Votes", x => new { x.Project_ID, x.Person_ID, x.DateCreated });
                    table.ForeignKey(
                        name: "FK_Votes_Persons_Person_ID",
                        column: x => x.Person_ID,
                        principalSchema: "PAP",
                        principalTable: "Persons",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Votes_Projects_Project_ID",
                        column: x => x.Project_ID,
                        principalSchema: "PAP",
                        principalTable: "Projects",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommitteeComments_AuthorID",
                schema: "PAP",
                table: "CommitteeComments",
                column: "AuthorID");

            migrationBuilder.CreateIndex(
                name: "IX_CommitteeComments_ProjectID",
                schema: "PAP",
                table: "CommitteeComments",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_DataAbstractions_ProjectID",
                schema: "PAP",
                table: "DataAbstractions",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_ProjectID",
                schema: "PAP",
                table: "DataRequests",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_EmailTypePersons_PersonID",
                schema: "PAP",
                table: "EmailTypePersons",
                column: "PersonID");

            migrationBuilder.CreateIndex(
                name: "IX_Files_ProjectID",
                schema: "PAP",
                table: "Files",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Files_UploaderPersonID",
                schema: "PAP",
                table: "Files",
                column: "UploaderPersonID");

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

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequests_DiseaseID",
                schema: "PAP",
                table: "MaterialRequests",
                column: "DiseaseID");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequests_MaterialID",
                schema: "PAP",
                table: "MaterialRequests",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequests_ProjectID",
                schema: "PAP",
                table: "MaterialRequests",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ParentID",
                schema: "PAP",
                table: "Messages",
                column: "ParentID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceiverID",
                schema: "PAP",
                table: "Messages",
                column: "ReceiverID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderID",
                schema: "PAP",
                table: "Messages",
                column: "SenderID");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_PrimaryCoordinatorID",
                schema: "PAP",
                table: "Projects",
                column: "PrimaryCoordinatorID");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_RequesterID",
                schema: "PAP",
                table: "Projects",
                column: "RequesterID");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_SecondaryCoordinatorID",
                schema: "PAP",
                table: "Projects",
                column: "SecondaryCoordinatorID");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectTimeline_ProjectID",
                schema: "PAP",
                table: "ProjectTimeline",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Reminder_Person_ID",
                schema: "PAP",
                table: "Reminder",
                column: "Person_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Votes_Person_ID",
                schema: "PAP",
                table: "Votes",
                column: "Person_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommitteeComments",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataAbstractions",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "DataRequests",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "EmailTypePersons",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Files",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "MaterialAbstractions",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "MaterialRequests",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Messages",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "ProjectTimeline",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Reminder",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Votes",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "EmailTypes",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Diseases",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Materials",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Projects",
                schema: "PAP");

            migrationBuilder.DropTable(
                name: "Persons",
                schema: "PAP");
        }
    }
}