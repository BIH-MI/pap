using Microsoft.EntityFrameworkCore.Migrations;

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class MigrateToTimestamptz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var migrations = new (string Table, string Column)[]
            {
                ("Votes", "DateVoted"),
                ("Votes", "DateCreated"),
                ("Reminder", "DateCreated"),
                ("ProjectTimeline", "CreationDate"),
                ("Projects", "VoteDeadline"),
                ("Projects", "DateCreated"),
                ("Persons", "LastUpdated"),
                ("MaterialRequests", "DateCreated"),
                ("MaterialListRequests", "DateCreated"),
                ("MaterialAbstractions", "DateCreated"),
                ("Files", "UploadDate"),
                ("DataRequests", "DateCreated"),
                ("DataAbstractions", "DateCreated"),
                ("CommitteeComments", "DateCreated")
            };

            foreach (var m in migrations)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""{m.Table}"" 
                ALTER COLUMN ""{m.Column}"" TYPE timestamp with time zone 
                USING (""{m.Column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var migrations = new (string Table, string Column)[]
            {
                ("Votes", "DateVoted"),
                ("Votes", "DateCreated"),
                ("Reminder", "DateCreated"),
                ("ProjectTimeline", "CreationDate"),
                ("Projects", "VoteDeadline"),
                ("Projects", "DateCreated"),
                ("Persons", "LastUpdated"),
                ("MaterialRequests", "DateCreated"),
                ("MaterialListRequests", "DateCreated"),
                ("MaterialAbstractions", "DateCreated"),
                ("Files", "UploadDate"),
                ("DataRequests", "DateCreated"),
                ("DataAbstractions", "DateCreated"),
                ("CommitteeComments", "DateCreated")
            };

            foreach (var m in migrations)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""{m.Table}"" 
                ALTER COLUMN ""{m.Column}"" TYPE timestamp without time zone 
                USING (""{m.Column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }
    }
}
