namespace TrainingManagementSystem.Enums
{
    public enum UserRole { Admin, HRManager, Trainer, Employee, Supervisor }

    public enum CourseStatus { Draft, PendingApproval, Approved, Published, Archived, Rejected }

    public enum CourseLevel { Basic, Intermediate, Advanced }

    public enum CourseFormat { Online, Offline, Hybrid }

    public enum BatchStatus { Planned, OpenForRegistration, RegistrationClosed, Ongoing, Completed, Cancelled }

    public enum EnrollmentStatus
    {
        Submitted, PendingSupervisorApproval, Approved, Rejected,
        InProgress, Completed, Failed, Withdrawn, NoShow
    }

    public enum AttendanceStatus { Present, Late, Excused, Absent }

    public enum QuizSubmissionStatus { NotStarted, InProgress, Submitted, Graded, Passed, Failed }

    public enum QuestionType { SingleChoice, MultipleChoice, TrueFalse }

    public enum CertificateStatus { NotEligible, Eligible, Issued, Revoked, Expired }

    public enum ApprovalType { CourseApproval, EnrollmentApproval }

    public enum ApprovalStatus { Pending, Approved, Rejected }
}
