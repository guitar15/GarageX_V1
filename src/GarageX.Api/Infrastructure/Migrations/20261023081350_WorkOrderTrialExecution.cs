using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageX.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WorkOrderTrialExecution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryWorkOrderTrialStock",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CompanyId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    BranchId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    WarehouseId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ItemId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OnHand = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Reserved = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(24,8)", precision: 24, scale: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryWorkOrderTrialStock", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryWorkOrderTrialStock_InventoryItemDrafts_CompanyId_I~",
                        columns: x => new { x.CompanyId, x.ItemId },
                        principalTable: "InventoryItemDrafts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryWorkOrderTrialStock_InventoryWarehouseDrafts_Compan~",
                        columns: x => new { x.CompanyId, x.BranchId, x.WarehouseId },
                        principalTable: "InventoryWarehouseDrafts",
                        principalColumns: new[] { "CompanyId", "BranchId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OrderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BeforeState = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AfterState = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ActorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OccurredUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Reason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Hash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ResultId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialEvents_WorkOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialExecutions",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    State = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ResumeState = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EstimateId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SubmittedBy = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ApprovedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    PolicyReference = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EffectiveFromUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EffectiveToUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Checklist = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WarrantyDays = table.Column<int>(type: "int", nullable: false),
                    WarrantyDistance = table.Column<decimal>(type: "decimal(12,1)", precision: 12, scale: 1, nullable: false),
                    WarrantyTerms = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HourlyCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    SourceOrderId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Recipient = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DeliveryEvidence = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClearanceReference = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClearanceKind = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Outstanding = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    DueUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DeliveredUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DeliveryOdometer = table.Column<decimal>(type: "decimal(12,1)", precision: 12, scale: 1, nullable: true),
                    ReviewedCost = table.Column<decimal>(type: "decimal(24,8)", precision: 24, scale: 8, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialExecutions", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialExecutions_WorkOrderEstimateDrafts_EstimateId",
                        column: x => x.EstimateId,
                        principalTable: "WorkOrderEstimateDrafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialExecutions_WorkOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OrderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    EstimateLineId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    Result = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Complete = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialTasks_WorkOrderEstimateDraftLines_EstimateLine~",
                        column: x => x.EstimateLineId,
                        principalTable: "WorkOrderEstimateDraftLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialTasks_WorkOrderTrialExecutions_OrderId",
                        column: x => x.OrderId,
                        principalTable: "WorkOrderTrialExecutions",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TaskId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    EmployeeId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Primary = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Active = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FromUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ToUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AcceptedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    QualificationEvidence = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialAssignments_HrEmployees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "HrEmployees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialAssignments_WorkOrderTrialTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "WorkOrderTrialTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialParts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TaskId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RequestId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    WarehouseId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Approved = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Reserved = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Cancelled = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialParts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialParts_InventoryWarehouseDrafts_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "InventoryWarehouseDrafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialParts_WorkOrderPartsRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "WorkOrderPartsRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialParts_WorkOrderTrialTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "WorkOrderTrialTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialQuality",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TaskId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    InspectorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OccurredUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Passed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SafetyDefect = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Checklist = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Evidence = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ResponsibleUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialQuality", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialQuality_WorkOrderTrialTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "WorkOrderTrialTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialWarrantyCases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SourceOrderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SourceTaskId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    NewOrderId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Terms = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Diagnosis = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CostBearer = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OpenedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialWarrantyCases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialWarrantyCases_WorkOrderTrialTasks_SourceTaskId",
                        column: x => x.SourceTaskId,
                        principalTable: "WorkOrderTrialTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialWarrantyCases_WorkOrders_NewOrderId",
                        column: x => x.NewOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialWarrantyCases_WorkOrders_SourceOrderId",
                        column: x => x.SourceOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WorkOrderTrialIntervals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AssignmentId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    StartUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EndUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    StopReason = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HourlyCost = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTrialIntervals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTrialIntervals_WorkOrderTrialAssignments_Assignment~",
                        column: x => x.AssignmentId,
                        principalTable: "WorkOrderTrialAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InventoryWorkOrderTrialMovements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    StockId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PartId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    SourceId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    Kind = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    TotalCost = table.Column<decimal>(type: "decimal(24,8)", precision: 24, scale: 8, nullable: false),
                    ActorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OccurredUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryWorkOrderTrialMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryWorkOrderTrialMovements_InventoryWorkOrderTrialMove~",
                        column: x => x.SourceId,
                        principalTable: "InventoryWorkOrderTrialMovements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryWorkOrderTrialMovements_InventoryWorkOrderTrialStoc~",
                        column: x => x.StockId,
                        principalTable: "InventoryWorkOrderTrialStock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryWorkOrderTrialMovements_WorkOrderTrialParts_PartId",
                        column: x => x.PartId,
                        principalTable: "WorkOrderTrialParts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWorkOrderTrialMovements_PartId_Kind",
                table: "InventoryWorkOrderTrialMovements",
                columns: new[] { "PartId", "Kind" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWorkOrderTrialMovements_SourceId",
                table: "InventoryWorkOrderTrialMovements",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWorkOrderTrialMovements_StockId",
                table: "InventoryWorkOrderTrialMovements",
                column: "StockId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWorkOrderTrialStock_CompanyId_BranchId_WarehouseId",
                table: "InventoryWorkOrderTrialStock",
                columns: new[] { "CompanyId", "BranchId", "WarehouseId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWorkOrderTrialStock_CompanyId_ItemId",
                table: "InventoryWorkOrderTrialStock",
                columns: new[] { "CompanyId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryWorkOrderTrialStock_CompanyId_WarehouseId_ItemId",
                table: "InventoryWorkOrderTrialStock",
                columns: new[] { "CompanyId", "WarehouseId", "ItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialAssignments_EmployeeId",
                table: "WorkOrderTrialAssignments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialAssignments_TaskId",
                table: "WorkOrderTrialAssignments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialAssignments_UserId_Active_FromUtc_ToUtc",
                table: "WorkOrderTrialAssignments",
                columns: new[] { "UserId", "Active", "FromUtc", "ToUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialEvents_OrderId_RequestId",
                table: "WorkOrderTrialEvents",
                columns: new[] { "OrderId", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialEvents_OrderId_Version",
                table: "WorkOrderTrialEvents",
                columns: new[] { "OrderId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialExecutions_EstimateId",
                table: "WorkOrderTrialExecutions",
                column: "EstimateId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialIntervals_AssignmentId",
                table: "WorkOrderTrialIntervals",
                column: "AssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialIntervals_UserId_EndUtc",
                table: "WorkOrderTrialIntervals",
                columns: new[] { "UserId", "EndUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialParts_RequestId",
                table: "WorkOrderTrialParts",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialParts_TaskId",
                table: "WorkOrderTrialParts",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialParts_WarehouseId",
                table: "WorkOrderTrialParts",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialQuality_TaskId_Revision_OccurredUtc",
                table: "WorkOrderTrialQuality",
                columns: new[] { "TaskId", "Revision", "OccurredUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialTasks_EstimateLineId",
                table: "WorkOrderTrialTasks",
                column: "EstimateLineId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialTasks_OrderId_EstimateLineId",
                table: "WorkOrderTrialTasks",
                columns: new[] { "OrderId", "EstimateLineId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialWarrantyCases_NewOrderId",
                table: "WorkOrderTrialWarrantyCases",
                column: "NewOrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialWarrantyCases_SourceOrderId",
                table: "WorkOrderTrialWarrantyCases",
                column: "SourceOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTrialWarrantyCases_SourceTaskId",
                table: "WorkOrderTrialWarrantyCases",
                column: "SourceTaskId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryWorkOrderTrialMovements");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialEvents");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialIntervals");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialQuality");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialWarrantyCases");

            migrationBuilder.DropTable(
                name: "InventoryWorkOrderTrialStock");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialParts");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialAssignments");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialTasks");

            migrationBuilder.DropTable(
                name: "WorkOrderTrialExecutions");
        }
    }
}

