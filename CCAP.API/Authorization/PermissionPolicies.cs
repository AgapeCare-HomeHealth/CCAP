using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using CCAP.Application.Authorization;

namespace CCAP.API.Authorization;

public static class PermissionPolicies
{
    public const string DashboardView = PermissionCodes.DashboardView;
    public const string UsersView = PermissionCodes.UsersView;
    public const string UsersManage = PermissionCodes.UsersManage;
    public const string UsersDelete = PermissionCodes.UsersDelete;
    public const string RolesView = PermissionCodes.RolesView;
    public const string RolesManage = PermissionCodes.RolesManage;
    public const string RolesDelete = PermissionCodes.RolesDelete;
    public const string PatientsView = PermissionCodes.PatientsView;
    public const string PatientsManage = PermissionCodes.PatientsManage;
    public const string PatientsViewAll = PermissionCodes.PatientsViewAll;
    public const string PatientsManageAll = PermissionCodes.PatientsManageAll;
    public const string PatientsArchivedView = PermissionCodes.PatientsArchivedView;
    public const string PatientsAuditView = PermissionCodes.PatientsAuditView;
    public const string PatientsArchive = PermissionCodes.PatientsArchive;
    public const string PatientsDelete = PermissionCodes.PatientsDelete;
    public const string PatientRecordsDelete = PermissionCodes.PatientRecordsDelete;
    public const string PatientsCloseEpisode = PermissionCodes.PatientsCloseEpisode;
    public const string ReferralsView = PermissionCodes.ReferralsView;
    public const string ReferralsManage = PermissionCodes.ReferralsManage;
    public const string ReferralTrackerView = PermissionCodes.ReferralTrackerView;
    // Compatibility aliases for existing controllers while they are migrated.
    public const string ReferralTrackerManage = PermissionCodes.ReferralTrackerManageAssigned;
    public const string ReferralTrackerAdmin = PermissionCodes.ReferralTrackerManageAll;
    public const string ReferralTrackerCreate = PermissionCodes.ReferralTrackerCreate;
    public const string ReferralTrackerManageAssigned = PermissionCodes.ReferralTrackerManageAssigned;
    public const string ReferralTrackerManageAll = PermissionCodes.ReferralTrackerManageAll;
    public const string ReferralTrackerMarketingNoteEdit = PermissionCodes.ReferralTrackerMarketingNoteEdit;
    public const string ReferralTrackerArchive = PermissionCodes.ReferralTrackerArchive;
    public const string FaxView = PermissionCodes.FaxView;
    public const string FaxManage = PermissionCodes.FaxManage;
    public const string NotificationsView = PermissionCodes.NotificationsView;
    public const string NotificationsManage = PermissionCodes.NotificationsManage;
    public const string NotesView = PermissionCodes.NotesView;
    public const string NotesManage = PermissionCodes.NotesManage;
    public const string LabsView = PermissionCodes.LabsView;
    public const string LabsManage = PermissionCodes.LabsManage;
    public const string SuppliesView = PermissionCodes.SuppliesView;
    public const string SuppliesManage = PermissionCodes.SuppliesManage;
    public const string FoleyView = PermissionCodes.FoleyView;
    public const string FoleyManage = PermissionCodes.FoleyManage;
    public const string OrdersView = PermissionCodes.OrdersView;
    public const string OrdersManage = PermissionCodes.OrdersManage;
    public const string LookupOptionsView = PermissionCodes.LookupOptionsView;
    public const string LookupOptionsAdminView = PermissionCodes.LookupOptionsAdminView;
    public const string LookupOptionsManage = PermissionCodes.LookupOptionsManage;
    public const string LookupOptionsDelete = PermissionCodes.LookupOptionsDelete;
    public const string SchedulingView = PermissionCodes.SchedulingView;
    public const string SchedulingManage = PermissionCodes.SchedulingManage;
    public const string SchedulingViewAll = PermissionCodes.SchedulingViewAll;
    public const string SchedulingManageAll = PermissionCodes.SchedulingManageAll;
    public const string SchedulingDelete = PermissionCodes.SchedulingDelete;
    public const string PatientImportView = PermissionCodes.PatientImportView;
    public const string PatientImportManage = PermissionCodes.PatientImportManage;
    public const string ReferralImportView = PermissionCodes.ReferralImportView;
    public const string ReferralImportManage = PermissionCodes.ReferralImportManage;
    public const string CalendarImportView = PermissionCodes.CalendarImportView;
    public const string CalendarImportManage = PermissionCodes.CalendarImportManage;
    public const string AnnouncementsView = PermissionCodes.AnnouncementsView;
    public const string AnnouncementsManage = PermissionCodes.AnnouncementsManage;
    public const string ServiceTypesView = PermissionCodes.ServiceTypesView;

    public static void AddCcapPolicies(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler,
            PermissionAuthorizationHandler>();

        services.AddAuthorization(options =>
        {
            Add(options, DashboardView);
            Add(options, UsersView);
            Add(options, UsersManage);
            Add(options, RolesView);
            Add(options, RolesManage);
            Add(options, PatientsView);
            Add(options, PatientsManage);
            Add(options, ReferralsView);
            Add(options, ReferralsManage);
            Add(options, ReferralTrackerView);
            Add(options, ReferralTrackerCreate);
            Add(options, ReferralTrackerManageAssigned);
            Add(options, ReferralTrackerManageAll);
            Add(options, ReferralTrackerMarketingNoteEdit);
            Add(options, ReferralTrackerArchive);
            Add(options, PatientsViewAll);
            Add(options, PatientsManageAll);
            Add(options, PatientsArchivedView);
            Add(options, PatientsAuditView);
            Add(options, PatientsArchive);
            Add(options, PatientsDelete);
            Add(options, PatientRecordsDelete);
            Add(options, PatientsCloseEpisode);
            Add(options, UsersDelete);
            Add(options, RolesDelete);
            Add(options, LookupOptionsDelete);
            Add(options, SchedulingViewAll);
            Add(options, SchedulingManageAll);
            Add(options, SchedulingDelete);
            Add(options, PatientImportView);
            Add(options, PatientImportManage);
            Add(options, ReferralImportView);
            Add(options, ReferralImportManage);
            Add(options, CalendarImportView);
            Add(options, CalendarImportManage);
            Add(options, AnnouncementsView);
            Add(options, AnnouncementsManage);
            Add(options, ServiceTypesView);
            Add(options, FaxView);
            Add(options, FaxManage);
            Add(options, NotificationsView);
            Add(options, NotificationsManage);
            Add(options, NotesView);
            Add(options, NotesManage);
            Add(options, LabsView);
            Add(options, LabsManage);
            Add(options, SuppliesView);
            Add(options, SuppliesManage);
            Add(options, FoleyView);
            Add(options, FoleyManage);
            Add(options, OrdersView);
            Add(options, OrdersManage);
            Add(options, LookupOptionsView);
            Add(options, LookupOptionsAdminView);
            Add(options, LookupOptionsManage);
            Add(options, SchedulingView);
            Add(options, SchedulingManage);
        });
    }

    private static void Add(
        AuthorizationOptions options, string permission) =>
        options.AddPolicy(permission, p =>
            p.Requirements.Add(new PermissionRequirement(permission)));
}
