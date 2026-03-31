using Microsoft.AspNetCore.Mvc;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Enums;
using TrainingManagementSystem.Services;
using TrainingManagementSystem.ViewModels;

namespace TrainingManagementSystem.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly EnrollmentService _enrollSvc;
        private readonly BatchService _batchSvc;

        public DashboardController(IAuthService auth, NotificationService notify, EnrollmentService enrollSvc, BatchService batchSvc)
            : base(auth, notify) { _enrollSvc = enrollSvc; _batchSvc = batchSvc; }

        public IActionResult Index()
        {
            if (RequireLogin() is { } redirect) return redirect;
            var user = CurrentUser!;
            return user.Role switch
            {
                UserRole.Admin => AdminDashboard(),
                UserRole.HRManager => HRDashboard(),
                UserRole.Trainer => TrainerDashboard(),
                UserRole.Employee => EmployeeDashboard(),
                UserRole.Supervisor => SupervisorDashboard(),
                _ => AdminDashboard()
            };
        }

        private IActionResult AdminDashboard()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalUsers = _store.Users.Count,
                TotalCourses = _store.Courses.Count,
                TotalBatches = _store.Batches.Count,
                TotalEnrollments = _store.Enrollments.Count,
                RecentLogs = _store.AuditLogs.OrderByDescending(l => l.Timestamp).Take(10).ToList(),
                CoursesByStatus = _store.Courses.GroupBy(c => c.Status.ToString())
                    .ToDictionary(g => g.Key, g => g.Count()),
                EnrollmentsByStatus = _store.Enrollments.GroupBy(e => e.Status.ToString())
                    .ToDictionary(g => g.Key, g => g.Count())
            };
            return View("Admin", vm);
        }

        private IActionResult HRDashboard()
        {
            var total = _store.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed);
            var completed = _store.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed);
            var vm = new HRDashboardViewModel
            {
                CourseDraft = _store.Courses.Count(c => c.Status == CourseStatus.Draft),
                CoursePending = _store.Courses.Count(c => c.Status == CourseStatus.PendingApproval),
                CoursePublished = _store.Courses.Count(c => c.Status == CourseStatus.Published),
                BatchOpen = _store.Batches.Count(b => b.Status == BatchStatus.OpenForRegistration),
                PendingApprovals = _store.Approvals.Count(a => a.Status == ApprovalStatus.Pending),
                CompletionRate = total > 0 ? (decimal)completed / total * 100 : 0,
                UpcomingBatches = _store.Batches.Where(b => b.StartDate >= DateTime.Today).OrderBy(b => b.StartDate).Take(5).ToList(),
                PendingRequests = _store.Approvals.Where(a => a.Status == ApprovalStatus.Pending).Take(5).ToList()
            };
            return View("HR", vm);
        }

        private IActionResult TrainerDashboard()
        {
            var user = CurrentUser!;
            var myBatches = _store.Batches.Where(b => b.TrainerId == user.Id).ToList();
            var sessionList = _store.Sessions.Where(s => myBatches.Select(b => b.Id).Contains(s.BatchId) && !s.IsCompleted && s.SessionDate >= DateTime.Today).OrderBy(s => s.SessionDate).Take(5).ToList();
            decimal passRate = 0;
            var myBatchIds = myBatches.Select(b => b.Id).ToHashSet();
            var myEnrollments = _store.Enrollments.Where(e => myBatchIds.Contains(e.BatchId)).ToList();
            var evaluated = myEnrollments.Where(e => e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed).ToList();
            if (evaluated.Any()) passRate = (decimal)evaluated.Count(e => e.Status == EnrollmentStatus.Completed) / evaluated.Count * 100;

            var vm = new TrainerDashboardViewModel
            {
                MyBatchCount = myBatches.Count,
                UpcomingSessionCount = sessionList.Count,
                PendingAttendanceCount = _store.Sessions.Count(s => myBatchIds.Contains(s.BatchId) && !s.IsCompleted && s.SessionDate <= DateTime.Today),
                AvgPassRate = passRate,
                MyBatches = myBatches.OrderByDescending(b => b.StartDate).Take(5).ToList(),
                UpcomingSessions = sessionList
            };
            return View("Trainer", vm);
        }

        private IActionResult EmployeeDashboard()
        {
            var user = CurrentUser!;
            var enrollments = _store.Enrollments.Where(e => e.UserId == user.Id).ToList();
            var summaries = enrollments.Select(e =>
            {
                var batch = _store.Batches.FirstOrDefault(b => b.Id == e.BatchId);
                var course = batch != null ? _store.Courses.FirstOrDefault(c => c.Id == batch.CourseId) : null;
                var quiz = course?.Quizzes.FirstOrDefault();
                var bestSub = quiz != null ? _store.Submissions.Where(s => s.EnrollmentId == e.Id && s.QuizId == quiz.Id).OrderByDescending(s => s.ScorePercent).FirstOrDefault() : null;
                return new EnrollmentSummaryVM { Enrollment = e, Course = course!, Batch = batch!, AttendanceRate = e.AttendanceRate, QuizScore = bestSub?.ScorePercent };
            }).Where(s => s.Course != null && s.Batch != null).ToList();

            var published = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList();
            var myBatchIds = enrollments.Select(e => e.BatchId).ToHashSet();
            var enrolledCourseIds = _store.Batches.Where(b => myBatchIds.Contains(b.Id)).Select(b => b.CourseId).ToHashSet();

            var vm = new EmployeeDashboardViewModel
            {
                MyEnrollments = summaries,
                MyCertificates = _store.Certificates.Where(c => c.UserId == user.Id).ToList(),
                UnreadNotifications = _store.Notifications.Where(n => n.UserId == user.Id && !n.IsRead).Take(5).ToList(),
                AvailableCourses = published.Where(c => !enrolledCourseIds.Contains(c.Id)).Take(6).ToList(),
                UnreadCount = _store.Notifications.Count(n => n.UserId == user.Id && !n.IsRead)
            };
            return View("Employee", vm);
        }

        private IActionResult SupervisorDashboard()
        {
            var user = CurrentUser!;
            var teamMembers = _store.Users.Where(u => u.SupervisorId == user.Id).ToList();
            var teamProgress = teamMembers.Select(m =>
            {
                var enrollments = _store.Enrollments.Where(e => e.UserId == m.Id).ToList();
                var summaries = enrollments.Select(e =>
                {
                    var batch = _store.Batches.FirstOrDefault(b => b.Id == e.BatchId);
                    var course = batch != null ? _store.Courses.FirstOrDefault(c => c.Id == batch.CourseId) : null;
                    return new EnrollmentSummaryVM { Enrollment = e, Course = course!, Batch = batch!, AttendanceRate = e.AttendanceRate };
                }).Where(s => s.Course != null).ToList();
                return new TeamMemberProgressVM { User = m, Enrollments = summaries };
            }).ToList();

            var pendingApprovals = _store.Approvals.Where(a => a.AssignedToUserId == user.Id && a.Status == ApprovalStatus.Pending).ToList();
            var allEnrollments = teamMembers.SelectMany(m => _store.Enrollments.Where(e => e.UserId == m.Id)).ToList();
            var evaluated = allEnrollments.Where(e => e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed).ToList();

            var vm = new SupervisorDashboardViewModel
            {
                PendingApprovals = pendingApprovals,
                TeamProgress = teamProgress,
                TotalTeamMembers = teamMembers.Count,
                CompletedCount = allEnrollments.Count(e => e.Status == EnrollmentStatus.Completed),
                InProgressCount = allEnrollments.Count(e => e.Status == EnrollmentStatus.InProgress),
                CompletionRate = evaluated.Any() ? (decimal)evaluated.Count(e => e.Status == EnrollmentStatus.Completed) / evaluated.Count * 100 : 0
            };
            return View("Supervisor", vm);
        }
    }
}
