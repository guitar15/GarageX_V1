using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageX.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class HrEmployeeDirectory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_HrJobPositionDrafts_CompanyId_Id",
                table: "HrJobPositionDrafts",
                columns: new[] { "CompanyId", "Id" });

            migrationBuilder.CreateTable(
                name: "HrEmployees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    DepartmentId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    PositionId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    PrimaryBranchId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    SupervisorId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    EmployeeStartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EmploymentType = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Phone = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CompanyId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Archived = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    UpdatedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HrEmployees", x => x.Id);
                    table.UniqueConstraint("AK_HrEmployees_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.ForeignKey(
                        name: "FK_HrEmployees_AuthUsers_CompanyId_UserId",
                        columns: x => new { x.CompanyId, x.UserId },
                        principalTable: "AuthUsers",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HrEmployees_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HrEmployees_CompanyBranches_CompanyId_PrimaryBranchId",
                        columns: x => new { x.CompanyId, x.PrimaryBranchId },
                        principalTable: "CompanyBranches",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HrEmployees_HrDepartmentDrafts_CompanyId_DepartmentId",
                        columns: x => new { x.CompanyId, x.DepartmentId },
                        principalTable: "HrDepartmentDrafts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HrEmployees_HrEmployees_CompanyId_SupervisorId",
                        columns: x => new { x.CompanyId, x.SupervisorId },
                        principalTable: "HrEmployees",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HrEmployees_HrJobPositionDrafts_CompanyId_PositionId",
                        columns: x => new { x.CompanyId, x.PositionId },
                        principalTable: "HrJobPositionDrafts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_HrEmployees_CompanyId_Code",
                table: "HrEmployees",
                columns: new[] { "CompanyId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HrEmployees_CompanyId_DepartmentId",
                table: "HrEmployees",
                columns: new[] { "CompanyId", "DepartmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_HrEmployees_CompanyId_PositionId",
                table: "HrEmployees",
                columns: new[] { "CompanyId", "PositionId" });

            migrationBuilder.CreateIndex(
                name: "IX_HrEmployees_CompanyId_PrimaryBranchId",
                table: "HrEmployees",
                columns: new[] { "CompanyId", "PrimaryBranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_HrEmployees_CompanyId_SupervisorId",
                table: "HrEmployees",
                columns: new[] { "CompanyId", "SupervisorId" });

            migrationBuilder.CreateIndex(
                name: "IX_HrEmployees_CompanyId_UserId",
                table: "HrEmployees",
                columns: new[] { "CompanyId", "UserId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HrEmployees");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HrJobPositionDrafts_CompanyId_Id",
                table: "HrJobPositionDrafts");
        }
    }
}
