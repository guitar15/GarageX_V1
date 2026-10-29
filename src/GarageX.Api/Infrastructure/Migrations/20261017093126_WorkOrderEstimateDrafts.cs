using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageX.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WorkOrderEstimateDrafts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkOrderEstimateDrafts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OrderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    RequestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestHash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Currency = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Reason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CreatedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderEstimateDrafts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderEstimateDrafts_WorkOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderEstimateDraftLines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    EstimateId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ServiceId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CatalogVersion = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Unit = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quantity = table.Column<decimal>(type: "decimal(11,4)", precision: 11, scale: 4, nullable: false),
                    ProposedUnitPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderEstimateDraftLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderEstimateDraftLines_ServiceDefinitions_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "ServiceDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderEstimateDraftLines_WorkOrderEstimateDrafts_Estimate~",
                        column: x => x.EstimateId,
                        principalTable: "WorkOrderEstimateDrafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderEstimateDraftLines_EstimateId_ServiceId",
                table: "WorkOrderEstimateDraftLines",
                columns: new[] { "EstimateId", "ServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderEstimateDraftLines_ServiceId",
                table: "WorkOrderEstimateDraftLines",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderEstimateDrafts_OrderId_RequestId",
                table: "WorkOrderEstimateDrafts",
                columns: new[] { "OrderId", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderEstimateDrafts_OrderId_Revision",
                table: "WorkOrderEstimateDrafts",
                columns: new[] { "OrderId", "Revision" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkOrderEstimateDraftLines");

            migrationBuilder.DropTable(
                name: "WorkOrderEstimateDrafts");
        }
    }
}
