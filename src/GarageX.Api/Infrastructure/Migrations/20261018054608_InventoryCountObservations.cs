using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageX.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InventoryCountObservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_InventoryStorageBinDrafts_CompanyId_BranchId_Id",
                table: "InventoryStorageBinDrafts",
                columns: new[] { "CompanyId", "BranchId", "Id" });

            migrationBuilder.CreateTable(
                name: "InventoryStockCountObservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CompanyId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BranchId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestHash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WarehouseId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BinId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ItemId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ItemVersion = table.Column<int>(type: "int", nullable: false),
                    ItemCode = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ItemName = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BaseUnitId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UnitName = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WarehouseName = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BinName = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Reference = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Note = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CountedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RecordedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RecordedBy = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RecorderName = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryStockCountObservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryStockCountObservations_InventoryItemDrafts_CompanyI~",
                        columns: x => new { x.CompanyId, x.ItemId },
                        principalTable: "InventoryItemDrafts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryStockCountObservations_InventoryStorageBinDrafts_Co~",
                        columns: x => new { x.CompanyId, x.BranchId, x.BinId },
                        principalTable: "InventoryStorageBinDrafts",
                        principalColumns: new[] { "CompanyId", "BranchId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryStockCountObservations_InventoryUnitOfMeasureDrafts~",
                        columns: x => new { x.CompanyId, x.BaseUnitId },
                        principalTable: "InventoryUnitOfMeasureDrafts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryStockCountObservations_InventoryWarehouseDrafts_Com~",
                        columns: x => new { x.CompanyId, x.BranchId, x.WarehouseId },
                        principalTable: "InventoryWarehouseDrafts",
                        principalColumns: new[] { "CompanyId", "BranchId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockCountObservations_CompanyId_BaseUnitId",
                table: "InventoryStockCountObservations",
                columns: new[] { "CompanyId", "BaseUnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockCountObservations_CompanyId_BranchId_BinId",
                table: "InventoryStockCountObservations",
                columns: new[] { "CompanyId", "BranchId", "BinId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockCountObservations_CompanyId_BranchId_RecordedU~",
                table: "InventoryStockCountObservations",
                columns: new[] { "CompanyId", "BranchId", "RecordedUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockCountObservations_CompanyId_BranchId_RequestId",
                table: "InventoryStockCountObservations",
                columns: new[] { "CompanyId", "BranchId", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockCountObservations_CompanyId_BranchId_Warehouse~",
                table: "InventoryStockCountObservations",
                columns: new[] { "CompanyId", "BranchId", "WarehouseId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStockCountObservations_CompanyId_ItemId",
                table: "InventoryStockCountObservations",
                columns: new[] { "CompanyId", "ItemId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryStockCountObservations");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_InventoryStorageBinDrafts_CompanyId_BranchId_Id",
                table: "InventoryStorageBinDrafts");
        }
    }
}
