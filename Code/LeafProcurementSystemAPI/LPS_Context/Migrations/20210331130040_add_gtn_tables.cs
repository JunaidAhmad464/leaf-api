using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class add_gtn_tables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GTNs",
                columns: table => new
                {
                    GTNId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GTNCode = table.Column<string>(maxLength: 100, nullable: false),
                    GTNDate = table.Column<DateTime>(nullable: false),
                    DriverName = table.Column<string>(maxLength: 200, nullable: false),
                    DriverCnic = table.Column<string>(maxLength: 14, nullable: false),
                    DispatchFrom = table.Column<string>(maxLength: 200, nullable: false),
                    ReceiveIn = table.Column<string>(maxLength: 200, nullable: false),
                    DriverMobile = table.Column<string>(maxLength: 13, nullable: false),
                    VehicleType = table.Column<string>(maxLength: 100, nullable: false),
                    CarrierContractor = table.Column<string>(maxLength: 200, nullable: false),
                    FreightTobePaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TruckNumber = table.Column<string>(maxLength: 20, nullable: false),
                    LocationId = table.Column<int>(nullable: false),
                    WareHouseId = table.Column<int>(nullable: false),
                    TransportId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GTNs", x => x.GTNId);
                    table.ForeignKey(
                        name: "FK_GTNs_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GTNs_Transports_TransportId",
                        column: x => x.TransportId,
                        principalTable: "Transports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GTNs_WareHouses_WareHouseId",
                        column: x => x.WareHouseId,
                        principalTable: "WareHouses",
                        principalColumn: "WareHouseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GTNDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaleBarCode = table.Column<string>(maxLength: 50, nullable: false),
                    LotCode = table.Column<string>(maxLength: 50, nullable: false),
                    Grade = table.Column<string>(maxLength: 100, nullable: false),
                    ReClassifiedGrade = table.Column<string>(maxLength: 100, nullable: false),
                    Weight = table.Column<float>(nullable: false),
                    GTNId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GTNDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GTNDetails_GTNs_GTNId",
                        column: x => x.GTNId,
                        principalTable: "GTNs",
                        principalColumn: "GTNId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GTNDetails_GTNId",
                table: "GTNDetails",
                column: "GTNId");

            migrationBuilder.CreateIndex(
                name: "IX_GTNs_LocationId",
                table: "GTNs",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_GTNs_TransportId",
                table: "GTNs",
                column: "TransportId");

            migrationBuilder.CreateIndex(
                name: "IX_GTNs_WareHouseId",
                table: "GTNs",
                column: "WareHouseId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GTNDetails");

            migrationBuilder.DropTable(
                name: "GTNs");
        }
    }
}
