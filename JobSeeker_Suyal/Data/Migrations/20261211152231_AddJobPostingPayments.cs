using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobSeeker_Suyal.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJobPostingPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobPostingPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Pidx = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PurchaseOrderName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AmountPaisa = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PendingJobJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedJobId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPostingPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobPostingPayments_Jobs_CreatedJobId",
                        column: x => x.CreatedJobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_JobPostingPayments_Users_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobPostingPayments_CompanyId",
                table: "JobPostingPayments",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPostingPayments_CreatedJobId",
                table: "JobPostingPayments",
                column: "CreatedJobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPostingPayments_Pidx",
                table: "JobPostingPayments",
                column: "Pidx",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPostingPayments_Status",
                table: "JobPostingPayments",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobPostingPayments");
        }
    }
}
