using CCAP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CCAP.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261214000000_AddPatientOrderManagementEntries")]
public partial class AddPatientOrderManagementEntries : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PatientOrderManagementEntries",
            schema: "dbo",
            columns: table => new
            {
                PatientOrderManagementEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PatientName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ActivityType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                OrderDate = table.Column<DateOnly>(type: "date", nullable: false),
                Label = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PatientOrderManagementEntries", x => x.PatientOrderManagementEntryId);
                table.ForeignKey(
                    name: "FK_PatientOrderManagementEntries_ApplicationUsers_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalSchema: "dbo",
                    principalTable: "ApplicationUsers",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PatientOrderManagementEntries_Patients_PatientId",
                    column: x => x.PatientId,
                    principalSchema: "dbo",
                    principalTable: "Patients",
                    principalColumn: "PatientId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PatientOrderManagementEntries_CreatedByUserId",
            schema: "dbo",
            table: "PatientOrderManagementEntries",
            column: "CreatedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_PatientOrderManagementEntries_PatientId_DueDate",
            schema: "dbo",
            table: "PatientOrderManagementEntries",
            columns: new[] { "PatientId", "DueDate" });
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "PatientOrderManagementEntries", schema: "dbo");
}
