using Microsoft.AspNetCore.Mvc;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Enums;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Services;
using TrainingManagementSystem.ViewModels;

namespace TrainingManagementSystem.Controllers
{
    // ==============================================================
    // CoursesController
    // ==============================================================
    public class CoursesController : BaseController
    {
        private readonly CourseService _courseSvc;

        public CoursesController(IAuthService auth, NotificationService notify, CourseService courseSvc)
            : base(auth, notify) { _courseSvc = courseSvc; }

        public IActionResult Index(string? status, string? q)
        {
            if (RequireLogin() is { } r) return r;
            var courses = _store.Courses.AsEnumerable();
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<CourseStatus>(status, out var cs))
                courses = courses.Where(c => c.Status == cs);
            if (!string.IsNullOrEmpty(q))
                courses = courses.Where(c => c.Title.Contains(q, StringComparison.OrdinalIgnoreCase) || c.Code.Contains(q, StringComparison.OrdinalIgnoreCase));

            var vm = new CourseListViewModel
            {
                StatusFilter = status,
                SearchQuery = q,
                Courses = courses.Select(c => new CourseRowVM
                {
                    Course = c,
                    CreatedByName = _store.Users.FirstOrDefault(u => u.Id == c.CreatedByUserId)?.FullName ?? "",
                    BatchCount = _store.Batches.Count(b => b.CourseId == c.Id),
                    EnrollmentCount = _store.Enrollments.Count(e => _store.Batches.Any(b => b.CourseId == c.Id && b.Id == e.BatchId))
                }).ToList()
            };
            return View(vm);
        }

        public IActionResult Details(int id)
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            var course = _courseSvc.GetById(id);
            if (course == null) return NotFound();
            var vm = new CourseDetailViewModel
            {
                Course = course,
                CreatedByName = _store.Users.FirstOrDefault(u => u.Id == course.CreatedByUserId)?.FullName ?? "",
                PrerequisiteTitle = course.PrerequisiteCourseId.HasValue ? _courseSvc.GetById(course.PrerequisiteCourseId.Value)?.Title : null,
                Batches = _store.Batches.Where(b => b.CourseId == id).ToList(),
                ApprovalHistory = _store.Approvals.Where(a => a.Type == ApprovalType.CourseApproval && a.ReferenceId == id).OrderByDescending(a => a.RequestedAt).ToList(),
                CanEdit = (user.Role == UserRole.HRManager || user.Role == UserRole.Admin) && (course.Status == CourseStatus.Draft || course.Status == CourseStatus.Rejected),
                CanSubmitApproval = (user.Role == UserRole.HRManager) && (course.Status == CourseStatus.Draft || course.Status == CourseStatus.Rejected),
                CanPublish = (user.Role == UserRole.HRManager || user.Role == UserRole.Admin) && course.Status == CourseStatus.Approved,
                CanCreateBatch = (user.Role == UserRole.HRManager || user.Role == UserRole.Admin) && course.Status == CourseStatus.Published
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            if (user.Role != UserRole.HRManager && user.Role != UserRole.Admin) { AddError("Bạn không có quyền tạo khóa học."); return RedirectToAction("Index"); }
            var vm = new CourseFormViewModel { AvailableCourses = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList() };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(CourseFormViewModel vm)
        {
            if (RequireLogin() is { } r) return r;
            if (!ModelState.IsValid) { vm.AvailableCourses = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList(); return View(vm); }
            var course = new Course
            {
                Title = vm.Title, Description = vm.Description, Objectives = vm.Objectives,
                DurationHours = vm.DurationHours, Format = vm.Format, Level = vm.Level,
                PrerequisiteCourseId = vm.PrerequisiteCourseId, PassScore = vm.PassScore,
                HasCertificate = vm.HasCertificate, RequiresSupervisorApproval = vm.RequiresSupervisorApproval
            };
            // Add modules
            int modOrder = 1;
            foreach (var m in vm.Modules)
            {
                var mod = new CourseModule { Id = _store.NextModuleId(), Title = m.Title, Description = m.Description, Order = modOrder++ };
                int lesOrder = 1;
                foreach (var l in m.Lessons)
                    mod.Lessons.Add(new Lesson { Id = _store.NextLessonId(), Title = l.Title, Content = l.Content, VideoUrl = l.VideoUrl, DurationMinutes = l.DurationMinutes, IsMandatory = l.IsMandatory, Order = lesOrder++ });
                course.Modules.Add(mod);
            }
            _courseSvc.Create(course, CurrentUser!.Id);
            AddSuccess($"Đã tạo khóa học '{course.Title}' thành công.");
            return RedirectToAction("Details", new { id = course.Id });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (RequireLogin() is { } r) return r;
            var course = _courseSvc.GetById(id);
            if (course == null) return NotFound();
            var vm = new CourseFormViewModel
            {
                Id = id, Title = course.Title, Description = course.Description, Objectives = course.Objectives,
                DurationHours = course.DurationHours, Format = course.Format, Level = course.Level,
                PrerequisiteCourseId = course.PrerequisiteCourseId, PassScore = course.PassScore,
                HasCertificate = course.HasCertificate, RequiresSupervisorApproval = course.RequiresSupervisorApproval,
                AvailableCourses = _store.Courses.Where(c => c.Status == CourseStatus.Published && c.Id != id).ToList(),
                Modules = course.Modules.OrderBy(m => m.Order).Select(m => new ModuleInputVM
                {
                    Id = m.Id, Title = m.Title, Description = m.Description, Order = m.Order,
                    Lessons = m.Lessons.OrderBy(l => l.Order).Select(l => new LessonInputVM { Id = l.Id, Title = l.Title, Content = l.Content, VideoUrl = l.VideoUrl, DurationMinutes = l.DurationMinutes, IsMandatory = l.IsMandatory, Order = l.Order }).ToList()
                }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(CourseFormViewModel vm)
        {
            if (RequireLogin() is { } r) return r;
            if (!ModelState.IsValid) { vm.AvailableCourses = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList(); return View(vm); }
            var updated = new Course
            {
                Id = vm.Id, Title = vm.Title, Description = vm.Description, Objectives = vm.Objectives,
                DurationHours = vm.DurationHours, Format = vm.Format, Level = vm.Level,
                PrerequisiteCourseId = vm.PrerequisiteCourseId, PassScore = vm.PassScore,
                HasCertificate = vm.HasCertificate, RequiresSupervisorApproval = vm.RequiresSupervisorApproval
            };
            _courseSvc.Update(updated);

            // Update modules
            var course = _courseSvc.GetById(vm.Id)!;
            course.Modules.Clear();
            int modOrder = 1;
            foreach (var m in vm.Modules)
            {
                var mod = new CourseModule { Id = m.Id > 0 ? m.Id : _store.NextModuleId(), CourseId = course.Id, Title = m.Title, Description = m.Description, Order = modOrder++ };
                int lesOrder = 1;
                foreach (var l in m.Lessons)
                    mod.Lessons.Add(new Lesson { Id = l.Id > 0 ? l.Id : _store.NextLessonId(), ModuleId = mod.Id, Title = l.Title, Content = l.Content, VideoUrl = l.VideoUrl, DurationMinutes = l.DurationMinutes, IsMandatory = l.IsMandatory, Order = lesOrder++ });
                course.Modules.Add(mod);
            }
            AddSuccess("Đã cập nhật khóa học thành công.");
            return RedirectToAction("Details", new { id = vm.Id });
        }

        [HttpPost]
        public IActionResult SubmitApproval(int id)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _courseSvc.SubmitForApproval(id, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public IActionResult Publish(int id)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _courseSvc.Publish(id, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", new { id });
        }
    }

    // ==============================================================
    // BatchesController
    // ==============================================================
    public class BatchesController : BaseController
    {
        private readonly BatchService _batchSvc;
        private readonly CourseService _courseSvc;
        private readonly EnrollmentService _enrollSvc;
        private readonly AttendanceService _attendSvc;

        public BatchesController(IAuthService auth, NotificationService notify, BatchService batchSvc, CourseService courseSvc, EnrollmentService enrollSvc, AttendanceService attendSvc)
            : base(auth, notify) { _batchSvc = batchSvc; _courseSvc = courseSvc; _enrollSvc = enrollSvc; _attendSvc = attendSvc; }

        public IActionResult Index(int? courseId)
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            var batches = user.Role == UserRole.Trainer
                ? _store.Batches.Where(b => b.TrainerId == user.Id).ToList()
                : _store.Batches.AsQueryable().ToList();
            if (courseId.HasValue) batches = batches.Where(b => b.CourseId == courseId.Value).ToList();

            var vm = new BatchListViewModel
            {
                CourseIdFilter = courseId,
                Courses = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList(),
                Batches = batches.Select(b => new BatchRowVM
                {
                    Batch = b,
                    CourseName = _store.Courses.FirstOrDefault(c => c.Id == b.CourseId)?.Title ?? "",
                    TrainerName = _store.Users.FirstOrDefault(u => u.Id == b.TrainerId)?.FullName ?? "",
                    EnrollmentCount = _batchSvc.GetEnrollmentCount(b.Id),
                    SeatsLeft = _batchSvc.GetSeatsLeft(b.Id)
                }).ToList()
            };
            return View(vm);
        }

        public IActionResult Details(int id)
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            var batch = _batchSvc.GetById(id);
            if (batch == null) return NotFound();
            var course = _courseSvc.GetById(batch.CourseId)!;

            var enrollments = _enrollSvc.GetByBatch(id);
            var enrollmentRows = enrollments.Select(e => new EnrollmentRowVM
            {
                Enrollment = e,
                StudentName = _store.Users.FirstOrDefault(u => u.Id == e.UserId)?.FullName ?? "",
                DepartmentName = _store.Departments.FirstOrDefault(d => d.Id == (_store.Users.FirstOrDefault(u => u.Id == e.UserId)?.DepartmentId ?? 0))?.Name ?? "",
                AttendanceRate = e.AttendanceRate,
                CanApprove = e.Status == EnrollmentStatus.PendingSupervisorApproval && (user.Role == UserRole.HRManager || user.Role == UserRole.Supervisor),
                CanReject = e.Status == EnrollmentStatus.PendingSupervisorApproval && (user.Role == UserRole.HRManager || user.Role == UserRole.Supervisor)
            }).ToList();

            var vm = new BatchDetailViewModel
            {
                Batch = batch, Course = course,
                TrainerName = _store.Users.FirstOrDefault(u => u.Id == batch.TrainerId)?.FullName ?? "",
                Enrollments = enrollmentRows,
                Sessions = _attendSvc.GetByBatch(id),
                SeatsLeft = _batchSvc.GetSeatsLeft(id),
                CanOpenRegistration = batch.Status == BatchStatus.Planned && (user.Role == UserRole.HRManager || user.Role == UserRole.Admin),
                CanCloseRegistration = batch.Status == BatchStatus.OpenForRegistration && (user.Role == UserRole.HRManager || user.Role == UserRole.Admin),
                CanStart = (batch.Status == BatchStatus.RegistrationClosed || batch.Status == BatchStatus.OpenForRegistration) && (user.Role == UserRole.HRManager || user.Role == UserRole.Admin),
                CanComplete = batch.Status == BatchStatus.Ongoing && (user.Role == UserRole.HRManager || user.Role == UserRole.Admin || user.Role == UserRole.Trainer),
                CanAddSession = (batch.Status == BatchStatus.Ongoing) && (user.Role == UserRole.Trainer || user.Role == UserRole.HRManager || user.Role == UserRole.Admin)
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Create(int? courseId)
        {
            if (RequireLogin() is { } r) return r;
            var vm = new BatchFormViewModel
            {
                CourseId = courseId ?? 0,
                Courses = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList(),
                Trainers = _store.Users.Where(u => u.Role == UserRole.Trainer).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(BatchFormViewModel vm)
        {
            if (RequireLogin() is { } r) return r;
            if (!ModelState.IsValid) { vm.Courses = _store.Courses.Where(c => c.Status == CourseStatus.Published).ToList(); vm.Trainers = _store.Users.Where(u => u.Role == UserRole.Trainer).ToList(); return View(vm); }
            var batch = new Batch
            {
                CourseId = vm.CourseId, ClassName = vm.ClassName, StartDate = vm.StartDate, EndDate = vm.EndDate,
                RegistrationDeadline = vm.RegistrationDeadline, MaxEnrollments = vm.MaxEnrollments,
                TrainerId = vm.TrainerId, Format = vm.Format, Location = vm.Location, Schedule = vm.Schedule,
                MinAttendanceRate = vm.MinAttendanceRate, PassScore = vm.PassScore
            };
            _batchSvc.Create(batch, CurrentUser!.Id);
            AddSuccess($"Đã tạo lớp học '{batch.ClassName}' thành công.");
            return RedirectToAction("Details", new { id = batch.Id });
        }

        [HttpPost]
        public IActionResult OpenRegistration(int id)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _batchSvc.OpenRegistration(id, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public IActionResult CloseRegistration(int id)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _batchSvc.CloseRegistration(id, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public IActionResult StartBatch(int id)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _batchSvc.StartBatch(id, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public IActionResult CompleteBatch(int id)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _batchSvc.CompleteBatch(id, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public IActionResult AddSession(int batchId, string title, DateTime sessionDate, string timeSlot)
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            var attendSvc = HttpContext.RequestServices.GetRequiredService<AttendanceService>();
            attendSvc.CreateSession(batchId, title, sessionDate, timeSlot, user.Id);
            AddSuccess("Đã thêm buổi học mới.");
            return RedirectToAction("Details", new { id = batchId });
        }
    }

    // ==============================================================
    // EnrollmentsController
    // ==============================================================
    public class EnrollmentsController : BaseController
    {
        private readonly EnrollmentService _enrollSvc;
        private readonly CertificateService _certSvc;

        public EnrollmentsController(IAuthService auth, NotificationService notify, EnrollmentService enrollSvc, CertificateService certSvc)
            : base(auth, notify) { _enrollSvc = enrollSvc; _certSvc = certSvc; }

        [HttpPost]
        public IActionResult Enroll(int batchId)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _enrollSvc.Enroll(batchId, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Details", "Batches", new { id = batchId });
        }

        [HttpPost]
        public IActionResult Complete(int enrollmentId)
        {
            if (RequireLogin() is { } r) return r;
            var (completed, reason) = _enrollSvc.EvaluateCompletion(enrollmentId);
            if (completed) { AddSuccess("Học viên đã hoàn thành khóa học!"); }
            else { AddError($"Không đạt: {reason}"); }
            var enrollment = _enrollSvc.GetById(enrollmentId);
            return RedirectToAction("Details", "Batches", new { id = enrollment?.BatchId });
        }

        [HttpPost]
        public IActionResult IssueCertificate(int enrollmentId)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg, cert) = _certSvc.IssueCertificate(enrollmentId, CurrentUser!.Id);
            if (ok && cert != null) { AddSuccess(msg); return RedirectToAction("View", "Certificates", new { id = cert.Id }); }
            AddError(msg);
            var enrollment = _enrollSvc.GetById(enrollmentId);
            return RedirectToAction("Details", "Batches", new { id = enrollment?.BatchId });
        }
    }

    // ==============================================================
    // ApprovalsController
    // ==============================================================
    public class ApprovalsController : BaseController
    {
        private readonly CourseService _courseSvc;
        private readonly EnrollmentService _enrollSvc;

        public ApprovalsController(IAuthService auth, NotificationService notify, CourseService courseSvc, EnrollmentService enrollSvc)
            : base(auth, notify) { _courseSvc = courseSvc; _enrollSvc = enrollSvc; }

        public IActionResult Index()
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            var approvals = user.Role switch
            {
                UserRole.Admin => _store.Approvals.Where(a => a.Status == ApprovalStatus.Pending).ToList(),
                UserRole.HRManager => _store.Approvals.Where(a => a.Status == ApprovalStatus.Pending).ToList(),
                UserRole.Supervisor => _store.Approvals.Where(a => a.AssignedToUserId == user.Id && a.Status == ApprovalStatus.Pending).ToList(),
                _ => new List<ApprovalRequest>()
            };
            var allApprovals = user.Role switch
            {
                UserRole.Admin or UserRole.HRManager => _store.Approvals.OrderByDescending(a => a.RequestedAt).ToList(),
                UserRole.Supervisor => _store.Approvals.Where(a => a.AssignedToUserId == user.Id).OrderByDescending(a => a.RequestedAt).ToList(),
                _ => new List<ApprovalRequest>()
            };
            ViewBag.PendingApprovals = approvals;
            ViewBag.AllApprovals = allApprovals;
            return View();
        }

        [HttpPost]
        public IActionResult ProcessCourseApproval(int approvalId, bool approved, string? comment)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _courseSvc.ProcessApproval(approvalId, approved, comment, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ProcessEnrollmentApproval(int approvalId, bool approved, string? reason)
        {
            if (RequireLogin() is { } r) return r;
            var (ok, msg) = _enrollSvc.ApproveEnrollment(approvalId, approved, reason, CurrentUser!.Id);
            if (ok) AddSuccess(msg); else AddError(msg);
            return RedirectToAction("Index");
        }
    }

    // ==============================================================
    // AttendanceController
    // ==============================================================
    public class AttendanceController : BaseController
    {
        private readonly AttendanceService _attendSvc;

        public AttendanceController(IAuthService auth, NotificationService notify, AttendanceService attendSvc)
            : base(auth, notify) { _attendSvc = attendSvc; }

        public IActionResult Session(int id)
        {
            if (RequireLogin() is { } r) return r;
            var session = _attendSvc.GetSession(id);
            if (session == null) return NotFound();
            var batch = _store.Batches.FirstOrDefault(b => b.Id == session.BatchId);
            var course = batch != null ? _store.Courses.FirstOrDefault(c => c.Id == batch.CourseId) : null;

            // Get existing records or create from enrollments
            var records = _store.AttendanceRecords.Where(a => a.SessionId == id).ToList();
            if (!records.Any())
            {
                var enrollments = _store.Enrollments.Where(e => e.BatchId == session.BatchId && (e.Status == EnrollmentStatus.Approved || e.Status == EnrollmentStatus.InProgress)).ToList();
                foreach (var e in enrollments)
                {
                    var record = new AttendanceRecord { Id = _store.NextAttendanceRecordId(), SessionId = id, EnrollmentId = e.Id, UserId = e.UserId, Status = AttendanceStatus.Absent };
                    _store.AttendanceRecords.Add(record);
                    session.Records.Add(record);
                    records.Add(record);
                }
            }

            var vm = new AttendanceViewModel
            {
                Session = session, Batch = batch!, Course = course!,
                Records = records.Select(rec => new AttendanceRowVM
                {
                    Record = rec,
                    StudentName = _store.Users.FirstOrDefault(u => u.Id == rec.UserId)?.FullName ?? "",
                    DepartmentName = _store.Departments.FirstOrDefault(d => d.Id == (_store.Users.FirstOrDefault(u => u.Id == rec.UserId)?.DepartmentId ?? 0))?.Name ?? ""
                }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult SaveAttendance(int sessionId, Dictionary<int, string> statuses)
        {
            if (RequireLogin() is { } r) return r;
            var parsed = statuses.ToDictionary(kv => kv.Key, kv => Enum.Parse<AttendanceStatus>(kv.Value));
            _attendSvc.SaveAttendance(sessionId, parsed, CurrentUser!.Id);
            AddSuccess("Đã lưu điểm danh buổi học.");
            var session = _attendSvc.GetSession(sessionId);
            return RedirectToAction("Details", "Batches", new { id = session?.BatchId });
        }
    }

    // ==============================================================
    // QuizzesController
    // ==============================================================
    public class QuizzesController : BaseController
    {
        private readonly QuizService _quizSvc;
        private readonly EnrollmentService _enrollSvc;

        public QuizzesController(IAuthService auth, NotificationService notify, QuizService quizSvc, EnrollmentService enrollSvc)
            : base(auth, notify) { _quizSvc = quizSvc; _enrollSvc = enrollSvc; }

        // ── Manage: list quizzes + CRUD ───────────────────────────────────
        public IActionResult Manage(int? courseId)
        {
            if (RequireLogin() is { } r) return r;
            var quizzes = courseId.HasValue
                ? _store.Quizzes.Where(q => q.CourseId == courseId.Value).ToList()
                : _store.Quizzes.ToList();
            ViewBag.Quizzes = quizzes;
            ViewBag.Courses = _store.Courses;
            ViewBag.CourseId = courseId;
            return View();
        }

        public IActionResult QuizDetail(int id)
        {
            if (RequireLogin() is { } r) return r;
            var quiz = _quizSvc.GetById(id);
            if (quiz == null) return NotFound();
            var course = _store.Courses.FirstOrDefault(c => c.Id == quiz.CourseId);
            ViewBag.Quiz = quiz;
            ViewBag.Course = course;
            return View();
        }

        [HttpGet]
        public IActionResult CreateQuiz(int courseId)
        {
            if (RequireLogin() is { } r) return r;
            var course = _store.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course == null) return NotFound();
            ViewBag.Course = course;
            return View();
        }

        [HttpPost]
        public IActionResult CreateQuiz(int courseId, string title, string description, int timeLimitMinutes, decimal passScore, int maxAttempts)
        {
            if (RequireLogin() is { } r) return r;
            var quiz = new TrainingManagementSystem.Models.Quiz
            {
                Id = _store.NextQuizId(), CourseId = courseId, Title = title,
                Description = description, TimeLimitMinutes = timeLimitMinutes,
                PassScore = passScore, MaxAttempts = maxAttempts, IsActive = true
            };
            _store.Quizzes.Add(quiz);
            var course = _store.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course != null) course.Quizzes.Add(quiz);
            var auditSvc = HttpContext.RequestServices.GetRequiredService<AuditService>();
            auditSvc.Log(CurrentUser!.Id, "CREATE_QUIZ", "Quiz", quiz.Id.ToString(), $"Tạo quiz: {title}");
            AddSuccess($"Đã tạo quiz '{title}' thành công.");
            return RedirectToAction("QuizDetail", new { id = quiz.Id });
        }

        [HttpPost]
        public IActionResult DeleteQuiz(int id)
        {
            if (RequireLogin() is { } r) return r;
            var quiz = _store.Quizzes.FirstOrDefault(q => q.Id == id);
            if (quiz == null) return NotFound();
            var course = _store.Courses.FirstOrDefault(c => c.Id == quiz.CourseId);
            course?.Quizzes.Remove(quiz);
            _store.Quizzes.Remove(quiz);
            AddSuccess("Đã xóa quiz.");
            return RedirectToAction("Manage");
        }

        // ── Question CRUD ─────────────────────────────────────────────────
        [HttpGet]
        public IActionResult AddQuestion(int quizId)
        {
            if (RequireLogin() is { } r) return r;
            var quiz = _quizSvc.GetById(quizId);
            if (quiz == null) return NotFound();
            ViewBag.Quiz = quiz;
            return View();
        }

        [HttpPost]
        public IActionResult AddQuestion(int quizId, string questionText, string questionType,
            int points, List<string> optionTexts, List<bool> isCorrect)
        {
            if (RequireLogin() is { } r) return r;
            var quiz = _quizSvc.GetById(quizId);
            if (quiz == null) return NotFound();

            var qType = Enum.Parse<TrainingManagementSystem.Enums.QuestionType>(questionType);
            var question = new TrainingManagementSystem.Models.QuizQuestion
            {
                Id = _store.NextQuestionId(), QuizId = quizId,
                QuestionText = questionText, Type = qType,
                Points = points, Order = quiz.Questions.Count + 1
            };
            char label = 'A';
            for (int i = 0; i < optionTexts.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(optionTexts[i])) continue;
                question.Options.Add(new TrainingManagementSystem.Models.QuizOption
                {
                    Id = _store.NextOptionId(), QuestionId = question.Id,
                    OptionText = optionTexts[i], IsCorrect = i < isCorrect.Count && isCorrect[i],
                    OptionLabel = label++
                });
            }
            quiz.Questions.Add(question);
            var auditSvc = HttpContext.RequestServices.GetRequiredService<AuditService>();
            auditSvc.Log(CurrentUser!.Id, "ADD_QUESTION", "Quiz", quizId.ToString(), $"Thêm câu hỏi: {questionText[..Math.Min(50, questionText.Length)]}");
            AddSuccess("Đã thêm câu hỏi.");
            return RedirectToAction("QuizDetail", new { id = quizId });
        }

        [HttpPost]
        public IActionResult DeleteQuestion(int questionId, int quizId)
        {
            if (RequireLogin() is { } r) return r;
            var quiz = _quizSvc.GetById(quizId);
            if (quiz == null) return NotFound();
            var q = quiz.Questions.FirstOrDefault(q => q.Id == questionId);
            if (q != null) quiz.Questions.Remove(q);
            AddSuccess("Đã xóa câu hỏi.");
            return RedirectToAction("QuizDetail", new { id = quizId });
        }

        // ── Take / Submit ─────────────────────────────────────────────────
        public IActionResult Take(int quizId, int enrollmentId)
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            var quiz = _quizSvc.GetById(quizId);
            if (quiz == null) return NotFound();
            var course = _store.Courses.FirstOrDefault(c => c.Id == quiz.CourseId);
            var attempts = _quizSvc.GetAttemptCount(quizId, enrollmentId);

            var (sub, msg) = _quizSvc.StartQuiz(quizId, enrollmentId, user.Id);
            if (sub == null) { AddError(msg); return RedirectToAction("Index", "Dashboard"); }

            var vm = new QuizTakeViewModel
            {
                Quiz = quiz, Course = course!, EnrollmentId = enrollmentId,
                AttemptNumber = attempts + 1, AttemptsLeft = quiz.MaxAttempts - attempts,
                Submission = sub
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Submit(int submissionId, int enrollmentId, Dictionary<int, List<int>> answers)
        {
            if (RequireLogin() is { } r) return r;
            var sub = _quizSvc.SubmitQuiz(submissionId, answers, CurrentUser!.Id);
            AddSuccess($"Đã nộp bài. Điểm: {sub.ScorePercent:F1}% — {(sub.Status == TrainingManagementSystem.Enums.QuizSubmissionStatus.Passed ? "✓ Đạt" : "✗ Không đạt")}");
            return RedirectToAction("Result", new { submissionId, enrollmentId });
        }

        public IActionResult Result(int submissionId, int enrollmentId)
        {
            if (RequireLogin() is { } r) return r;
            var sub = _store.Submissions.FirstOrDefault(s => s.Id == submissionId);
            if (sub == null) return NotFound();
            var quiz = _quizSvc.GetById(sub.QuizId)!;
            var course = _store.Courses.FirstOrDefault(c => c.Id == quiz.CourseId);
            var attempts = _quizSvc.GetAttemptCount(sub.QuizId, enrollmentId);

            var questionResults = quiz.Questions.OrderBy(q => q.Order).Select(q =>
            {
                var ans = sub.Answers.FirstOrDefault(a => a.QuestionId == q.Id);
                return new QuestionResultVM { Question = q, SelectedOptionIds = ans?.SelectedOptionIds ?? new(), IsCorrect = ans?.IsCorrect ?? false, PointsEarned = ans?.PointsEarned ?? 0 };
            }).ToList();

            var vm = new QuizResultViewModel
            {
                Quiz = quiz, Submission = sub, Course = course!,
                QuestionResults = questionResults,
                CanRetake = sub.Status == TrainingManagementSystem.Enums.QuizSubmissionStatus.Failed && attempts < quiz.MaxAttempts,
                AttemptsLeft = quiz.MaxAttempts - attempts
            };
            return View(vm);
        }
    }

    // ==============================================================
    // CertificatesController
    // ==============================================================
    public class CertificatesController : BaseController
    {
        private readonly CertificateService _certSvc;

        public CertificatesController(IAuthService auth, NotificationService notify, CertificateService certSvc)
            : base(auth, notify) { _certSvc = certSvc; }

        public IActionResult View(int id)
        {
            if (RequireLogin() is { } r) return r;
            var cert = _certSvc.GetById(id);
            if (cert == null) return NotFound();
            var vm = new CertificateViewModel
            {
                Certificate = cert,
                Recipient = _store.Users.FirstOrDefault(u => u.Id == cert.UserId)!,
                Course = _store.Courses.FirstOrDefault(c => c.Id == cert.CourseId)!,
                Batch = _store.Batches.FirstOrDefault(b => b.Id == cert.BatchId)!
            };
            return View("Certificate", vm);
        }

        public IActionResult Index()
        {
            if (RequireLogin() is { } r) return r;
            var user = CurrentUser!;
            List<Certificate> certs;
            if (user.Role == UserRole.Employee)
                certs = _certSvc.GetByUser(user.Id);
            else
                certs = _certSvc.GetAll();
            ViewBag.Certificates = certs;
            ViewBag.Users = _store.Users;
            ViewBag.Courses = _store.Courses;
            return View("List");
        }

        [HttpGet]
        public IActionResult Verify(string? code)
        {
            var vm = new CertificateVerifyViewModel { VerificationCode = code };
            if (!string.IsNullOrEmpty(code))
            {
                var cert = _certSvc.GetByCode(code);
                if (cert != null && cert.Status == CertificateStatus.Issued)
                {
                    vm.Certificate = cert;
                    vm.Recipient = _store.Users.FirstOrDefault(u => u.Id == cert.UserId);
                    vm.Course = _store.Courses.FirstOrDefault(c => c.Id == cert.CourseId);
                    vm.IsValid = true;
                }
                else { vm.IsValid = false; vm.ErrorMessage = cert == null ? "Mã chứng chỉ không tồn tại." : "Chứng chỉ này không còn hiệu lực."; }
            }
            return View(vm);
        }
    }

    // ==============================================================
    // ReportsController
    // ==============================================================
    public class ReportsController : BaseController
    {
        public ReportsController(IAuthService auth, NotificationService notify) : base(auth, notify) { }

        public IActionResult Index()
        {
            if (RequireLogin() is { } r) return r;
            var enrollments = _store.Enrollments.ToList();
            var evaluated = enrollments.Where(e => e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed).ToList();
            var allSessions = _store.Sessions.Where(s => s.IsCompleted).ToList();

            var completionReport = _store.Courses.Select(c =>
            {
                var batchIds = _store.Batches.Where(b => b.CourseId == c.Id).Select(b => b.Id).ToHashSet();
                var courseEnrollments = enrollments.Where(e => batchIds.Contains(e.BatchId)).ToList();
                var courseEvaluated = courseEnrollments.Where(e => e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed).ToList();
                var completed = courseEnrollments.Count(e => e.Status == EnrollmentStatus.Completed);
                var failed = courseEnrollments.Count(e => e.Status == EnrollmentStatus.Failed);
                var scores = courseEnrollments.Where(e => e.FinalScore.HasValue).Select(e => e.FinalScore!.Value).ToList();
                return new CourseCompletionReportVM
                {
                    Course = c, TotalEnrolled = courseEnrollments.Count, TotalCompleted = completed, TotalFailed = failed,
                    CompletionRate = courseEvaluated.Any() ? (decimal)completed / courseEvaluated.Count * 100 : 0,
                    AvgScore = scores.Any() ? scores.Average() : 0
                };
            }).ToList();

            // Attendance rate
            var totalAttendanceRecords = _store.AttendanceRecords.Count;
            var presentRecords = _store.AttendanceRecords.Count(r => r.Status == AttendanceStatus.Present || r.Status == AttendanceStatus.Late);

            var vm = new ReportViewModel
            {
                CompletionReport = completionReport,
                OverallCompletionRate = evaluated.Any() ? (decimal)evaluated.Count(e => e.Status == EnrollmentStatus.Completed) / evaluated.Count * 100 : 0,
                OverallPassRate = _store.Submissions.Any(s => s.Status == QuizSubmissionStatus.Passed || s.Status == QuizSubmissionStatus.Failed)
                    ? (decimal)_store.Submissions.Count(s => s.Status == QuizSubmissionStatus.Passed) / _store.Submissions.Count(s => s.Status == QuizSubmissionStatus.Passed || s.Status == QuizSubmissionStatus.Failed) * 100 : 0,
                OverallAttendanceRate = totalAttendanceRecords > 0 ? (decimal)presentRecords / totalAttendanceRecords * 100 : 0,
                IncompleteEnrollments = enrollments.Where(e => e.Status == EnrollmentStatus.InProgress).Select(e => new EnrollmentRowVM
                {
                    Enrollment = e,
                    StudentName = _store.Users.FirstOrDefault(u => u.Id == e.UserId)?.FullName ?? "",
                    DepartmentName = _store.Departments.FirstOrDefault(d => d.Id == (_store.Users.FirstOrDefault(u => u.Id == e.UserId)?.DepartmentId ?? 0))?.Name ?? "",
                    AttendanceRate = e.AttendanceRate, QuizScore = e.FinalScore
                }).ToList(),
                OpenBatches = _store.Batches.Where(b => b.Status == BatchStatus.OpenForRegistration).Select(b => new BatchRowVM
                {
                    Batch = b, CourseName = _store.Courses.FirstOrDefault(c => c.Id == b.CourseId)?.Title ?? "",
                    TrainerName = _store.Users.FirstOrDefault(u => u.Id == b.TrainerId)?.FullName ?? "",
                    EnrollmentCount = _store.Enrollments.Count(e => e.BatchId == b.Id),
                    SeatsLeft = b.MaxEnrollments - _store.Enrollments.Count(e => e.BatchId == b.Id)
                }).ToList(),
                IssuedCertificates = _store.Certificates.Where(c => c.Status == CertificateStatus.Issued).ToList()
            };
            return View(vm);
        }
    }

    // ==============================================================
    // AdminController
    // ==============================================================
    public class AdminController : BaseController
    {
        private readonly AuditService _auditSvc;

        public AdminController(IAuthService auth, NotificationService notify, AuditService auditSvc)
            : base(auth, notify) { _auditSvc = auditSvc; }

        public IActionResult Users()
        {
            if (RequireLogin() is { } r) return r;
            var vm = new UserListViewModel
            {
                Departments = _store.Departments,
                Users = _store.Users.Select(u => new UserRowVM
                {
                    User = u,
                    DepartmentName = _store.Departments.FirstOrDefault(d => d.Id == u.DepartmentId)?.Name ?? "",
                    SupervisorName = u.SupervisorId.HasValue ? _store.Users.FirstOrDefault(s => s.Id == u.SupervisorId.Value)?.FullName : null
                }).ToList()
            };
            return View(vm);
        }

        public IActionResult AuditLogs(string? actionFilter, int page = 1)
        {
            if (RequireLogin() is { } r) return r;
            var logs = _auditSvc.GetAll();
            if (!string.IsNullOrEmpty(actionFilter))
                logs = logs.Where(l => l.Action == actionFilter).ToList();
            const int pageSize = 20;
            var vm = new AuditLogViewModel
            {
                Logs = logs.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                ActionFilter = actionFilter, Page = page, TotalCount = logs.Count
            };
            return View(vm);
        }

        public IActionResult Departments()
        {
            if (RequireLogin() is { } r) return r;
            ViewBag.Departments = _store.Departments;
            ViewBag.Users = _store.Users;
            return View();
        }
    }
}
