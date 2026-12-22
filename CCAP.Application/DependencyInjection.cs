using CCAP.Application.Common.Validation;
using CCAP.Application.Features.Admin.Commands.CreateRole;
using CCAP.Application.Features.Admin.Commands.DeleteRole;
using CCAP.Application.Features.Admin.Commands.SetRolePermissions;
using CCAP.Application.Features.Admin.Commands.UpdateRole;
using CCAP.Application.Features.Admin.Queries.GetRolePermissions;
using CCAP.Application.Features.Announcements.Commands.CreateAnnouncement;
using CCAP.Application.Features.Authentication.Commands.Login;
using CCAP.Application.Features.Dashboard.Queries.GetDashboard;
using CCAP.Application.Features.Notifications.Queries.GetNotifications;
using CCAP.Application.Features.Notifications.Commands.MarkNotificationRead;
using CCAP.Application.Features.Patients.Commands.AddCallNote;
using CCAP.Application.Features.Patients.Commands.AddServiceOrder;
using CCAP.Application.Features.Patients.Commands.AddCareLog;
using CCAP.Application.Features.Patients.Commands.DeletePatient;
using CCAP.Application.Features.Patients.Commands.DeletePatientCareLog;
using CCAP.Application.Features.Patients.Commands.DeletePatientServiceOrder;
using CCAP.Application.Features.Patients.Commands.CreatePatientOrderManagementEntry;
using CCAP.Application.Features.Patients.Commands.UpdatePatientOrderManagementEntry;
using CCAP.Application.Features.Patients.Commands.DeletePatientOrderManagementEntry;
using CCAP.Application.Features.Patients.Commands.MarkPatientNonAdmit;
using CCAP.Application.Features.Patients.Queries.GetPatientAuditLog;
using CCAP.Application.Features.Patients.Commands.ArchivePatient;
using CCAP.Application.Features.Patients.Commands.CompleteCare;
using CCAP.Application.Features.Patients.Commands.CompleteCompliance;
using CCAP.Application.Features.Patients.Commands.CompleteSoc;
using CCAP.Application.Features.Patients.Commands.ScheduleSoc;
using CCAP.Application.Features.Patients.Commands.UpdateInsurance;
using CCAP.Application.Features.Patients.Commands.UpdatePatient;
using CCAP.Application.Features.Patients.Commands.UpdatePatientCareLog;
using CCAP.Application.Features.Patients.Commands.UpdatePatientRemark;
using CCAP.Application.Features.Patients.Commands.UpdateWorkflowDetails;
using CCAP.Application.Features.Patients.Commands.CompleteTask;
using CCAP.Application.Features.Referrals.Commands.CreateReferralIntake;
using CCAP.Application.Features.Referrals.Commands.ArchiveReferralTrackerEntry;
using CCAP.Application.Features.Referrals.Commands.ArchiveReferralTrackerEntries;
using CCAP.Application.Features.Referrals.Commands.UpdateReferralTrackerEntry;
using CCAP.Application.Features.Referrals.Commands.UpdateReferralTrackerDetails;
using CCAP.Application.Features.Scheduling.Commands.AddSchedules;
using CCAP.Application.Features.Users.Commands.ActivateUser;
using CCAP.Application.Features.Users.Commands.CreateUser;
using CCAP.Application.Features.Users.Commands.DeactivateUser;
using CCAP.Application.Features.Users.Commands.DeleteUser;
using CCAP.Application.Features.Users.Commands.UpdateUser;
using CCAP.Application.Features.Users.Queries.GetUserById;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CCAP.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(DependencyInjection).Assembly));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(RequestValidationBehavior<,>));

        // =========================================================
        // ANNOUNCEMENTS
        // =========================================================

        services.AddTransient<
            IRequestValidator<CreateAnnouncementCommand>,
            CreateAnnouncementCommandValidator>();

        // =========================================================
        // NOTIFICATIONS
        // =========================================================

        services.AddTransient<
            IRequestValidator<GetNotificationsQuery>,
            GetNotificationsQueryValidator>();

        services.AddTransient<IRequestValidator<MarkNotificationReadCommand>, MarkNotificationReadCommandValidator>();

        // =========================================================
        // ADMIN
        // =========================================================

        services.AddTransient<
            IRequestValidator<CreateRoleCommand>,
            CreateRoleCommandValidator>();

        services.AddTransient<
            IRequestValidator<UpdateRoleCommand>,
            UpdateRoleCommandValidator>();

        services.AddTransient<
            IRequestValidator<SetRolePermissionsCommand>,
            SetRolePermissionsCommandValidator>();

        services.AddTransient<
            IRequestValidator<DeleteRoleCommand>,
            DeleteRoleCommandValidator>();

        services.AddTransient<
            IRequestValidator<GetRolePermissionsQuery>,
            GetRolePermissionsQueryValidator>();

        // =========================================================
        // USERS
        // =========================================================

        services.AddTransient<
            IRequestValidator<CreateUserCommand>,
            CreateUserCommandValidator>();

        services.AddTransient<
            IRequestValidator<UpdateUserCommand>,
            UpdateUserCommandValidator>();

        services.AddTransient<
            IRequestValidator<DeleteUserCommand>,
            DeleteUserCommandValidator>();

        services.AddTransient<
            IRequestValidator<ActivateUserCommand>,
            ActivateUserCommandValidator>();

        services.AddTransient<
            IRequestValidator<DeactivateUserCommand>,
            DeactivateUserCommandValidator>();

        services.AddTransient<
            IRequestValidator<GetUserByIdQuery>,
            GetUserByIdQueryValidator>();

        // =========================================================
        // PATIENTS
        // =========================================================

        services.AddTransient<
            IRequestValidator<AddCallNoteCommand>,
            AddCallNoteCommandValidator>();

        services.AddScoped<IRequestValidator<AddServiceOrderCommand>, AddServiceOrderCommandValidator>();
        services.AddTransient<IRequestValidator<AddCareLogCommand>, AddCareLogCommandValidator>();
        services.AddTransient<IRequestValidator<UpdatePatientCareLogCommand>, UpdatePatientCareLogCommandValidator>();
        services.AddTransient<IRequestValidator<DeletePatientCareLogCommand>, DeletePatientCareLogCommandValidator>();
        services.AddTransient<IRequestValidator<DeletePatientServiceOrderCommand>, DeletePatientServiceOrderCommandValidator>();
        services.AddTransient<IRequestValidator<CreatePatientOrderManagementEntryCommand>, CreatePatientOrderManagementEntryCommandValidator>();
        services.AddTransient<IRequestValidator<UpdatePatientOrderManagementEntryCommand>, UpdatePatientOrderManagementEntryCommandValidator>();
        services.AddTransient<IRequestValidator<DeletePatientOrderManagementEntryCommand>, DeletePatientOrderManagementEntryCommandValidator>();
        services.AddTransient<IRequestValidator<MarkPatientNonAdmitCommand>, MarkPatientNonAdmitCommandValidator>();
        services.AddTransient<IRequestValidator<DeletePatientCommand>, DeletePatientCommandValidator>();

        services.AddTransient<
            IRequestValidator<ArchivePatientCommand>,
            ArchivePatientCommandValidator>();

        services.AddTransient<
            IRequestValidator<CompleteCareCommand>,
            CompleteCareCommandValidator>();

        services.AddTransient<IRequestValidator<CompleteComplianceCommand>, CompleteComplianceCommandValidator>();
        services.AddTransient<IRequestValidator<CompleteSocCommand>, CompleteSocCommandValidator>();
        services.AddTransient<IRequestValidator<ScheduleSocCommand>, ScheduleSocCommandValidator>();
        services.AddTransient<IRequestValidator<UpdateInsuranceCommand>, UpdateInsuranceCommandValidator>();
        services.AddTransient<IRequestValidator<UpdatePatientCommand>, UpdatePatientCommandValidator>();
        services.AddTransient<IRequestValidator<UpdatePatientRemarkCommand>, UpdatePatientRemarkCommandValidator>();
        services.AddTransient<IRequestValidator<UpdateWorkflowDetailsCommand>, UpdateWorkflowDetailsCommandValidator>();
        services.AddTransient<IRequestValidator<CompleteTaskCommand>, CompleteTaskCommandValidator>();

        // =========================================================
        // SCHEDULING
        // =========================================================

        services.AddTransient<
            IRequestValidator<AddSchedulesCommand>,
            AddSchedulesCommandValidator>();

        // =========================================================
        // AUTHENTICATION
        // =========================================================

        services.AddTransient<
            IRequestValidator<LoginCommand>,
            LoginCommandValidator>();

        // =========================================================
        // REFERRALS
        // =========================================================

        services.AddTransient<
            IRequestValidator<CreateReferralIntakeCommand>,
            CreateReferralIntakeValidator>();

        services.AddTransient<
            IRequestValidator<UpdateReferralTrackerEntryCommand>,
            UpdateReferralTrackerEntryCommandValidator>();
        services.AddTransient<
            IRequestValidator<UpdateReferralTrackerDetailsCommand>,
            UpdateReferralTrackerDetailsCommandValidator>();
        services.AddTransient<
            IRequestValidator<ArchiveReferralTrackerEntryCommand>,
            ArchiveReferralTrackerEntryCommandValidator>();
        services.AddTransient<
            IRequestValidator<ArchiveReferralTrackerEntriesCommand>,
            ArchiveReferralTrackerEntriesCommandValidator>();

        // =========================================================
        // DASHBOARD
        // =========================================================

        services.AddTransient<
            IRequestValidator<GetDashboardQuery>,
            GetDashboardQueryValidator>();


        return services;
    }
}
