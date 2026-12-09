namespace CCAP.Application.Authorization;

/// <summary>
/// Stable permission identifiers shared by API authorization, role seeding,
/// and the web application's page navigation.
/// </summary>
public static class PermissionCodes
{
    public const string DashboardView = "dashboard.view";
    public const string UsersView = "users.view";
    public const string UsersManage = "users.manage";
    public const string UsersDelete = "users.delete";
    public const string RolesView = "roles.view";
    public const string RolesManage = "roles.manage";
    public const string RolesDelete = "roles.delete";
    public const string PatientsView = "patients.view";
    public const string PatientsManage = "patients.manage";
    public const string PatientsViewAll = "patients.view.all";
    public const string PatientsManageAll = "patients.manage.all";
    public const string PatientsArchivedView = "patients.archived.view";
    public const string PatientsAuditView = "patients.audit.view";
    public const string PatientsArchive = "patients.archive";
    public const string PatientsDelete = "patients.delete";
    public const string PatientRecordsDelete = "patients.records.delete";
    public const string PatientsCloseEpisode = "patients.close-episode";
    public const string ReferralsView = "referrals.view";
    public const string ReferralsManage = "referrals.manage";
    public const string ReferralTrackerView = "referral-tracker.view";
    public const string ReferralTrackerCreate = "referral-tracker.create";
    public const string ReferralTrackerManageAssigned = "referral-tracker.manage-assigned";
    public const string ReferralTrackerManageAll = "referral-tracker.manage-all";
    public const string ReferralTrackerMarketingNoteEdit = "referral-tracker.marketing-note.edit";
    public const string ReferralTrackerArchive = "referral-tracker.archive";
    public const string SchedulingView = "scheduling.view";
    public const string SchedulingManage = "scheduling.manage";
    public const string SchedulingViewAll = "scheduling.view.all";
    public const string SchedulingManageAll = "scheduling.manage.all";
    public const string SchedulingDelete = "scheduling.delete";
    public const string NotificationsView = "notifications.view";
    public const string NotificationsManage = "notifications.manage";
    public const string NotesView = "notes.view";
    public const string NotesManage = "notes.manage";
    public const string FaxView = "fax.view";
    public const string FaxManage = "fax.manage";
    public const string LabsView = "labs.view";
    public const string LabsManage = "labs.manage";
    public const string SuppliesView = "supplies.view";
    public const string SuppliesManage = "supplies.manage";
    public const string FoleyView = "foley.view";
    public const string FoleyManage = "foley.manage";
    public const string OrdersView = "orders.view";
    public const string OrdersManage = "orders.manage";
    public const string LookupOptionsView = "lookups.view";
    public const string LookupOptionsAdminView = "lookups.admin.view";
    public const string LookupOptionsManage = "lookups.manage";
    public const string LookupOptionsDelete = "lookups.delete";
    public const string PatientImportView = "patient-import.view";
    public const string PatientImportManage = "patient-import.manage";
    public const string ReferralImportView = "referral-import.view";
    public const string ReferralImportManage = "referral-import.manage";
    public const string CalendarImportView = "calendar-import.view";
    public const string CalendarImportManage = "calendar-import.manage";
    public const string AnnouncementsView = "announcements.view";
    public const string AnnouncementsManage = "announcements.manage";
    public const string ServiceTypesView = "service-types.view";
}
