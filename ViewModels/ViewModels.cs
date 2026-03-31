using System.ComponentModel.DataAnnotations;
using TrainingManagementSystem.Enums;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.ViewModels
{
    // ============== AUTH ==============
    public class LoginViewModel
    {
        public int SelectedUserId { get; set; }
        public List<User> AvailableUsers { get; set; } = new();
    }

    // ============== DASHBOARD ==============
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalBatches { get; set; }
        public int TotalEnrollments { get; set; }
        public List<AuditLog> RecentLogs { get; set; } = new();
        public Dictionary<string, int> CoursesByStatus { get; set; } = new();
        public Dictionary<string, int> EnrollmentsByStatus { get; set; } = new();
    }

    public class HRDashboardViewModel
    {
        public int CourseDraft { get; set; }
        public int CoursePending { get; set; }
        public int CoursePublished { get; set; }
        public int BatchOpen { get; set; }
        public int PendingApprovals { get; set; }
        public decimal CompletionRate { get; set; }
        public List<Batch> UpcomingBatches { get; set; } = new();
        public List<ApprovalRequest> PendingRequests { get; set; } = new();
    }

    public class TrainerDashboardViewModel
    {
        public int MyBatchCount { get; set; }
        public int UpcomingSessionCount { get; set; }
        public int PendingAttendanceCount { get; set; }
        public decimal AvgPassRate { get; set; }
        public List<Batch> MyBatches { get; set; } = new();
        public List<AttendanceSession> UpcomingSessions { get; set; } = new();
    }

    public class EmployeeDashboardViewModel
    {
        public List<EnrollmentSummaryVM> MyEnrollments { get; set; } = new();
        public List<Certificate> MyCertificates { get; set; } = new();
        public List<Notification> UnreadNotifications { get; set; } = new();
        public List<Course> AvailableCourses { get; set; } = new();
        public int UnreadCount { get; set; }
    }

    public class SupervisorDashboardViewModel
    {
        public List<ApprovalRequest> PendingApprovals { get; set; } = new();
        public List<TeamMemberProgressVM> TeamProgress { get; set; } = new();
        public int TotalTeamMembers { get; set; }
        public int CompletedCount { get; set; }
        public int InProgressCount { get; set; }
        public decimal CompletionRate { get; set; }
    }

    public class TeamMemberProgressVM
    {
        public User User { get; set; } = null!;
        public List<EnrollmentSummaryVM> Enrollments { get; set; } = new();
    }

    public class EnrollmentSummaryVM
    {
        public Enrollment Enrollment { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public Batch Batch { get; set; } = null!;
        public decimal AttendanceRate { get; set; }
        public decimal? QuizScore { get; set; }
    }

    // ============== COURSE ==============
    public class CourseListViewModel
    {
        public List<CourseRowVM> Courses { get; set; } = new();
        public string? StatusFilter { get; set; }
        public string? SearchQuery { get; set; }
    }

    public class CourseRowVM
    {
        public Course Course { get; set; } = null!;
        public string CreatedByName { get; set; } = "";
        public int BatchCount { get; set; }
        public int EnrollmentCount { get; set; }
    }

    public class CourseDetailViewModel
    {
        public Course Course { get; set; } = null!;
        public string CreatedByName { get; set; } = "";
        public string? PrerequisiteTitle { get; set; }
        public List<Batch> Batches { get; set; } = new();
        public List<ApprovalRequest> ApprovalHistory { get; set; } = new();
        public bool CanEdit { get; set; }
        public bool CanSubmitApproval { get; set; }
        public bool CanPublish { get; set; }
        public bool CanCreateBatch { get; set; }
    }

    public class CourseFormViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên khóa học")]
        [StringLength(200)]
        public string Title { get; set; } = "";
        [Required]
        public string Description { get; set; } = "";
        public string Objectives { get; set; } = "";
        [Range(1, 1000)]
        public int DurationHours { get; set; } = 8;
        public CourseFormat Format { get; set; }
        public CourseLevel Level { get; set; }
        public int? PrerequisiteCourseId { get; set; }
        [Range(0, 100)]
        public decimal PassScore { get; set; } = 70;
        public bool HasCertificate { get; set; } = true;
        public bool RequiresSupervisorApproval { get; set; } = true;
        public List<Course> AvailableCourses { get; set; } = new();
        // Modules inline
        public List<ModuleInputVM> Modules { get; set; } = new();
    }

    public class ModuleInputVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Order { get; set; }
        public List<LessonInputVM> Lessons { get; set; } = new();
    }

    public class LessonInputVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public string? VideoUrl { get; set; }
        public int DurationMinutes { get; set; } = 30;
        public bool IsMandatory { get; set; } = true;
        public int Order { get; set; }
    }

    // ============== BATCH ==============
    public class BatchListViewModel
    {
        public List<BatchRowVM> Batches { get; set; } = new();
        public int? CourseIdFilter { get; set; }
        public List<Course> Courses { get; set; } = new();
    }

    public class BatchRowVM
    {
        public Batch Batch { get; set; } = null!;
        public string CourseName { get; set; } = "";
        public string TrainerName { get; set; } = "";
        public int EnrollmentCount { get; set; }
        public int SeatsLeft { get; set; }
    }

    public class BatchDetailViewModel
    {
        public Batch Batch { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public string TrainerName { get; set; } = "";
        public List<EnrollmentRowVM> Enrollments { get; set; } = new();
        public List<AttendanceSession> Sessions { get; set; } = new();
        public int SeatsLeft { get; set; }
        public bool CanOpenRegistration { get; set; }
        public bool CanCloseRegistration { get; set; }
        public bool CanStart { get; set; }
        public bool CanComplete { get; set; }
        public bool CanAddSession { get; set; }
    }

    public class BatchFormViewModel
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        [Required]
        public string ClassName { get; set; } = "";
        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today.AddDays(14);
        [Required]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(21);
        [Required]
        public DateTime RegistrationDeadline { get; set; } = DateTime.Today.AddDays(7);
        [Range(5, 200)]
        public int MaxEnrollments { get; set; } = 30;
        public int TrainerId { get; set; }
        public CourseFormat Format { get; set; }
        public string Location { get; set; } = "";
        public string Schedule { get; set; } = "";
        [Range(0, 100)]
        public decimal MinAttendanceRate { get; set; } = 80;
        [Range(0, 100)]
        public decimal PassScore { get; set; } = 70;
        public List<User> Trainers { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
    }

    // ============== ENROLLMENT ==============
    public class EnrollmentRowVM
    {
        public Enrollment Enrollment { get; set; } = null!;
        public string StudentName { get; set; } = "";
        public string DepartmentName { get; set; } = "";
        public decimal AttendanceRate { get; set; }
        public decimal? QuizScore { get; set; }
        public bool CanApprove { get; set; }
        public bool CanReject { get; set; }
    }

    public class EnrollmentApprovalViewModel
    {
        public List<EnrollmentRowVM> PendingEnrollments { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
        public List<Batch> Batches { get; set; } = new();
    }

    // ============== ATTENDANCE ==============
    public class AttendanceViewModel
    {
        public AttendanceSession Session { get; set; } = null!;
        public Batch Batch { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public List<AttendanceRowVM> Records { get; set; } = new();
    }

    public class AttendanceRowVM
    {
        public AttendanceRecord Record { get; set; } = null!;
        public string StudentName { get; set; } = "";
        public string DepartmentName { get; set; } = "";
    }

    // ============== QUIZ ==============
    public class QuizListViewModel
    {
        public List<Quiz> Quizzes { get; set; } = new();
        public Course Course { get; set; } = null!;
    }

    public class QuizTakeViewModel
    {
        public Quiz Quiz { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public QuizSubmission Submission { get; set; } = null!;
        public int EnrollmentId { get; set; }
        public int AttemptNumber { get; set; }
        public int AttemptsLeft { get; set; }
    }

    public class QuizResultViewModel
    {
        public Quiz Quiz { get; set; } = null!;
        public QuizSubmission Submission { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public List<QuestionResultVM> QuestionResults { get; set; } = new();
        public bool CanRetake { get; set; }
        public int AttemptsLeft { get; set; }
    }

    public class QuestionResultVM
    {
        public QuizQuestion Question { get; set; } = null!;
        public List<int> SelectedOptionIds { get; set; } = new();
        public bool IsCorrect { get; set; }
        public decimal PointsEarned { get; set; }
    }

    // ============== CERTIFICATE ==============
    public class CertificateViewModel
    {
        public Certificate Certificate { get; set; } = null!;
        public User Recipient { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public Batch Batch { get; set; } = null!;
        public string IssuerName { get; set; } = "Ban Đào Tạo";
    }

    public class CertificateVerifyViewModel
    {
        public string? VerificationCode { get; set; }
        public Certificate? Certificate { get; set; }
        public User? Recipient { get; set; }
        public Course? Course { get; set; }
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }
    }

    // ============== REPORTS ==============
    public class ReportViewModel
    {
        public List<CourseCompletionReportVM> CompletionReport { get; set; } = new();
        public List<EnrollmentRowVM> IncompleteEnrollments { get; set; } = new();
        public List<BatchRowVM> OpenBatches { get; set; } = new();
        public List<Certificate> IssuedCertificates { get; set; } = new();
        public decimal OverallCompletionRate { get; set; }
        public decimal OverallPassRate { get; set; }
        public decimal OverallAttendanceRate { get; set; }
    }

    public class CourseCompletionReportVM
    {
        public Course Course { get; set; } = null!;
        public int TotalEnrolled { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalFailed { get; set; }
        public decimal CompletionRate { get; set; }
        public decimal AvgScore { get; set; }
    }

    // ============== ADMIN ==============
    public class UserListViewModel
    {
        public List<UserRowVM> Users { get; set; } = new();
        public List<Department> Departments { get; set; } = new();
    }

    public class UserRowVM
    {
        public User User { get; set; } = null!;
        public string DepartmentName { get; set; } = "";
        public string? SupervisorName { get; set; }
    }

    public class AuditLogViewModel
    {
        public List<AuditLog> Logs { get; set; } = new();
        public string? ActionFilter { get; set; }
        public int Page { get; set; } = 1;
        public int TotalCount { get; set; }
    }
}
