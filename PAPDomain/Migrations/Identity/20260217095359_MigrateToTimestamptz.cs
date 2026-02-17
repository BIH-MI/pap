using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAP.Domain.Migrations.Identity
{
    /// <inheritdoc />
    public partial class MigrateToTimestamptz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var columns = new[] {
                "UpdatedAt",
                "LastPasswordChangedDate",
                "LastLoginDate",
                "LastActivityDate",
                "DateCreated"
            };

            foreach (var column in columns)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""User"" 
                ALTER COLUMN ""{column}"" TYPE timestamp with time zone 
                USING (""{column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var columns = new[] {
                "UpdatedAt",
                "LastPasswordChangedDate",
                "LastLoginDate",
                "LastActivityDate",
                "DateCreated"
            };

            foreach (var column in columns)
            {
                migrationBuilder.Sql($@"
                ALTER TABLE ""PAP"".""User"" 
                ALTER COLUMN ""{column}"" TYPE timestamp without time zone 
                USING (""{column}"" AT TIME ZONE 'Europe/Berlin');");
            }
        }
    }
}
