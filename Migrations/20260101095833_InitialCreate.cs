using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VehicleSimCardAssignmentDetailsBackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblGenUserAccount",
                columns: table => new
                {
                    usaIDpk = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    usaUserName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    usaPassword = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    usaActive = table.Column<bool>(type: "bit", nullable: true),
                    usaStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    usaEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    usaCreationDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGenUserAccount", x => x.usaIDpk);
                });

            migrationBuilder.CreateTable(
                name: "tblSimVendor",
                columns: table => new
                {
                    svdIDpk = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    svdName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    svdShortName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    svdActive = table.Column<bool>(type: "bit", nullable: true),
                    svdCreatedByUserIDfk = table.Column<int>(type: "int", nullable: true),
                    svdCreationDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSimVendor", x => x.svdIDpk);
                });

            migrationBuilder.CreateTable(
                name: "tblTracker",
                columns: table => new
                {
                    trkIDpk = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    trkName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    trkShortName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    trkModel = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    trkActive = table.Column<bool>(type: "bit", nullable: true),
                    trkUrl = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    trkVendor = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    trkCreatedByUserIDfk = table.Column<int>(type: "int", nullable: true),
                    trkCreationDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTracker", x => x.trkIDpk);
                });

            migrationBuilder.CreateTable(
                name: "tblVehicleRegisterationNumber",
                columns: table => new
                {
                    vrnIDpk = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    vrnName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    vrnShortName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    vrnActive = table.Column<bool>(type: "bit", nullable: true),
                    vrnCreatedByUserIDfk = table.Column<int>(type: "int", nullable: true),
                    vrnCreationDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblVehicleRegisterationNumber", x => x.vrnIDpk);
                });

            migrationBuilder.CreateTable(
                name: "tblVehicleSimCardAssignment",
                columns: table => new
                {
                    vsaIDpk = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    vsaVehicleRegisterationNumberIDfk = table.Column<int>(type: "int", nullable: true),
                    vsaMobileNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    vsaSimvendorIDfk = table.Column<int>(type: "int", nullable: true),
                    vsaTrackerVendorIDfk = table.Column<int>(type: "int", nullable: true),
                    vsaTrackerUrlIDfk = table.Column<int>(type: "int", nullable: true),
                    vsaStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    vsaEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    vsaActive = table.Column<bool>(type: "bit", nullable: true),
                    vsaRemarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    vsaCreatedByUserIDfk = table.Column<int>(type: "int", nullable: true),
                    vsaCreationDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblVehicleSimCardAssignment", x => x.vsaIDpk);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblGenUserAccount");

            migrationBuilder.DropTable(
                name: "tblSimVendor");

            migrationBuilder.DropTable(
                name: "tblTracker");

            migrationBuilder.DropTable(
                name: "tblVehicleRegisterationNumber");

            migrationBuilder.DropTable(
                name: "tblVehicleSimCardAssignment");
        }
    }
}
