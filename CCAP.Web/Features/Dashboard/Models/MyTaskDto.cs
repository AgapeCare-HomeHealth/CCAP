namespace CCAP.Web.Features.Dashboard.Models
{
    public class MyTaskDto
    {
        public Guid TransactionId { get; set; }

        public Guid PatientId { get; set; }

        public string Priority { get; set; } = "";

        public string TaskName { get; set; } = "";

        public string PatientName { get; set; } = "";

        public DateTime DueDate { get; set; }

        public string AssignedTo { get; set; } = "";

        public Guid? PrimaryCareCoordinatorId { get; set; }

        public string PrimaryCareCoordinatorName { get; set; } = "";

        public Guid? SecondaryCareCoordinatorId { get; set; }

        public string SecondaryCareCoordinatorName { get; set; } = "";

        public Guid? BackupCareCoordinatorId { get; set; }

        public string BackupCareCoordinatorName { get; set; } = "";

        public string AssignedClinician { get; set; } = "Unassigned";

        public string CurrentStage { get; set; } = "";
    public string PatientCoordinatorRole { get; set; } = "Not Assigned";
    }
}
