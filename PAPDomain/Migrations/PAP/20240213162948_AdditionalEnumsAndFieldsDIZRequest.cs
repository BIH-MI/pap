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

namespace PAP.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AdditionalEnumsAndFieldsDIZRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "DataProtection",
                schema: "PAP",
                table: "DataRequests",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EthicsApplication",
                schema: "PAP",
                table: "DataRequests",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<bool>(
                name: "LegalBasis_Care",
                schema: "PAP",
                table: "DataRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LegalBasis_InfectionProtectionAct",
                schema: "PAP",
                table: "DataRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LegalBasis_Other",
                schema: "PAP",
                table: "DataRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LegalBasis_QualityAssurance",
                schema: "PAP",
                table: "DataRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LegalBasis_Research",
                schema: "PAP",
                table: "DataRequests",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "Pseudonymization",
                schema: "PAP",
                table: "DataRequests",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataProtection",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "EthicsApplication",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "LegalBasis_Care",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "LegalBasis_InfectionProtectionAct",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "LegalBasis_Other",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "LegalBasis_QualityAssurance",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "LegalBasis_Research",
                schema: "PAP",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "Pseudonymization",
                schema: "PAP",
                table: "DataRequests");
        }
    }
}