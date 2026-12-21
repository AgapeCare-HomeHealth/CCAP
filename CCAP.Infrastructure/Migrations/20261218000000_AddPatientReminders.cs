using CCAP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CCAP.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261218000000_AddPatientReminders")]
public partial class AddPatientReminders : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PatientReminders",
            schema: "dbo",
            columns: table => new
            {
                PatientReminderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssignedToUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PatientReminders", x => x.PatientReminderId);
                table.ForeignKey(
                    name: "FK_PatientReminders_ApplicationUsers_AssignedToUserId",
                    column: x => x.AssignedToUserId,
                    principalTable: "ApplicationUsers",
                    principalColumn: "UserId",
                    principalSchema: "dbo",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PatientReminders_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "PatientId",
                    principalSchema: "dbo",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_PatientReminders_AssignedToUserId_Status_DueDate", "PatientReminders",
            new[] { "AssignedToUserId", "Status", "DueDate" }, schema: "dbo");
        migrationBuilder.CreateIndex("IX_PatientReminders_PatientId", "PatientReminders", "PatientId", schema: "dbo");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "PatientReminders", schema: "dbo");
}
