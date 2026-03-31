using TrainingManagementSystem.Data;
using TrainingManagementSystem.Enums;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Services
{
    /// <summary>
    /// Session-based mock authentication service
    /// </summary>
    public interface IAuthService
    {
        User? GetCurrentUser(ISession session);
        void Login(ISession session, int userId);
        void Logout(ISession session);
        bool IsLoggedIn(ISession session);
    }

    public class AuthService : IAuthService
    {
        private const string SESSION_KEY = "CurrentUserId";
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;

        public User? GetCurrentUser(ISession session)
        {
            var idStr = session.GetString(SESSION_KEY);
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out int id)) return null;
            return _store.Users.FirstOrDefault(u => u.Id == id);
        }

        public void Login(ISession session, int userId) => session.SetString(SESSION_KEY, userId.ToString());
        public void Logout(ISession session) => session.Remove(SESSION_KEY);
        public bool IsLoggedIn(ISession session) => !string.IsNullOrEmpty(session.GetString(SESSION_KEY));
    }

    /// <summary>
    /// Course management: CRUD, approval workflow
    /// </summary>
    public class CourseService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        private readonly AuditService _audit;
        private readonly NotificationService _notify;

        public CourseService(AuditService audit, NotificationService notify)
        { _audit = audit; _notify = notify; }

        public List<Course> GetAll() => _store.Courses;

        public Course? GetById(int id) => _store.Courses.FirstOrDefault(c => c.Id == id);

        public Course Create(Course course, int creatorId)
        {
            course.Id = _store.NextCourseId();
            course.CreatedByUserId = creatorId;
            course.CreatedAt = DateTime.Now;
            course.Status = CourseStatus.Draft;
            course.Code = $"COURSE-{course.Id:D3}";
            _store.Courses.Add(course);
            _audit.Log(creatorId, "CREATE_COURSE", "Course", course.Id.ToString(), $"Tạo khóa học: {course.Title}");
            return course;
        }

        public void Update(Course updated)
        {
            var existing = _store.Courses.FirstOrDefault(c => c.Id == updated.Id);
            if (existing == null) return;
            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.Objectives = updated.Objectives;
            existing.DurationHours = updated.DurationHours;
            existing.Format = updated.Format;
            existing.Level = updated.Level;
            existing.PrerequisiteCourseId = updated.PrerequisiteCourseId;
            existing.PassScore = updated.PassScore;
            existing.HasCertificate = updated.HasCertificate;
            existing.RequiresSupervisorApproval = updated.RequiresSupervisorApproval;
        }

        /// <summary>Gửi khóa học đi duyệt — chuyển trạng thái sang PendingApproval</summary>
        public (bool success, string msg) SubmitForApproval(int courseId, int userId)
        {
            var course = GetById(courseId);
            if (course == null) return (false, "Không tìm thấy khóa học.");
            if (course.Status != CourseStatus.Draft && course.Status != CourseStatus.Rejected)
                return (false, "Chỉ có thể gửi duyệt khóa học ở trạng thái Bản nháp hoặc Bị từ chối.");
            if (!course.Modules.Any()) return (false, "Khóa học phải có ít nhất 1 module.");
            if (course.Modules.Any(m => !m.Lessons.Any())) return (false, "Mỗi module phải có ít nhất 1 bài học.");

            course.Status = CourseStatus.PendingApproval;
            var approval = new ApprovalRequest
            {
                Id = _store.NextApprovalId(), Type = ApprovalType.CourseApproval,
                ReferenceId = courseId, ReferenceTitle = course.Title,
                RequestedByUserId = userId, Status = ApprovalStatus.Pending, RequestedAt = DateTime.Now
            };
            _store.Approvals.Add(approval);

            // Notify all admins
            foreach (var admin in _store.Users.Where(u => u.Role == UserRole.Admin || u.Role == UserRole.HRManager))
                _notify.Send(admin.Id, "Yêu cầu duyệt khóa học", $"Khóa học '{course.Title}' đang chờ duyệt.", "warning", "/Approvals");

            _audit.Log(userId, "SUBMIT_APPROVAL", "Course", courseId.ToString(), $"Gửi duyệt khóa học: {course.Title}");
            return (true, "Đã gửi yêu cầu duyệt thành công.");
        }

        /// <summary>Admin/HR duyệt hoặc từ chối khóa học</summary>
        public (bool success, string msg) ProcessApproval(int approvalId, bool approved, string? comment, int processedByUserId)
        {
            var approval = _store.Approvals.FirstOrDefault(a => a.Id == approvalId);
            if (approval == null) return (false, "Không tìm thấy yêu cầu.");
            var course = GetById(approval.ReferenceId);
            if (course == null) return (false, "Không tìm thấy khóa học.");

            approval.Status = approved ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
            approval.Comment = comment;
            approval.ProcessedAt = DateTime.Now;
            approval.ProcessedByUserId = processedByUserId;

            if (approved)
            {
                course.Status = CourseStatus.Approved;
                _audit.Log(processedByUserId, "APPROVE_COURSE", "Course", course.Id.ToString(), $"Duyệt khóa học: {course.Title}");
                _notify.Send(course.CreatedByUserId, "Khóa học được duyệt", $"Khóa học '{course.Title}' đã được duyệt. Bạn có thể phát hành.", "success");
            }
            else
            {
                course.Status = CourseStatus.Rejected;
                course.RejectionReason = comment;
                _audit.Log(processedByUserId, "REJECT_COURSE", "Course", course.Id.ToString(), $"Từ chối khóa học: {course.Title}. Lý do: {comment}");
                _notify.Send(course.CreatedByUserId, "Khóa học bị từ chối", $"Khóa học '{course.Title}' bị từ chối. Lý do: {comment}", "danger");
            }
            return (true, approved ? "Đã duyệt khóa học." : "Đã từ chối khóa học.");
        }

        /// <summary>Phát hành khóa học (Approved → Published)</summary>
        public (bool success, string msg) Publish(int courseId, int userId)
        {
            var course = GetById(courseId);
            if (course == null) return (false, "Không tìm thấy.");
            if (course.Status != CourseStatus.Approved) return (false, "Chỉ phát hành khóa học đã được duyệt.");
            course.Status = CourseStatus.Published;
            course.PublishedAt = DateTime.Now;
            _audit.Log(userId, "PUBLISH_COURSE", "Course", courseId.ToString(), $"Phát hành khóa học: {course.Title}");
            return (true, "Khóa học đã được phát hành.");
        }
    }

    /// <summary>
    /// Batch / class management
    /// </summary>
    public class BatchService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        private readonly AuditService _audit;

        public BatchService(AuditService audit) { _audit = audit; }

        public List<Batch> GetAll() => _store.Batches;
        public Batch? GetById(int id) => _store.Batches.FirstOrDefault(b => b.Id == id);
        public List<Batch> GetByCourse(int courseId) => _store.Batches.Where(b => b.CourseId == courseId).ToList();
        public List<Batch> GetByTrainer(int trainerId) => _store.Batches.Where(b => b.TrainerId == trainerId).ToList();

        public Batch Create(Batch batch, int creatorId)
        {
            batch.Id = _store.NextBatchId();
            batch.CreatedByUserId = creatorId;
            batch.CreatedAt = DateTime.Now;
            batch.Status = BatchStatus.Planned;
            batch.Code = $"BATCH-{batch.Id:D3}";
            _store.Batches.Add(batch);
            _audit.Log(creatorId, "CREATE_BATCH", "Batch", batch.Id.ToString(), $"Tạo lớp học: {batch.Code} - {batch.ClassName}");
            return batch;
        }

        public (bool success, string msg) OpenRegistration(int batchId, int userId)
        {
            var batch = GetById(batchId);
            if (batch == null) return (false, "Không tìm thấy lớp học.");
            if (batch.Status != BatchStatus.Planned) return (false, "Chỉ mở đăng ký lớp ở trạng thái Dự kiến.");
            batch.Status = BatchStatus.OpenForRegistration;
            _audit.Log(userId, "OPEN_REGISTRATION", "Batch", batchId.ToString(), $"Mở đăng ký lớp: {batch.Code}");
            return (true, "Đã mở đăng ký.");
        }

        public (bool success, string msg) CloseRegistration(int batchId, int userId)
        {
            var batch = GetById(batchId);
            if (batch == null) return (false, "Không tìm thấy.");
            if (batch.Status != BatchStatus.OpenForRegistration) return (false, "Lớp học không trong trạng thái mở đăng ký.");
            batch.Status = BatchStatus.RegistrationClosed;
            _audit.Log(userId, "CLOSE_REGISTRATION", "Batch", batchId.ToString(), $"Đóng đăng ký lớp: {batch.Code}");
            return (true, "Đã đóng đăng ký.");
        }

        public (bool success, string msg) StartBatch(int batchId, int userId)
        {
            var batch = GetById(batchId);
            if (batch == null) return (false, "Không tìm thấy.");
            batch.Status = BatchStatus.Ongoing;
            _audit.Log(userId, "START_BATCH", "Batch", batchId.ToString(), $"Bắt đầu lớp học: {batch.Code}");
            return (true, "Lớp học đã bắt đầu.");
        }

        public (bool success, string msg) CompleteBatch(int batchId, int userId)
        {
            var batch = GetById(batchId);
            if (batch == null) return (false, "Không tìm thấy.");
            if (batch.Status != BatchStatus.Ongoing) return (false, "Chỉ hoàn thành lớp đang diễn ra.");
            batch.Status = BatchStatus.Completed;
            _audit.Log(userId, "COMPLETE_BATCH", "Batch", batchId.ToString(), $"Hoàn thành lớp học: {batch.Code}");
            return (true, "Lớp học đã hoàn thành.");
        }

        public int GetEnrollmentCount(int batchId) => _store.Enrollments.Count(e => e.BatchId == batchId && e.Status != EnrollmentStatus.Rejected && e.Status != EnrollmentStatus.Withdrawn);
        public int GetSeatsLeft(int batchId)
        {
            var batch = GetById(batchId);
            if (batch == null) return 0;
            return Math.Max(0, batch.MaxEnrollments - GetEnrollmentCount(batchId));
        }
    }

    /// <summary>
    /// Enrollment: đăng ký, duyệt, từ chối, hoàn thành
    /// </summary>
    public class EnrollmentService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        private readonly AuditService _audit;
        private readonly NotificationService _notify;
        private readonly BatchService _batchSvc;

        public EnrollmentService(AuditService audit, NotificationService notify, BatchService batchSvc)
        { _audit = audit; _notify = notify; _batchSvc = batchSvc; }

        public List<Enrollment> GetAll() => _store.Enrollments;
        public Enrollment? GetById(int id) => _store.Enrollments.FirstOrDefault(e => e.Id == id);
        public List<Enrollment> GetByUser(int userId) => _store.Enrollments.Where(e => e.UserId == userId).ToList();
        public List<Enrollment> GetByBatch(int batchId) => _store.Enrollments.Where(e => e.BatchId == batchId).ToList();

        /// <summary>Nhân viên đăng ký khóa học</summary>
        public (bool success, string msg) Enroll(int batchId, int userId)
        {
            var batch = _batchSvc.GetById(batchId);
            if (batch == null) return (false, "Không tìm thấy lớp học.");
            if (batch.Status != BatchStatus.OpenForRegistration) return (false, "Lớp học không trong trạng thái mở đăng ký.");
            if (_batchSvc.GetSeatsLeft(batchId) <= 0) return (false, "Lớp học đã đủ số chỗ.");
            if (DateTime.Now > batch.RegistrationDeadline) return (false, "Đã quá hạn đăng ký.");
            if (_store.Enrollments.Any(e => e.BatchId == batchId && e.UserId == userId && e.Status != EnrollmentStatus.Rejected && e.Status != EnrollmentStatus.Withdrawn))
                return (false, "Bạn đã đăng ký lớp học này rồi.");

            var course = _store.Courses.FirstOrDefault(c => c.Id == batch.CourseId);
            var user = _store.Users.FirstOrDefault(u => u.Id == userId);

            var enrollment = new Enrollment
            {
                Id = _store.NextEnrollmentId(), BatchId = batchId, UserId = userId,
                EnrolledAt = DateTime.Now,
                Status = (course?.RequiresSupervisorApproval == true && user?.SupervisorId != null)
                    ? EnrollmentStatus.PendingSupervisorApproval
                    : EnrollmentStatus.Approved
            };

            if (enrollment.Status == EnrollmentStatus.Approved) enrollment.ApprovedAt = DateTime.Now;
            _store.Enrollments.Add(enrollment);

            if (enrollment.Status == EnrollmentStatus.PendingSupervisorApproval && user?.SupervisorId != null)
            {
                var approval = new ApprovalRequest
                {
                    Id = _store.NextApprovalId(), Type = ApprovalType.EnrollmentApproval,
                    ReferenceId = enrollment.Id,
                    ReferenceTitle = $"Đăng ký: {user.FullName} → {course?.Title} ({batch.ClassName})",
                    RequestedByUserId = userId, AssignedToUserId = user.SupervisorId,
                    Status = ApprovalStatus.Pending, RequestedAt = DateTime.Now
                };
                _store.Approvals.Add(approval);
                _notify.Send(user.SupervisorId.Value, "Yêu cầu duyệt đăng ký", $"{user.FullName} đăng ký '{course?.Title}' cần bạn duyệt.", "warning", "/Approvals");
            }
            else
            {
                _notify.Send(userId, "Đăng ký thành công", $"Bạn đã được duyệt vào lớp '{batch.ClassName}'.", "success");
            }

            _audit.Log(userId, "ENROLL", "Enrollment", enrollment.Id.ToString(), $"Đăng ký học: {course?.Title} - {batch.ClassName}");
            return (true, enrollment.Status == EnrollmentStatus.PendingSupervisorApproval
                ? "Đã gửi yêu cầu đăng ký. Đang chờ quản lý duyệt."
                : "Đăng ký thành công.");
        }

        /// <summary>Supervisor/HR duyệt đăng ký</summary>
        public (bool success, string msg) ApproveEnrollment(int approvalId, bool approved, string? reason, int processedByUserId)
        {
            var approval = _store.Approvals.FirstOrDefault(a => a.Id == approvalId && a.Type == ApprovalType.EnrollmentApproval);
            if (approval == null) return (false, "Không tìm thấy yêu cầu.");
            var enrollment = GetById(approval.ReferenceId);
            if (enrollment == null) return (false, "Không tìm thấy đăng ký.");

            approval.Status = approved ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
            approval.Comment = reason;
            approval.ProcessedAt = DateTime.Now;
            approval.ProcessedByUserId = processedByUserId;

            if (approved)
            {
                enrollment.Status = EnrollmentStatus.Approved;
                enrollment.ApprovedAt = DateTime.Now;
                enrollment.ApprovedByUserId = processedByUserId;
                _notify.Send(enrollment.UserId, "Đăng ký được duyệt", "Yêu cầu đăng ký học của bạn đã được duyệt.", "success");
            }
            else
            {
                enrollment.Status = EnrollmentStatus.Rejected;
                enrollment.RejectionReason = reason;
                _notify.Send(enrollment.UserId, "Đăng ký bị từ chối", $"Yêu cầu đăng ký học bị từ chối. Lý do: {reason}", "danger");
            }

            _audit.Log(processedByUserId, approved ? "APPROVE_ENROLLMENT" : "REJECT_ENROLLMENT",
                "Enrollment", enrollment.Id.ToString(), approval.Comment ?? "");
            return (true, approved ? "Đã duyệt đăng ký." : "Đã từ chối đăng ký.");
        }

        /// <summary>Kiểm tra và đánh dấu hoàn thành enrollment</summary>
        public (bool completed, string reason) EvaluateCompletion(int enrollmentId)
        {
            var enrollment = GetById(enrollmentId);
            if (enrollment == null) return (false, "Không tìm thấy đăng ký.");
            var batch = _store.Batches.FirstOrDefault(b => b.Id == enrollment.BatchId);
            if (batch == null) return (false, "Không tìm thấy lớp học.");

            // Check attendance rate
            var totalSessions = _store.Sessions.Count(s => s.BatchId == batch.Id && s.IsCompleted);
            var presentCount = _store.AttendanceRecords.Count(a =>
                a.EnrollmentId == enrollmentId &&
                (a.Status == AttendanceStatus.Present || a.Status == AttendanceStatus.Late || a.Status == AttendanceStatus.Excused));
            decimal attendanceRate = totalSessions > 0 ? (decimal)presentCount / totalSessions * 100 : 0;
            enrollment.AttendanceRate = attendanceRate;

            var failReasons = new List<string>();
            if (totalSessions > 0 && attendanceRate < batch.MinAttendanceRate)
                failReasons.Add($"Tỷ lệ chuyên cần không đạt ({attendanceRate:F0}% < {batch.MinAttendanceRate}%)");

            // Check quiz
            var course = _store.Courses.FirstOrDefault(c => c.Id == batch.CourseId);
            var quizIds = course?.Quizzes.Select(q => q.Id).ToList() ?? new();
            if (quizIds.Any())
            {
                var bestSubmission = _store.Submissions
                    .Where(s => s.EnrollmentId == enrollmentId && quizIds.Contains(s.QuizId) && s.Status == QuizSubmissionStatus.Passed)
                    .OrderByDescending(s => s.ScorePercent)
                    .FirstOrDefault();
                if (bestSubmission != null) enrollment.FinalScore = bestSubmission.ScorePercent;
                else
                {
                    var lastSub = _store.Submissions.Where(s => s.EnrollmentId == enrollmentId && quizIds.Contains(s.QuizId)).OrderByDescending(s => s.SubmittedAt).FirstOrDefault();
                    if (lastSub != null)
                    {
                        enrollment.FinalScore = lastSub.ScorePercent;
                        failReasons.Add($"Điểm quiz không đạt ({lastSub.ScorePercent:F0}% < {batch.PassScore}%)");
                    }
                    else failReasons.Add("Chưa hoàn thành bài kiểm tra");
                }
            }

            if (failReasons.Any())
            {
                enrollment.Status = EnrollmentStatus.Failed;
                enrollment.FailReason = string.Join("; ", failReasons);
                return (false, enrollment.FailReason);
            }

            enrollment.Status = EnrollmentStatus.Completed;
            enrollment.CompletedAt = DateTime.Now;
            return (true, "Hoàn thành khóa học thành công.");
        }
    }

    /// <summary>
    /// Attendance management
    /// </summary>
    public class AttendanceService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        private readonly AuditService _audit;

        public AttendanceService(AuditService audit) { _audit = audit; }

        public AttendanceSession? GetSession(int id) => _store.Sessions.FirstOrDefault(s => s.Id == id);
        public List<AttendanceSession> GetByBatch(int batchId) => _store.Sessions.Where(s => s.BatchId == batchId).OrderBy(s => s.SessionDate).ToList();

        public AttendanceSession CreateSession(int batchId, string title, DateTime date, string timeSlot, int trainerId)
        {
            var session = new AttendanceSession
            {
                Id = _store.NextSessionId(), BatchId = batchId, Title = title,
                SessionDate = date, TimeSlot = timeSlot, IsCompleted = false, TrainerId = trainerId
            };
            _store.Sessions.Add(session);

            // Pre-create attendance records for all approved/in-progress enrollments
            var enrollments = _store.Enrollments.Where(e => e.BatchId == batchId && (e.Status == EnrollmentStatus.Approved || e.Status == EnrollmentStatus.InProgress)).ToList();
            foreach (var e in enrollments)
            {
                var record = new AttendanceRecord { Id = _store.NextAttendanceRecordId(), SessionId = session.Id, EnrollmentId = e.Id, UserId = e.UserId, Status = AttendanceStatus.Absent };
                _store.AttendanceRecords.Add(record);
                session.Records.Add(record);
            }
            return session;
        }

        public void SaveAttendance(int sessionId, Dictionary<int, AttendanceStatus> recordStatuses, int trainerId)
        {
            var session = GetSession(sessionId);
            if (session == null) return;
            foreach (var kv in recordStatuses)
            {
                var record = _store.AttendanceRecords.FirstOrDefault(r => r.Id == kv.Key);
                if (record != null) { record.Status = kv.Value; record.CheckedAt = DateTime.Now; }
            }
            session.IsCompleted = true;
            _audit.Log(trainerId, "MARK_ATTENDANCE", "Session", sessionId.ToString(), $"Điểm danh buổi học: {session.Title}");
        }

        public decimal CalculateAttendanceRate(int enrollmentId, int batchId)
        {
            var completedSessions = _store.Sessions.Count(s => s.BatchId == batchId && s.IsCompleted);
            if (completedSessions == 0) return 0;
            var present = _store.AttendanceRecords.Count(r => r.EnrollmentId == enrollmentId &&
                (r.Status == AttendanceStatus.Present || r.Status == AttendanceStatus.Late || r.Status == AttendanceStatus.Excused));
            return (decimal)present / completedSessions * 100;
        }
    }

    /// <summary>
    /// Quiz service: tạo, làm bài, chấm điểm
    /// </summary>
    public class QuizService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        private readonly AuditService _audit;
        private readonly NotificationService _notify;

        public QuizService(AuditService audit, NotificationService notify) { _audit = audit; _notify = notify; }

        public Quiz? GetById(int id) => _store.Quizzes.FirstOrDefault(q => q.Id == id);
        public List<Quiz> GetByCourse(int courseId) => _store.Quizzes.Where(q => q.CourseId == courseId).ToList();

        public QuizSubmission? GetActiveSubmission(int quizId, int enrollmentId) =>
            _store.Submissions.FirstOrDefault(s => s.QuizId == quizId && s.EnrollmentId == enrollmentId && s.Status == QuizSubmissionStatus.InProgress);

        public int GetAttemptCount(int quizId, int enrollmentId) =>
            _store.Submissions.Count(s => s.QuizId == quizId && s.EnrollmentId == enrollmentId);

        public List<QuizSubmission> GetByEnrollment(int enrollmentId) =>
            _store.Submissions.Where(s => s.EnrollmentId == enrollmentId).ToList();

        public QuizSubmission? GetBestSubmission(int quizId, int enrollmentId) =>
            _store.Submissions.Where(s => s.QuizId == quizId && s.EnrollmentId == enrollmentId)
                .OrderByDescending(s => s.ScorePercent).FirstOrDefault();

        /// <summary>Bắt đầu làm bài</summary>
        public (QuizSubmission? sub, string msg) StartQuiz(int quizId, int enrollmentId, int userId)
        {
            var quiz = GetById(quizId);
            if (quiz == null) return (null, "Không tìm thấy bài kiểm tra.");
            var attempts = GetAttemptCount(quizId, enrollmentId);
            if (attempts >= quiz.MaxAttempts) return (null, $"Đã đạt số lần làm tối đa ({quiz.MaxAttempts}).");

            var existing = GetActiveSubmission(quizId, enrollmentId);
            if (existing != null) return (existing, "Tiếp tục bài đang làm.");

            var sub = new QuizSubmission
            {
                Id = _store.NextSubmissionId(), QuizId = quizId, EnrollmentId = enrollmentId,
                UserId = userId, AttemptNumber = attempts + 1,
                Status = QuizSubmissionStatus.InProgress, StartedAt = DateTime.Now
            };
            _store.Submissions.Add(sub);
            return (sub, "ok");
        }

        /// <summary>Nộp bài và chấm điểm tự động</summary>
        public QuizSubmission SubmitQuiz(int submissionId, Dictionary<int, List<int>> answers, int userId)
        {
            var sub = _store.Submissions.FirstOrDefault(s => s.Id == submissionId)!;
            var quiz = GetById(sub.QuizId)!;
            sub.SubmittedAt = DateTime.Now;

            decimal totalPoints = quiz.Questions.Sum(q => q.Points);
            decimal earned = 0;

            foreach (var q in quiz.Questions)
            {
                answers.TryGetValue(q.Id, out var selected);
                selected ??= new();
                var correctIds = q.Options.Where(o => o.IsCorrect).Select(o => o.Id).ToHashSet();
                bool isCorrect = q.Type switch
                {
                    QuestionType.SingleChoice => selected.Count == 1 && correctIds.Contains(selected[0]),
                    QuestionType.TrueFalse => selected.Count == 1 && correctIds.Contains(selected[0]),
                    QuestionType.MultipleChoice => selected.Count == correctIds.Count && selected.All(s => correctIds.Contains(s)),
                    _ => false
                };
                decimal pts = isCorrect ? q.Points : 0;
                earned += pts;
                sub.Answers.Add(new QuizAnswer { Id = _store.NextAnswerId(), SubmissionId = submissionId, QuestionId = q.Id, SelectedOptionIds = selected, IsCorrect = isCorrect, PointsEarned = pts });
            }

            sub.Score = earned;
            sub.ScorePercent = totalPoints > 0 ? Math.Round(earned / totalPoints * 100, 2) : 0;
            sub.Status = sub.ScorePercent >= quiz.PassScore ? QuizSubmissionStatus.Passed : QuizSubmissionStatus.Failed;

            _audit.Log(userId, "SUBMIT_QUIZ", "Quiz", sub.QuizId.ToString(), $"Nộp bài kiểm tra: {quiz.Title} - Điểm: {sub.ScorePercent:F1}%");
            return sub;
        }
    }

    /// <summary>
    /// Certificate issuance
    /// </summary>
    public class CertificateService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        private readonly AuditService _audit;
        private readonly NotificationService _notify;

        public CertificateService(AuditService audit, NotificationService notify) { _audit = audit; _notify = notify; }

        public List<Certificate> GetAll() => _store.Certificates;
        public Certificate? GetById(int id) => _store.Certificates.FirstOrDefault(c => c.Id == id);
        public Certificate? GetByEnrollment(int enrollmentId) => _store.Certificates.FirstOrDefault(c => c.EnrollmentId == enrollmentId);
        public Certificate? GetByCode(string code) => _store.Certificates.FirstOrDefault(c => c.VerificationCode == code || c.CertificateCode == code);
        public List<Certificate> GetByUser(int userId) => _store.Certificates.Where(c => c.UserId == userId).ToList();

        /// <summary>Cấp chứng chỉ cho enrollment đã hoàn thành</summary>
        public (bool success, string msg, Certificate? cert) IssueCertificate(int enrollmentId, int issuedByUserId)
        {
            var enrollment = _store.Enrollments.FirstOrDefault(e => e.Id == enrollmentId);
            if (enrollment == null) return (false, "Không tìm thấy đăng ký.", null);
            if (enrollment.Status != EnrollmentStatus.Completed) return (false, "Học viên chưa hoàn thành khóa học.", null);

            var existing = GetByEnrollment(enrollmentId);
            if (existing != null) return (false, "Chứng chỉ đã được cấp.", existing);

            var batch = _store.Batches.FirstOrDefault(b => b.Id == enrollment.BatchId)!;
            var course = _store.Courses.FirstOrDefault(c => c.Id == batch.CourseId)!;
            if (!course.HasCertificate) return (false, "Khóa học này không có chứng chỉ.", null);

            var cert = new Certificate
            {
                Id = _store.NextCertificateId(),
                CertificateCode = $"CERT-{course.Code}-{DateTime.Now.Year}-{_store.NextCertificateId():D3}",
                VerificationCode = $"VRF-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                EnrollmentId = enrollmentId, UserId = enrollment.UserId,
                CourseId = batch.CourseId, BatchId = batch.Id,
                Status = CertificateStatus.Issued, IssuedAt = DateTime.Now,
                FinalScore = enrollment.FinalScore ?? 0
            };
            _store.Certificates.Add(cert);
            _notify.Send(enrollment.UserId, "Chứng chỉ đã được cấp", $"Chứng chỉ '{course.Title}' của bạn đã được cấp. Mã: {cert.CertificateCode}", "success");
            _audit.Log(issuedByUserId, "ISSUE_CERTIFICATE", "Certificate", cert.Id.ToString(), $"Cấp chứng chỉ {cert.CertificateCode}");
            return (true, "Đã cấp chứng chỉ.", cert);
        }
    }

    /// <summary>
    /// Audit log service
    /// </summary>
    public class AuditService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;

        public void Log(int userId, string action, string objectType, string objectId, string description)
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == userId);
            _store.AuditLogs.Add(new AuditLog
            {
                Id = _store.NextAuditLogId(), UserId = userId,
                UserName = user?.FullName ?? "Unknown",
                Action = action, ObjectType = objectType, ObjectId = objectId,
                Description = description, Timestamp = DateTime.Now
            });
        }
        public List<AuditLog> GetAll() => _store.AuditLogs.OrderByDescending(l => l.Timestamp).ToList();
        public List<AuditLog> GetRecent(int count = 20) => _store.AuditLogs.OrderByDescending(l => l.Timestamp).Take(count).ToList();
    }

    /// <summary>
    /// Notification service
    /// </summary>
    public class NotificationService
    {
        private readonly InMemoryDataStore _store = InMemoryDataStore.Instance;

        public void Send(int userId, string title, string message, string type = "info", string? actionUrl = null)
        {
            _store.Notifications.Add(new Notification
            {
                Id = _store.NextNotificationId(), UserId = userId, Title = title,
                Message = message, Type = type, ActionUrl = actionUrl, IsRead = false, CreatedAt = DateTime.Now
            });
        }

        public List<Notification> GetForUser(int userId) => _store.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToList();
        public int GetUnreadCount(int userId) => _store.Notifications.Count(n => n.UserId == userId && !n.IsRead);
        public void MarkRead(int userId) => _store.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToList().ForEach(n => n.IsRead = true);
    }
}
