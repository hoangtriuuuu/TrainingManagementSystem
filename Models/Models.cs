using TrainingManagementSystem.Enums;

namespace TrainingManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Username { get; set; } = "";
        public UserRole Role { get; set; }
        public int DepartmentId { get; set; }
        public string? AvatarInitials => FullName.Length >= 2 ? FullName.Substring(0, 2).ToUpper() : FullName.ToUpper();
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        // Supervisor reference
        public int? SupervisorId { get; set; }
    }

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
        public int ManagerId { get; set; }
    }

    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Objectives { get; set; } = "";
        public int DurationHours { get; set; }
        public CourseFormat Format { get; set; }
        public CourseLevel Level { get; set; }
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
        public int? PrerequisiteCourseId { get; set; }
        public decimal PassScore { get; set; } = 70;
        public bool HasCertificate { get; set; } = true;
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PublishedAt { get; set; }
        public string? RejectionReason { get; set; }
        public bool RequiresSupervisorApproval { get; set; } = true;
        // Navigation
        public List<CourseModule> Modules { get; set; } = new();
        public List<Quiz> Quizzes { get; set; } = new();
    }

    public class CourseModule
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Order { get; set; }
        public List<Lesson> Lessons { get; set; } = new();
    }

    public class Lesson
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public string? VideoUrl { get; set; }
        public string? DocumentUrl { get; set; }
        public int Order { get; set; }
        public bool IsMandatory { get; set; } = true;
        public int DurationMinutes { get; set; }
    }

    public class Batch
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public int CourseId { get; set; }
        public string ClassName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public int MaxEnrollments { get; set; }
        public int TrainerId { get; set; }
        public BatchStatus Status { get; set; } = BatchStatus.Planned;
        public CourseFormat Format { get; set; }
        public string Location { get; set; } = "";
        public string Schedule { get; set; } = "";
        public decimal MinAttendanceRate { get; set; } = 80;
        public decimal PassScore { get; set; } = 70;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CreatedByUserId { get; set; }
    }

    public class Enrollment
    {
        public int Id { get; set; }
        public int BatchId { get; set; }
        public int UserId { get; set; }
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Submitted;
        public DateTime EnrolledAt { get; set; } = DateTime.Now;
        public DateTime? ApprovedAt { get; set; }
        public string? RejectionReason { get; set; }
        public int? ApprovedByUserId { get; set; }
        public string? FailReason { get; set; }
        // Progress
        public decimal AttendanceRate { get; set; }
        public decimal? FinalScore { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class AttendanceSession
    {
        public int Id { get; set; }
        public int BatchId { get; set; }
        public string Title { get; set; } = "";
        public DateTime SessionDate { get; set; }
        public string TimeSlot { get; set; } = "";
        public bool IsCompleted { get; set; }
        public int TrainerId { get; set; }
        public List<AttendanceRecord> Records { get; set; } = new();
    }

    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int EnrollmentId { get; set; }
        public int UserId { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;
        public string? Note { get; set; }
        public DateTime? CheckedAt { get; set; }
    }

    public class Quiz
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int TimeLimitMinutes { get; set; } = 30;
        public decimal PassScore { get; set; } = 70;
        public int MaxAttempts { get; set; } = 3;
        public bool IsActive { get; set; } = true;
        public List<QuizQuestion> Questions { get; set; } = new();
    }

    public class QuizQuestion
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public string QuestionText { get; set; } = "";
        public QuestionType Type { get; set; }
        public int Points { get; set; } = 10;
        public int Order { get; set; }
        public List<QuizOption> Options { get; set; } = new();
    }

    public class QuizOption
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; } = "";
        public bool IsCorrect { get; set; }
        public char OptionLabel { get; set; }
    }

    public class QuizSubmission
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public int EnrollmentId { get; set; }
        public int UserId { get; set; }
        public int AttemptNumber { get; set; } = 1;
        public QuizSubmissionStatus Status { get; set; } = QuizSubmissionStatus.NotStarted;
        public DateTime? StartedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? Score { get; set; }
        public decimal? ScorePercent { get; set; }
        public List<QuizAnswer> Answers { get; set; } = new();
    }

    public class QuizAnswer
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public int QuestionId { get; set; }
        public List<int> SelectedOptionIds { get; set; } = new();
        public bool IsCorrect { get; set; }
        public decimal PointsEarned { get; set; }
    }

    public class Certificate
    {
        public int Id { get; set; }
        public string CertificateCode { get; set; } = "";
        public string VerificationCode { get; set; } = "";
        public int EnrollmentId { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int BatchId { get; set; }
        public CertificateStatus Status { get; set; } = CertificateStatus.Issued;
        public DateTime IssuedAt { get; set; } = DateTime.Now;
        public DateTime? ExpiresAt { get; set; }
        public decimal FinalScore { get; set; }
    }

    public class ApprovalRequest
    {
        public int Id { get; set; }
        public ApprovalType Type { get; set; }
        public int ReferenceId { get; set; } // CourseId or EnrollmentId
        public string ReferenceTitle { get; set; } = "";
        public int RequestedByUserId { get; set; }
        public int? AssignedToUserId { get; set; }
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
        public string? Comment { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.Now;
        public DateTime? ProcessedAt { get; set; }
        public int? ProcessedByUserId { get; set; }
    }

    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? ActionUrl { get; set; }
        public string Type { get; set; } = "info"; // info, success, warning, danger
    }

    public class AuditLog
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string Action { get; set; } = "";
        public string ObjectType { get; set; } = "";
        public string ObjectId { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? IpAddress { get; set; }
    }
}
