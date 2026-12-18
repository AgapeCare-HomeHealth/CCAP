using CCAP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CCAP.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261209000000_AddRolesAndScopedPermissions")]
public partial class AddRolesAndScopedPermissions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DECLARE @NewPermissions TABLE (PermissionCode nvarchar(100), PermissionName nvarchar(150), Module nvarchar(100));
            INSERT INTO @NewPermissions VALUES
            ('users.delete','Delete Users','Users'), ('roles.delete','Delete Roles','Roles'),
            ('patients.view.all','View All Patients','Patients'), ('patients.manage.all','Manage All Patients','Patients'),
            ('patients.archived.view','View Archived Patients','Patients'), ('patients.audit.view','View Patient Audit Log','Patients'),
            ('patients.archive','Archive or mark patients as non-admit','Patients'), ('patients.delete','Delete Patients','Patients'),
            ('patients.records.delete','Delete Patient Care Records','Patients'), ('patients.close-episode','Close Patient Episode','Patients'),
            ('referral-tracker.view','View Referral Tracker','Referral Tracker'), ('referral-tracker.create','Create Referral Tracker Entries','Referral Tracker'),
            ('referral-tracker.manage-assigned','Edit Assigned Tracker Entries','Referral Tracker'), ('referral-tracker.manage-all','Edit All Tracker Entries','Referral Tracker'),
            ('referral-tracker.marketing-note.edit','Edit First Marketing Note','Referral Tracker'), ('referral-tracker.archive','Archive Referral Tracker Entries','Referral Tracker'),
            ('scheduling.view.all','View All Schedules','Scheduling'), ('scheduling.manage.all','Manage All Schedules','Scheduling'),
            ('scheduling.delete','Delete Scheduled Visits','Scheduling'), ('lookups.delete','Delete Lookup and Service Types','Administration'),
            ('patient-import.view','View Patient Import','Administration'), ('patient-import.manage','Manage Patient Imports','Administration'),
            ('referral-import.view','View Referral Import','Administration'), ('referral-import.manage','Manage Referral Imports','Administration'),
            ('calendar-import.view','View Calendar Import','Administration'), ('calendar-import.manage','Manage Calendar Imports','Administration'),
            ('announcements.view','View Announcements Management','Administration'), ('announcements.manage','Manage Announcements','Administration'),
            ('service-types.view','View Service Types','Administration'),
            ('lookups.admin.view','View Lookup Options Administration','Administration');

            INSERT INTO dbo.Permissions (PermissionId, PermissionCode, PermissionName, Module)
            SELECT NEWID(), n.PermissionCode, n.PermissionName, n.Module
            FROM @NewPermissions n
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Permissions p WHERE p.PermissionCode = n.PermissionCode);

            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Sub-Administrator')
                INSERT INTO dbo.Roles (RoleId, RoleName, Description, IsActive, CreatedAt)
                VALUES (NEWID(), 'Sub-Administrator', 'Broad operational access without delete, archive, Admin tab, or permission administration', 1, GETUTCDATE());
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Marketing')
                INSERT INTO dbo.Roles (RoleId, RoleName, Description, IsActive, CreatedAt)
                VALUES (NEWID(), 'Marketing', 'Referral Tracker access with first marketing note editing only', 1, GETUTCDATE());

            -- Existing Administrators keep full access to every new permission.
            INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, PermissionId)
            SELECT NEWID(), r.RoleId, p.PermissionId
            FROM dbo.Roles r CROSS JOIN dbo.Permissions p
            WHERE r.RoleName IN ('Administrator','Admin')
              AND NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId=r.RoleId AND rp.PermissionId=p.PermissionId);

            DECLARE @InitialRolePermissions TABLE (RoleName nvarchar(100), PermissionCode nvarchar(100));
            INSERT INTO @InitialRolePermissions VALUES
            ('Sub-Administrator','dashboard.view'), ('Sub-Administrator','patients.view'), ('Sub-Administrator','patients.view.all'),
            ('Sub-Administrator','patients.manage'), ('Sub-Administrator','patients.manage.all'), ('Sub-Administrator','patients.audit.view'),
            ('Sub-Administrator','referrals.view'), ('Sub-Administrator','referrals.manage'), ('Sub-Administrator','referral-tracker.view'),
            ('Sub-Administrator','referral-tracker.create'), ('Sub-Administrator','referral-tracker.manage-assigned'), ('Sub-Administrator','referral-tracker.manage-all'),
            ('Sub-Administrator','scheduling.view'), ('Sub-Administrator','scheduling.view.all'), ('Sub-Administrator','scheduling.manage'),
            ('Sub-Administrator','scheduling.manage.all'), ('Sub-Administrator','notifications.view'), ('Sub-Administrator','notifications.manage'),
            ('Sub-Administrator','notes.view'), ('Sub-Administrator','notes.manage'), ('Sub-Administrator','fax.view'), ('Sub-Administrator','fax.manage'),
            ('Sub-Administrator','labs.view'), ('Sub-Administrator','labs.manage'), ('Sub-Administrator','supplies.view'), ('Sub-Administrator','supplies.manage'),
            ('Sub-Administrator','foley.view'), ('Sub-Administrator','foley.manage'), ('Sub-Administrator','orders.view'), ('Sub-Administrator','orders.manage'),
            ('Sub-Administrator','lookups.view'),
            ('Marketing','referral-tracker.view'), ('Marketing','referral-tracker.marketing-note.edit'),
            ('Care Coordinator','referral-tracker.view'), ('Care Coordinator','referral-tracker.create'), ('Care Coordinator','referral-tracker.manage-assigned'),
            ('Care Coordinator','patients.records.delete'), ('Care Coordinator','patients.close-episode'), ('Care Coordinator','patients.archive'),
            ('Care Coordinator','scheduling.delete'),
            ('Clinician','patients.records.delete'), ('Clinician','patients.close-episode');

            INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, PermissionId)
            SELECT NEWID(), r.RoleId, p.PermissionId
            FROM @InitialRolePermissions x
            JOIN dbo.Roles r ON r.RoleName=x.RoleName
            JOIN dbo.Permissions p ON p.PermissionCode=x.PermissionCode
            WHERE NOT EXISTS (SELECT 1 FROM dbo.RolePermissions rp WHERE rp.RoleId=r.RoleId AND rp.PermissionId=p.PermissionId);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DELETE rp FROM dbo.RolePermissions rp
            JOIN dbo.Permissions p ON p.PermissionId=rp.PermissionId
            WHERE p.PermissionCode IN (
                'users.delete','roles.delete','patients.view.all','patients.manage.all','patients.archived.view','patients.audit.view',
                'patients.archive','patients.delete','patients.records.delete','patients.close-episode','referral-tracker.view',
                'referral-tracker.create','referral-tracker.manage-assigned','referral-tracker.manage-all','referral-tracker.marketing-note.edit',
                'referral-tracker.archive','scheduling.view.all','scheduling.manage.all','scheduling.delete','lookups.delete',
                'patient-import.view','patient-import.manage','referral-import.view','referral-import.manage','calendar-import.view',
                'calendar-import.manage','announcements.view','announcements.manage','service-types.view','lookups.admin.view');
            DELETE FROM dbo.Permissions WHERE PermissionCode IN (
                'users.delete','roles.delete','patients.view.all','patients.manage.all','patients.archived.view','patients.audit.view',
                'patients.archive','patients.delete','patients.records.delete','patients.close-episode','referral-tracker.view',
                'referral-tracker.create','referral-tracker.manage-assigned','referral-tracker.manage-all','referral-tracker.marketing-note.edit',
                'referral-tracker.archive','scheduling.view.all','scheduling.manage.all','scheduling.delete','lookups.delete',
                'patient-import.view','patient-import.manage','referral-import.view','referral-import.manage','calendar-import.view',
                'calendar-import.manage','announcements.view','announcements.manage','service-types.view','lookups.admin.view');
            DELETE FROM dbo.Roles WHERE RoleName IN ('Sub-Administrator','Marketing')
              AND NOT EXISTS (SELECT 1 FROM dbo.ApplicationUsers u WHERE u.RoleId=dbo.Roles.RoleId);
            """);
    }
}
