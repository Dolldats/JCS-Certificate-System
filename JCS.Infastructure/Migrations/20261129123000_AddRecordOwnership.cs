using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JCS.Infastructure.Migrations;

public partial class AddRecordOwnership : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>("CreatedBy", "Events", maxLength: 100, nullable: true);
        migrationBuilder.AddColumn<string>("CreatedBy", "Certificates", maxLength: 100, nullable: true);
        migrationBuilder.AddColumn<string>("OwnerMembershipId", "AuditLogs", maxLength: 100, nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn("CreatedBy", "Events");
        migrationBuilder.DropColumn("CreatedBy", "Certificates");
        migrationBuilder.DropColumn("OwnerMembershipId", "AuditLogs");
    }
}
