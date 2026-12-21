using CCAP.Domain.Entities;

namespace CCAP.Application.Features.Patients.OrderManagement;

internal static class PatientOrderManagementCommandRules
{
    public static void ValidateFields(
        string patientName,
        string activityType,
        DateOnly orderDate,
        string label,
        DateOnly dueDate,
        string status)
    {
        if (string.IsNullOrWhiteSpace(patientName)) throw new ArgumentException("Patient name is required.");
        if (patientName.Trim().Length > 200) throw new ArgumentException("Patient name cannot exceed 200 characters.");
        if (string.IsNullOrWhiteSpace(activityType)) throw new ArgumentException("Activity type is required.");
        if (activityType.Trim().Length > 200) throw new ArgumentException("Activity type cannot exceed 200 characters.");
        if (orderDate == default) throw new ArgumentException("Order date is required.");
        if (!PatientOrderManagementOptions.Labels.Contains(label, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Select a valid order label.");
        if (dueDate == default) throw new ArgumentException("Due date is required.");
        if (!PatientOrderManagementOptions.Statuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Select a valid order status.");
    }
}
