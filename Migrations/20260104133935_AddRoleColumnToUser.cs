using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VehicleSimCardAssignmentDetailsBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleColumnToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UsaRole",
                table: "tblGenUserAccount",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsaRole",
                table: "tblGenUserAccount");
        }
    }
}
