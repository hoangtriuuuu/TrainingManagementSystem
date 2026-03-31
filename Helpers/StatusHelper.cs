using TrainingManagementSystem.Enums;

namespace TrainingManagementSystem.Helpers
{
    public static class StatusHelper
    {
        // ============ Course Status ============
        public static string CourseStatusLabel(CourseStatus s) => s switch
        {
            CourseStatus.Draft => "Bản nháp",
            CourseStatus.PendingApproval => "Chờ duyệt",
            CourseStatus.Approved => "Đã duyệt",
            CourseStatus.Published => "Đang hoạt động",
            CourseStatus.Archived => "Lưu trữ",
            CourseStatus.Rejected => "Từ chối",
            _ => s.ToString()
        };

        public static string CourseStatusBadge(CourseStatus s) => s switch
        {
            CourseStatus.Draft => "secondary",
            CourseStatus.PendingApproval => "warning",
            CourseStatus.Approved => "info",
            CourseStatus.Published => "success",
            CourseStatus.Archived => "dark",
            CourseStatus.Rejected => "danger",
            _ => "secondary"
        };

        // ============ Batch Status ============
        public static string BatchStatusLabel(BatchStatus s) => s switch
        {
            BatchStatus.Planned => "Dự kiến",
            BatchStatus.OpenForRegistration => "Đang mở đăng ký",
            BatchStatus.RegistrationClosed => "Đã đóng đăng ký",
            BatchStatus.Ongoing => "Đang diễn ra",
            BatchStatus.Completed => "Đã kết thúc",
            BatchStatus.Cancelled => "Đã hủy",
            _ => s.ToString()
        };

        public static string BatchStatusBadge(BatchStatus s) => s switch
        {
            BatchStatus.Planned => "secondary",
            BatchStatus.OpenForRegistration => "success",
            BatchStatus.RegistrationClosed => "warning",
            BatchStatus.Ongoing => "primary",
            BatchStatus.Completed => "dark",
            BatchStatus.Cancelled => "danger",
            _ => "secondary"
        };

        // ============ Enrollment Status ============
        public static string EnrollmentStatusLabel(EnrollmentStatus s) => s switch
        {
            EnrollmentStatus.Submitted => "Đã nộp",
            EnrollmentStatus.PendingSupervisorApproval => "Chờ quản lý duyệt",
            EnrollmentStatus.Approved => "Đã duyệt",
            EnrollmentStatus.Rejected => "Từ chối",
            EnrollmentStatus.InProgress => "Đang học",
            EnrollmentStatus.Completed => "Hoàn thành",
            EnrollmentStatus.Failed => "Không đạt",
            EnrollmentStatus.Withdrawn => "Đã rút",
            EnrollmentStatus.NoShow => "Vắng mặt",
            _ => s.ToString()
        };

        public static string EnrollmentStatusBadge(EnrollmentStatus s) => s switch
        {
            EnrollmentStatus.Submitted => "secondary",
            EnrollmentStatus.PendingSupervisorApproval => "warning",
            EnrollmentStatus.Approved => "info",
            EnrollmentStatus.Rejected => "danger",
            EnrollmentStatus.InProgress => "primary",
            EnrollmentStatus.Completed => "success",
            EnrollmentStatus.Failed => "danger",
            EnrollmentStatus.Withdrawn => "dark",
            EnrollmentStatus.NoShow => "dark",
            _ => "secondary"
        };

        // ============ Attendance ============
        public static string AttendanceLabel(AttendanceStatus s) => s switch
        {
            AttendanceStatus.Present => "Có mặt",
            AttendanceStatus.Late => "Đi trễ",
            AttendanceStatus.Excused => "Có phép",
            AttendanceStatus.Absent => "Vắng mặt",
            _ => s.ToString()
        };

        public static string AttendanceBadge(AttendanceStatus s) => s switch
        {
            AttendanceStatus.Present => "success",
            AttendanceStatus.Late => "warning",
            AttendanceStatus.Excused => "info",
            AttendanceStatus.Absent => "danger",
            _ => "secondary"
        };

        // ============ Certificate Status ============
        public static string CertStatusLabel(CertificateStatus s) => s switch
        {
            CertificateStatus.NotEligible => "Chưa đủ điều kiện",
            CertificateStatus.Eligible => "Đủ điều kiện",
            CertificateStatus.Issued => "Đã cấp",
            CertificateStatus.Revoked => "Đã thu hồi",
            CertificateStatus.Expired => "Hết hạn",
            _ => s.ToString()
        };

        public static string CertStatusBadge(CertificateStatus s) => s switch
        {
            CertificateStatus.Issued => "success",
            CertificateStatus.Eligible => "info",
            CertificateStatus.Revoked => "danger",
            CertificateStatus.Expired => "warning",
            _ => "secondary"
        };

        // ============ Role Labels ============
        public static string RoleLabel(UserRole r) => r switch
        {
            UserRole.Admin => "Quản trị viên",
            UserRole.HRManager => "Quản lý Đào tạo",
            UserRole.Trainer => "Giảng viên",
            UserRole.Employee => "Nhân viên",
            UserRole.Supervisor => "Quản lý cấp trên",
            _ => r.ToString()
        };

        public static string RoleBadge(UserRole r) => r switch
        {
            UserRole.Admin => "danger",
            UserRole.HRManager => "primary",
            UserRole.Trainer => "info",
            UserRole.Employee => "secondary",
            UserRole.Supervisor => "warning",
            _ => "secondary"
        };

        // ============ Course Format ============
        public static string FormatLabel(CourseFormat f) => f switch
        {
            CourseFormat.Online => "Trực tuyến",
            CourseFormat.Offline => "Trực tiếp",
            CourseFormat.Hybrid => "Kết hợp",
            _ => f.ToString()
        };

        public static string LevelLabel(CourseLevel l) => l switch
        {
            CourseLevel.Basic => "Cơ bản",
            CourseLevel.Intermediate => "Trung cấp",
            CourseLevel.Advanced => "Nâng cao",
            _ => l.ToString()
        };

        public static string LevelBadge(CourseLevel l) => l switch
        {
            CourseLevel.Basic => "success",
            CourseLevel.Intermediate => "warning",
            CourseLevel.Advanced => "danger",
            _ => "secondary"
        };

        // ============ Quiz Status ============
        public static string QuizStatusLabel(QuizSubmissionStatus s) => s switch
        {
            QuizSubmissionStatus.NotStarted => "Chưa làm",
            QuizSubmissionStatus.InProgress => "Đang làm",
            QuizSubmissionStatus.Submitted => "Đã nộp",
            QuizSubmissionStatus.Graded => "Đã chấm",
            QuizSubmissionStatus.Passed => "Đạt",
            QuizSubmissionStatus.Failed => "Không đạt",
            _ => s.ToString()
        };

        public static string QuizStatusBadge(QuizSubmissionStatus s) => s switch
        {
            QuizSubmissionStatus.NotStarted => "secondary",
            QuizSubmissionStatus.InProgress => "warning",
            QuizSubmissionStatus.Passed => "success",
            QuizSubmissionStatus.Failed => "danger",
            _ => "info"
        };

        // ============ Approval Status ============
        public static string ApprovalStatusLabel(ApprovalStatus s) => s switch
        {
            ApprovalStatus.Pending => "Chờ duyệt",
            ApprovalStatus.Approved => "Đã duyệt",
            ApprovalStatus.Rejected => "Từ chối",
            _ => s.ToString()
        };

        public static string ApprovalStatusBadge(ApprovalStatus s) => s switch
        {
            ApprovalStatus.Pending => "warning",
            ApprovalStatus.Approved => "success",
            ApprovalStatus.Rejected => "danger",
            _ => "secondary"
        };

        public static string QuestionTypeLabel(QuestionType t) => t switch
        {
            QuestionType.SingleChoice => "Một lựa chọn",
            QuestionType.MultipleChoice => "Nhiều lựa chọn",
            QuestionType.TrueFalse => "Đúng / Sai",
            _ => t.ToString()
        };
    }
}
