using TrainingManagementSystem.Enums;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Data
{
    /// <summary>
    /// Singleton in-memory data store — thay thế database trong demo
    /// </summary>
    public class InMemoryDataStore
    {
        private static InMemoryDataStore? _instance;
        private static readonly object _lock = new();

        public static InMemoryDataStore Instance
        {
            get
            {
                lock (_lock)
                {
                    _instance ??= new InMemoryDataStore();
                    return _instance;
                }
            }
        }

        // Counters for ID generation
        private int _nextUserId = 1;
        private int _nextCourseId = 1;
        private int _nextModuleId = 1;
        private int _nextLessonId = 1;
        private int _nextBatchId = 1;
        private int _nextEnrollmentId = 1;
        private int _nextSessionId = 1;
        private int _nextAttendanceRecordId = 1;
        private int _nextQuizId = 1;
        private int _nextQuestionId = 1;
        private int _nextOptionId = 1;
        private int _nextSubmissionId = 1;
        private int _nextAnswerId = 1;
        private int _nextCertificateId = 1;
        private int _nextApprovalId = 1;
        private int _nextNotificationId = 1;
        private int _nextAuditLogId = 1;
        private int _nextDepartmentId = 1;

        public int NextUserId() => _nextUserId++;
        public int NextCourseId() => _nextCourseId++;
        public int NextModuleId() => _nextModuleId++;
        public int NextLessonId() => _nextLessonId++;
        public int NextBatchId() => _nextBatchId++;
        public int NextEnrollmentId() => _nextEnrollmentId++;
        public int NextSessionId() => _nextSessionId++;
        public int NextAttendanceRecordId() => _nextAttendanceRecordId++;
        public int NextQuizId() => _nextQuizId++;
        public int NextQuestionId() => _nextQuestionId++;
        public int NextOptionId() => _nextOptionId++;
        public int NextSubmissionId() => _nextSubmissionId++;
        public int NextAnswerId() => _nextAnswerId++;
        public int NextCertificateId() => _nextCertificateId++;
        public int NextApprovalId() => _nextApprovalId++;
        public int NextNotificationId() => _nextNotificationId++;
        public int NextAuditLogId() => _nextAuditLogId++;
        public int NextDepartmentId() => _nextDepartmentId++;

        // Collections
        public List<Department> Departments { get; set; } = new();
        public List<User> Users { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
        public List<Batch> Batches { get; set; } = new();
        public List<Enrollment> Enrollments { get; set; } = new();
        public List<AttendanceSession> Sessions { get; set; } = new();
        public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
        public List<Quiz> Quizzes { get; set; } = new();
        public List<QuizSubmission> Submissions { get; set; } = new();
        public List<Certificate> Certificates { get; set; } = new();
        public List<ApprovalRequest> Approvals { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public List<AuditLog> AuditLogs { get; set; } = new();

        private InMemoryDataStore()
        {
            SeedData();
        }

        private void SeedData()
        {
            SeedDepartments();
            SeedUsers();
            SeedCourses();
            SeedBatches();
            SeedEnrollments();
            SeedSessions();
            SeedQuizzes();
            SeedCertificates();
            SeedApprovals();
            SeedAuditLogs();
            SeedNotifications();
        }

        private void SeedDepartments()
        {
            Departments.AddRange(new[]
            {
                new Department { Id = NextDepartmentId(), Name = "Công nghệ thông tin", Code = "IT", Description = "Phòng Công nghệ thông tin", ManagerId = 3 },
                new Department { Id = NextDepartmentId(), Name = "Nhân sự & Đào tạo", Code = "HR", Description = "Phòng Nhân sự và Đào tạo", ManagerId = 2 },
                new Department { Id = NextDepartmentId(), Name = "Kinh doanh & Marketing", Code = "BIZ", Description = "Phòng Kinh doanh và Marketing", ManagerId = 7 },
                new Department { Id = NextDepartmentId(), Name = "Tài chính kế toán", Code = "FIN", Description = "Phòng Tài chính", ManagerId = 8 },
            });
        }

        private void SeedUsers()
        {
            // Admin
            Users.Add(new User { Id = NextUserId(), FullName = "Nguyễn Văn Quản Trị", Email = "admin@company.vn", Username = "admin", Role = UserRole.Admin, DepartmentId = 2, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-12) });
            // HR Manager
            Users.Add(new User { Id = NextUserId(), FullName = "Trần Thị Thu Hương", Email = "hr@company.vn", Username = "hr_manager", Role = UserRole.HRManager, DepartmentId = 2, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-10) });
            // Trainer 1
            Users.Add(new User { Id = NextUserId(), FullName = "Lê Minh Tuấn", Email = "trainer1@company.vn", Username = "trainer_tuan", Role = UserRole.Trainer, DepartmentId = 1, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-8) });
            // Trainer 2
            Users.Add(new User { Id = NextUserId(), FullName = "Phạm Thị Lan Anh", Email = "trainer2@company.vn", Username = "trainer_lan", Role = UserRole.Trainer, DepartmentId = 2, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-6) });
            // Supervisor 1
            Users.Add(new User { Id = NextUserId(), FullName = "Hoàng Quốc Bảo", Email = "supervisor1@company.vn", Username = "sup_bao", Role = UserRole.Supervisor, DepartmentId = 1, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-9) });
            // Supervisor 2
            Users.Add(new User { Id = NextUserId(), FullName = "Đỗ Thị Mỹ Linh", Email = "supervisor2@company.vn", Username = "sup_linh", Role = UserRole.Supervisor, DepartmentId = 3, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-7) });
            // Employees
            Users.Add(new User { Id = NextUserId(), FullName = "Nguyễn Thị Bích Ngọc", Email = "emp1@company.vn", Username = "emp_ngoc", Role = UserRole.Employee, DepartmentId = 1, SupervisorId = 5, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-5) });
            Users.Add(new User { Id = NextUserId(), FullName = "Vũ Minh Khoa", Email = "emp2@company.vn", Username = "emp_khoa", Role = UserRole.Employee, DepartmentId = 1, SupervisorId = 5, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-4) });
            Users.Add(new User { Id = NextUserId(), FullName = "Trương Thị Hồng Nhung", Email = "emp3@company.vn", Username = "emp_nhung", Role = UserRole.Employee, DepartmentId = 3, SupervisorId = 6, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-3) });
            Users.Add(new User { Id = NextUserId(), FullName = "Đinh Văn Hải", Email = "emp4@company.vn", Username = "emp_hai", Role = UserRole.Employee, DepartmentId = 3, SupervisorId = 6, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-3) });
            Users.Add(new User { Id = NextUserId(), FullName = "Lý Thị Thu Thảo", Email = "emp5@company.vn", Username = "emp_thao", Role = UserRole.Employee, DepartmentId = 4, SupervisorId = 5, IsActive = true, CreatedAt = DateTime.Now.AddMonths(-2) });
        }

        private void SeedCourses()
        {
            // Course 1 - Published (IT)
            var c1 = new Course
            {
                Id = NextCourseId(), Code = "IT-001",
                Title = "Lập trình C# Cơ bản",
                Description = "Khóa học lập trình C# từ cơ bản đến nâng cao cho lập trình viên mới vào nghề. Bao gồm syntax, OOP, LINQ và các pattern cơ bản.",
                Objectives = "Nắm vững cú pháp C#; Hiểu và áp dụng được OOP; Viết được ứng dụng console và web cơ bản",
                DurationHours = 40, Format = CourseFormat.Hybrid, Level = CourseLevel.Basic,
                PassScore = 70, HasCertificate = true, Status = CourseStatus.Published,
                CreatedByUserId = 2, RequiresSupervisorApproval = true,
                CreatedAt = DateTime.Now.AddMonths(-3), PublishedAt = DateTime.Now.AddMonths(-2)
            };
            AddModulesToCourse(c1, new[]
            {
                ("Module 1: Giới thiệu C# và .NET", new[] { ("Cài đặt môi trường", 30), ("Cú pháp cơ bản", 60), ("Kiểu dữ liệu và biến", 45) }),
                ("Module 2: Lập trình hướng đối tượng", new[] { ("Class và Object", 60), ("Kế thừa và đa hình", 90), ("Interface và Abstract", 60) }),
                ("Module 3: LINQ và Collections", new[] { ("List và Dictionary", 45), ("LINQ cơ bản", 90), ("LINQ nâng cao", 60) })
            });
            c1.Quizzes.Add(CreateQuiz(c1.Id, "Kiểm tra C# Cơ bản", "Bài kiểm tra cuối khóa C# cơ bản"));
            Courses.Add(c1);

            // Course 2 - Published (HR/Soft skills)
            var c2 = new Course
            {
                Id = NextCourseId(), Code = "HR-001",
                Title = "Kỹ năng Giao tiếp Chuyên nghiệp",
                Description = "Phát triển kỹ năng giao tiếp, thuyết trình và làm việc nhóm trong môi trường doanh nghiệp.",
                Objectives = "Giao tiếp hiệu quả trong công việc; Thuyết trình tự tin; Xử lý xung đột chuyên nghiệp",
                DurationHours = 16, Format = CourseFormat.Offline, Level = CourseLevel.Basic,
                PassScore = 65, HasCertificate = true, Status = CourseStatus.Published,
                CreatedByUserId = 2, RequiresSupervisorApproval = false,
                CreatedAt = DateTime.Now.AddMonths(-4), PublishedAt = DateTime.Now.AddMonths(-3)
            };
            AddModulesToCourse(c2, new[]
            {
                ("Module 1: Giao tiếp hiệu quả", new[] { ("Nguyên tắc lắng nghe tích cực", 45), ("Kỹ năng đặt câu hỏi", 30) }),
                ("Module 2: Thuyết trình", new[] { ("Chuẩn bị bài thuyết trình", 60), ("Kỹ thuật trình bày", 90) })
            });
            c2.Quizzes.Add(CreateQuiz(c2.Id, "Kiểm tra Kỹ năng Giao tiếp", "Bài test đánh giá kỹ năng giao tiếp"));
            Courses.Add(c2);

            // Course 3 - PendingApproval
            var c3 = new Course
            {
                Id = NextCourseId(), Code = "IT-002",
                Title = "ASP.NET Core MVC Nâng cao",
                Description = "Xây dựng ứng dụng web enterprise với ASP.NET Core MVC, Entity Framework, và các pattern nâng cao.",
                Objectives = "Xây dựng web application với MVC; Tích hợp database với EF Core; Áp dụng Design Patterns",
                DurationHours = 60, Format = CourseFormat.Online, Level = CourseLevel.Advanced,
                PassScore = 75, HasCertificate = true, Status = CourseStatus.PendingApproval,
                PrerequisiteCourseId = 1,
                CreatedByUserId = 2, RequiresSupervisorApproval = true,
                CreatedAt = DateTime.Now.AddDays(-10)
            };
            AddModulesToCourse(c3, new[]
            {
                ("Module 1: MVC Pattern", new[] { ("Controllers và Actions", 90), ("Views và Razor", 60), ("Model Binding", 45) }),
                ("Module 2: Entity Framework Core", new[] { ("Code First Migrations", 90), ("LINQ to EF", 60) })
            });
            Courses.Add(c3);

            // Course 4 - Draft
            var c4 = new Course
            {
                Id = NextCourseId(), Code = "BIZ-001",
                Title = "Digital Marketing Cơ bản",
                Description = "Tổng quan về Digital Marketing: SEO, Social Media, Content Marketing, và Analytics.",
                Objectives = "Hiểu các kênh Digital Marketing; Lập kế hoạch campaign cơ bản; Đọc và phân tích báo cáo",
                DurationHours = 24, Format = CourseFormat.Online, Level = CourseLevel.Basic,
                PassScore = 70, HasCertificate = false, Status = CourseStatus.Draft,
                CreatedByUserId = 2,
                CreatedAt = DateTime.Now.AddDays(-5)
            };
            AddModulesToCourse(c4, new[]
            {
                ("Module 1: Tổng quan Digital Marketing", new[] { ("Các kênh marketing số", 60), ("Xây dựng chiến lược", 90) })
            });
            Courses.Add(c4);

            // Sync quizzes to main list
            foreach (var c in Courses)
                foreach (var q in c.Quizzes)
                    Quizzes.Add(q);
        }

        private void AddModulesToCourse(Course course, (string title, (string title, int mins)[] lessons)[] moduleDefs)
        {
            int modOrder = 1;
            foreach (var (mTitle, lessonDefs) in moduleDefs)
            {
                var mod = new CourseModule { Id = NextModuleId(), CourseId = course.Id, Title = mTitle, Order = modOrder++ };
                int lesOrder = 1;
                foreach (var (lTitle, mins) in lessonDefs)
                {
                    mod.Lessons.Add(new Lesson { Id = NextLessonId(), ModuleId = mod.Id, Title = lTitle, Content = $"Nội dung bài học: {lTitle}", DurationMinutes = mins, Order = lesOrder++, IsMandatory = true });
                }
                course.Modules.Add(mod);
            }
        }

        private Quiz CreateQuiz(int courseId, string title, string desc)
        {
            var quiz = new Quiz
            {
                Id = NextQuizId(), CourseId = courseId, Title = title, Description = desc,
                TimeLimitMinutes = 30, PassScore = 70, MaxAttempts = 3, IsActive = true
            };

            // Q1 - Single choice
            var q1 = new QuizQuestion { Id = NextQuestionId(), QuizId = quiz.Id, QuestionText = "Đâu là kiểu dữ liệu tham chiếu trong C#?", Type = QuestionType.SingleChoice, Points = 10, Order = 1 };
            q1.Options.AddRange(new[]
            {
                new QuizOption { Id = NextOptionId(), QuestionId = q1.Id, OptionText = "int", IsCorrect = false, OptionLabel = 'A' },
                new QuizOption { Id = NextOptionId(), QuestionId = q1.Id, OptionText = "string", IsCorrect = true, OptionLabel = 'B' },
                new QuizOption { Id = NextOptionId(), QuestionId = q1.Id, OptionText = "bool", IsCorrect = false, OptionLabel = 'C' },
                new QuizOption { Id = NextOptionId(), QuestionId = q1.Id, OptionText = "double", IsCorrect = false, OptionLabel = 'D' },
            });

            // Q2 - True/False
            var q2 = new QuizQuestion { Id = NextQuestionId(), QuizId = quiz.Id, QuestionText = "Trong OOP, Interface có thể chứa implementation code (trước C# 8).", Type = QuestionType.TrueFalse, Points = 10, Order = 2 };
            q2.Options.AddRange(new[]
            {
                new QuizOption { Id = NextOptionId(), QuestionId = q2.Id, OptionText = "Đúng", IsCorrect = false, OptionLabel = 'A' },
                new QuizOption { Id = NextOptionId(), QuestionId = q2.Id, OptionText = "Sai", IsCorrect = true, OptionLabel = 'B' },
            });

            // Q3 - Multiple choice
            var q3 = new QuizQuestion { Id = NextQuestionId(), QuizId = quiz.Id, QuestionText = "Chọn các access modifier trong C# (chọn tất cả đúng):", Type = QuestionType.MultipleChoice, Points = 20, Order = 3 };
            q3.Options.AddRange(new[]
            {
                new QuizOption { Id = NextOptionId(), QuestionId = q3.Id, OptionText = "public", IsCorrect = true, OptionLabel = 'A' },
                new QuizOption { Id = NextOptionId(), QuestionId = q3.Id, OptionText = "private", IsCorrect = true, OptionLabel = 'B' },
                new QuizOption { Id = NextOptionId(), QuestionId = q3.Id, OptionText = "hidden", IsCorrect = false, OptionLabel = 'C' },
                new QuizOption { Id = NextOptionId(), QuestionId = q3.Id, OptionText = "protected", IsCorrect = true, OptionLabel = 'D' },
            });

            // Q4
            var q4 = new QuizQuestion { Id = NextQuestionId(), QuizId = quiz.Id, QuestionText = "LINQ là viết tắt của gì?", Type = QuestionType.SingleChoice, Points = 10, Order = 4 };
            q4.Options.AddRange(new[]
            {
                new QuizOption { Id = NextOptionId(), QuestionId = q4.Id, OptionText = "Language Integrated Query", IsCorrect = true, OptionLabel = 'A' },
                new QuizOption { Id = NextOptionId(), QuestionId = q4.Id, OptionText = "Language Independent Query", IsCorrect = false, OptionLabel = 'B' },
                new QuizOption { Id = NextOptionId(), QuestionId = q4.Id, OptionText = "Linked Integration Query", IsCorrect = false, OptionLabel = 'C' },
                new QuizOption { Id = NextOptionId(), QuestionId = q4.Id, OptionText = "Large Instance Query", IsCorrect = false, OptionLabel = 'D' },
            });

            // Q5
            var q5 = new QuizQuestion { Id = NextQuestionId(), QuizId = quiz.Id, QuestionText = "Phương thức ToString() được kế thừa từ class nào?", Type = QuestionType.SingleChoice, Points = 10, Order = 5 };
            q5.Options.AddRange(new[]
            {
                new QuizOption { Id = NextOptionId(), QuestionId = q5.Id, OptionText = "String", IsCorrect = false, OptionLabel = 'A' },
                new QuizOption { Id = NextOptionId(), QuestionId = q5.Id, OptionText = "Object", IsCorrect = true, OptionLabel = 'B' },
                new QuizOption { Id = NextOptionId(), QuestionId = q5.Id, OptionText = "Console", IsCorrect = false, OptionLabel = 'C' },
                new QuizOption { Id = NextOptionId(), QuestionId = q5.Id, OptionText = "Type", IsCorrect = false, OptionLabel = 'D' },
            });

            quiz.Questions.AddRange(new[] { q1, q2, q3, q4, q5 });
            return quiz;
        }

        private void SeedBatches()
        {
            // Batch 1 - Course 1, Completed
            Batches.Add(new Batch { Id = NextBatchId(), Code = "IT001-B01", CourseId = 1, ClassName = "C# Cơ bản - Khóa 1/2025", StartDate = DateTime.Now.AddMonths(-2), EndDate = DateTime.Now.AddMonths(-1), RegistrationDeadline = DateTime.Now.AddMonths(-2).AddDays(-7), MaxEnrollments = 20, TrainerId = 3, Status = BatchStatus.Completed, Format = CourseFormat.Hybrid, Location = "Phòng 301 - Tòa A", Schedule = "Thứ 2, 4, 6 - 9:00-12:00", MinAttendanceRate = 80, PassScore = 70, CreatedByUserId = 2, CreatedAt = DateTime.Now.AddMonths(-3) });

            // Batch 2 - Course 1, Ongoing
            Batches.Add(new Batch { Id = NextBatchId(), Code = "IT001-B02", CourseId = 1, ClassName = "C# Cơ bản - Khóa 2/2025", StartDate = DateTime.Now.AddDays(-7), EndDate = DateTime.Now.AddDays(23), RegistrationDeadline = DateTime.Now.AddDays(-14), MaxEnrollments = 25, TrainerId = 3, Status = BatchStatus.Ongoing, Format = CourseFormat.Hybrid, Location = "Phòng 302 - Tòa A", Schedule = "Thứ 3, 5, 7 - 14:00-17:00", MinAttendanceRate = 80, PassScore = 70, CreatedByUserId = 2, CreatedAt = DateTime.Now.AddMonths(-1) });

            // Batch 3 - Course 1, OpenForRegistration
            Batches.Add(new Batch { Id = NextBatchId(), Code = "IT001-B03", CourseId = 1, ClassName = "C# Cơ bản - Khóa 3/2025", StartDate = DateTime.Now.AddDays(21), EndDate = DateTime.Now.AddDays(51), RegistrationDeadline = DateTime.Now.AddDays(14), MaxEnrollments = 20, TrainerId = 3, Status = BatchStatus.OpenForRegistration, Format = CourseFormat.Online, Location = "Online - Microsoft Teams", Schedule = "Thứ 2, 4 - 19:00-21:00", MinAttendanceRate = 75, PassScore = 70, CreatedByUserId = 2, CreatedAt = DateTime.Now.AddDays(-7) });

            // Batch 4 - Course 2, Completed
            Batches.Add(new Batch { Id = NextBatchId(), Code = "HR001-B01", CourseId = 2, ClassName = "Giao tiếp - Khóa 1/2025", StartDate = DateTime.Now.AddMonths(-3), EndDate = DateTime.Now.AddMonths(-2).AddDays(-15), RegistrationDeadline = DateTime.Now.AddMonths(-3).AddDays(-5), MaxEnrollments = 30, TrainerId = 4, Status = BatchStatus.Completed, Format = CourseFormat.Offline, Location = "Phòng Hội thảo - Tầng 5", Schedule = "Thứ 7 - 8:00-17:00", MinAttendanceRate = 80, PassScore = 65, CreatedByUserId = 2, CreatedAt = DateTime.Now.AddMonths(-4) });

            // Batch 5 - Course 2, OpenForRegistration  
            Batches.Add(new Batch { Id = NextBatchId(), Code = "HR001-B02", CourseId = 2, ClassName = "Giao tiếp - Khóa 2/2025", StartDate = DateTime.Now.AddDays(30), EndDate = DateTime.Now.AddDays(45), RegistrationDeadline = DateTime.Now.AddDays(20), MaxEnrollments = 25, TrainerId = 4, Status = BatchStatus.OpenForRegistration, Format = CourseFormat.Offline, Location = "Phòng Hội thảo - Tầng 5", Schedule = "Thứ 7 - 8:00-17:00", MinAttendanceRate = 80, PassScore = 65, CreatedByUserId = 2, CreatedAt = DateTime.Now.AddDays(-3) });

            // Batch 6 - Course 1, Planned
            Batches.Add(new Batch { Id = NextBatchId(), Code = "IT001-B04", CourseId = 1, ClassName = "C# Cơ bản - Khóa 4/2025", StartDate = DateTime.Now.AddDays(60), EndDate = DateTime.Now.AddDays(90), RegistrationDeadline = DateTime.Now.AddDays(50), MaxEnrollments = 20, TrainerId = 3, Status = BatchStatus.Planned, Format = CourseFormat.Hybrid, Location = "TBD", Schedule = "TBD", MinAttendanceRate = 80, PassScore = 70, CreatedByUserId = 2, CreatedAt = DateTime.Now.AddDays(-1) });
        }

        private void SeedEnrollments()
        {
            var now = DateTime.Now;
            // Batch 1 (Completed) enrollments
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 1, UserId = 7, Status = EnrollmentStatus.Completed, EnrolledAt = now.AddMonths(-3), ApprovedAt = now.AddMonths(-3).AddDays(1), CompletedAt = now.AddMonths(-1), AttendanceRate = 90, FinalScore = 85, ApprovedByUserId = 5 });
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 1, UserId = 8, Status = EnrollmentStatus.Completed, EnrolledAt = now.AddMonths(-3), ApprovedAt = now.AddMonths(-3).AddDays(1), CompletedAt = now.AddMonths(-1), AttendanceRate = 83, FinalScore = 72, ApprovedByUserId = 5 });
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 1, UserId = 9, Status = EnrollmentStatus.Failed, EnrolledAt = now.AddMonths(-3), ApprovedAt = now.AddMonths(-3).AddDays(1), AttendanceRate = 60, FinalScore = 55, FailReason = "Tỷ lệ chuyên cần không đạt (60% < 80%), Điểm quiz không đạt (55 < 70)", ApprovedByUserId = 6 });

            // Batch 2 (Ongoing) enrollments
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 2, UserId = 7, Status = EnrollmentStatus.InProgress, EnrolledAt = now.AddDays(-14), ApprovedAt = now.AddDays(-13), AttendanceRate = 75, ApprovedByUserId = 5 });
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 2, UserId = 10, Status = EnrollmentStatus.InProgress, EnrolledAt = now.AddDays(-14), ApprovedAt = now.AddDays(-13), AttendanceRate = 80, ApprovedByUserId = 6 });
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 2, UserId = 11, Status = EnrollmentStatus.InProgress, EnrolledAt = now.AddDays(-14), ApprovedAt = now.AddDays(-13), AttendanceRate = 100, ApprovedByUserId = 5 });

            // Batch 3 (OpenForRegistration) - pending approvals
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 3, UserId = 9, Status = EnrollmentStatus.PendingSupervisorApproval, EnrolledAt = now.AddDays(-2) });
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 3, UserId = 10, Status = EnrollmentStatus.Approved, EnrolledAt = now.AddDays(-3), ApprovedAt = now.AddDays(-2), ApprovedByUserId = 6 });

            // Batch 4 (Completed) enrollments
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 4, UserId = 9, Status = EnrollmentStatus.Completed, EnrolledAt = now.AddMonths(-4), ApprovedAt = now.AddMonths(-4).AddDays(1), CompletedAt = now.AddMonths(-2).AddDays(-15), AttendanceRate = 100, FinalScore = 82, ApprovedByUserId = 6 });
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 4, UserId = 11, Status = EnrollmentStatus.Completed, EnrolledAt = now.AddMonths(-4), ApprovedAt = now.AddMonths(-4).AddDays(1), CompletedAt = now.AddMonths(-2).AddDays(-15), AttendanceRate = 100, FinalScore = 90, ApprovedByUserId = 5 });

            // Batch 5 (OpenForRegistration)
            Enrollments.Add(new Enrollment { Id = NextEnrollmentId(), BatchId = 5, UserId = 7, Status = EnrollmentStatus.Submitted, EnrolledAt = now.AddDays(-1) });
        }

        private void SeedSessions()
        {
            var now = DateTime.Now;
            // Sessions for Batch 2 (Ongoing)
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 2, Title = "Buổi 1: Giới thiệu C# & Cài đặt môi trường", SessionDate = now.AddDays(-7), TimeSlot = "14:00-17:00", IsCompleted = true, TrainerId = 3 });
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 2, Title = "Buổi 2: Cú pháp cơ bản & Kiểu dữ liệu", SessionDate = now.AddDays(-5), TimeSlot = "14:00-17:00", IsCompleted = true, TrainerId = 3 });
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 2, Title = "Buổi 3: Class và Object", SessionDate = now.AddDays(-3), TimeSlot = "14:00-17:00", IsCompleted = true, TrainerId = 3 });
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 2, Title = "Buổi 4: Kế thừa và Đa hình", SessionDate = now.AddDays(1), TimeSlot = "14:00-17:00", IsCompleted = false, TrainerId = 3 });

            // Sessions for Batch 1 (Completed)
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 1, Title = "Buổi 1: Intro", SessionDate = now.AddMonths(-2), TimeSlot = "09:00-12:00", IsCompleted = true, TrainerId = 3 });
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 1, Title = "Buổi 2: OOP", SessionDate = now.AddMonths(-2).AddDays(2), TimeSlot = "09:00-12:00", IsCompleted = true, TrainerId = 3 });
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 1, Title = "Buổi 3: LINQ", SessionDate = now.AddMonths(-2).AddDays(4), TimeSlot = "09:00-12:00", IsCompleted = true, TrainerId = 3 });
            Sessions.Add(new AttendanceSession { Id = NextSessionId(), BatchId = 1, Title = "Buổi 4: Tổng kết", SessionDate = now.AddMonths(-1).AddDays(-5), TimeSlot = "09:00-12:00", IsCompleted = true, TrainerId = 3 });

            // Seed attendance records for completed sessions
            SeedAttendanceForSession(1, new[] { (1, AttendanceStatus.Present), (2, AttendanceStatus.Present), (3, AttendanceStatus.Late) });
            SeedAttendanceForSession(2, new[] { (1, AttendanceStatus.Present), (2, AttendanceStatus.Present), (3, AttendanceStatus.Absent) });
            SeedAttendanceForSession(3, new[] { (4, AttendanceStatus.Present), (5, AttendanceStatus.Present), (6, AttendanceStatus.Present) });
            SeedAttendanceForSession(5, new[] { (1, AttendanceStatus.Present), (2, AttendanceStatus.Present), (3, AttendanceStatus.Present) });
            SeedAttendanceForSession(6, new[] { (1, AttendanceStatus.Present), (2, AttendanceStatus.Present), (3, AttendanceStatus.Absent) });
            SeedAttendanceForSession(7, new[] { (1, AttendanceStatus.Present), (2, AttendanceStatus.Late), (3, AttendanceStatus.Absent) });
            SeedAttendanceForSession(8, new[] { (1, AttendanceStatus.Present), (2, AttendanceStatus.Present), (3, AttendanceStatus.Absent) });
        }

        private void SeedAttendanceForSession(int sessionId, (int enrollmentId, AttendanceStatus status)[] records)
        {
            var session = Sessions.FirstOrDefault(s => s.Id == sessionId);
            if (session == null) return;
            foreach (var (eid, status) in records)
            {
                var enrollment = Enrollments.FirstOrDefault(e => e.Id == eid);
                if (enrollment == null) continue;
                var record = new AttendanceRecord
                {
                    Id = NextAttendanceRecordId(), SessionId = sessionId,
                    EnrollmentId = eid, UserId = enrollment.UserId,
                    Status = status, CheckedAt = session.SessionDate.AddHours(9)
                };
                AttendanceRecords.Add(record);
                session.Records.Add(record);
            }
        }

        private void SeedQuizzes()
        {
            // Seed a sample completed submission for enrollment 1
            var sub = new QuizSubmission
            {
                Id = NextSubmissionId(), QuizId = 1, EnrollmentId = 1, UserId = 7,
                AttemptNumber = 1, Status = QuizSubmissionStatus.Passed,
                StartedAt = DateTime.Now.AddMonths(-1).AddDays(-5),
                SubmittedAt = DateTime.Now.AddMonths(-1).AddDays(-5).AddMinutes(25),
                Score = 50, ScorePercent = 83.33m
            };
            Submissions.Add(sub);

            var sub2 = new QuizSubmission
            {
                Id = NextSubmissionId(), QuizId = 1, EnrollmentId = 2, UserId = 8,
                AttemptNumber = 1, Status = QuizSubmissionStatus.Passed,
                StartedAt = DateTime.Now.AddMonths(-1).AddDays(-4),
                SubmittedAt = DateTime.Now.AddMonths(-1).AddDays(-4).AddMinutes(28),
                Score = 40, ScorePercent = 66.67m
            };
            Submissions.Add(sub2);

            var sub3 = new QuizSubmission
            {
                Id = NextSubmissionId(), QuizId = 1, EnrollmentId = 3, UserId = 9,
                AttemptNumber = 1, Status = QuizSubmissionStatus.Failed,
                StartedAt = DateTime.Now.AddMonths(-1).AddDays(-3),
                SubmittedAt = DateTime.Now.AddMonths(-1).AddDays(-3).AddMinutes(30),
                Score = 30, ScorePercent = 50m
            };
            Submissions.Add(sub3);
        }

        private void SeedCertificates()
        {
            // Certificates for completed enrollments
            Certificates.Add(new Certificate { Id = NextCertificateId(), CertificateCode = "CERT-IT001-2025-001", VerificationCode = "VRF-A1B2C3D4", EnrollmentId = 1, UserId = 7, CourseId = 1, BatchId = 1, Status = CertificateStatus.Issued, IssuedAt = DateTime.Now.AddMonths(-1), FinalScore = 85 });
            Certificates.Add(new Certificate { Id = NextCertificateId(), CertificateCode = "CERT-IT001-2025-002", VerificationCode = "VRF-E5F6G7H8", EnrollmentId = 2, UserId = 8, CourseId = 1, BatchId = 1, Status = CertificateStatus.Issued, IssuedAt = DateTime.Now.AddMonths(-1), FinalScore = 72 });
            Certificates.Add(new Certificate { Id = NextCertificateId(), CertificateCode = "CERT-HR001-2025-001", VerificationCode = "VRF-I9J0K1L2", EnrollmentId = 9, UserId = 9, CourseId = 2, BatchId = 4, Status = CertificateStatus.Issued, IssuedAt = DateTime.Now.AddMonths(-2).AddDays(-10), FinalScore = 82 });
            Certificates.Add(new Certificate { Id = NextCertificateId(), CertificateCode = "CERT-HR001-2025-002", VerificationCode = "VRF-M3N4O5P6", EnrollmentId = 10, UserId = 11, CourseId = 2, BatchId = 4, Status = CertificateStatus.Issued, IssuedAt = DateTime.Now.AddMonths(-2).AddDays(-10), FinalScore = 90 });
        }

        private void SeedApprovals()
        {
            var now = DateTime.Now;
            // Course approval for course 3 (PendingApproval)
            Approvals.Add(new ApprovalRequest { Id = NextApprovalId(), Type = ApprovalType.CourseApproval, ReferenceId = 3, ReferenceTitle = "ASP.NET Core MVC Nâng cao", RequestedByUserId = 2, AssignedToUserId = 1, Status = ApprovalStatus.Pending, RequestedAt = now.AddDays(-8) });

            // Enrollment approvals
            Approvals.Add(new ApprovalRequest { Id = NextApprovalId(), Type = ApprovalType.EnrollmentApproval, ReferenceId = 7, ReferenceTitle = "Đăng ký: Nguyễn Thị Hồng Nhung → C# Cơ bản (Khóa 3)", RequestedByUserId = 9, AssignedToUserId = 6, Status = ApprovalStatus.Pending, RequestedAt = now.AddDays(-2) });

            // Completed approvals for history
            Approvals.Add(new ApprovalRequest { Id = NextApprovalId(), Type = ApprovalType.CourseApproval, ReferenceId = 1, ReferenceTitle = "Lập trình C# Cơ bản", RequestedByUserId = 2, AssignedToUserId = 1, Status = ApprovalStatus.Approved, RequestedAt = now.AddMonths(-3), ProcessedAt = now.AddMonths(-3).AddDays(2), ProcessedByUserId = 1, Comment = "Nội dung tốt, phù hợp kế hoạch đào tạo Q1." });
            Approvals.Add(new ApprovalRequest { Id = NextApprovalId(), Type = ApprovalType.CourseApproval, ReferenceId = 2, ReferenceTitle = "Kỹ năng Giao tiếp Chuyên nghiệp", RequestedByUserId = 2, AssignedToUserId = 1, Status = ApprovalStatus.Approved, RequestedAt = now.AddMonths(-4), ProcessedAt = now.AddMonths(-4).AddDays(1), ProcessedByUserId = 1, Comment = "Duyệt. Đảm bảo chất lượng giảng viên." });
        }

        private void SeedAuditLogs()
        {
            var now = DateTime.Now;
            var logs = new[]
            {
                (now.AddMonths(-4), 2, "Trần Thị Thu Hương", "CREATE_COURSE", "Course", "2", "Tạo khóa học: Kỹ năng Giao tiếp Chuyên nghiệp"),
                (now.AddMonths(-4), 2, "Trần Thị Thu Hương", "SUBMIT_APPROVAL", "Course", "2", "Gửi duyệt khóa học: Kỹ năng Giao tiếp Chuyên nghiệp"),
                (now.AddMonths(-4).AddDays(1), 1, "Nguyễn Văn Quản Trị", "APPROVE_COURSE", "Course", "2", "Duyệt khóa học: Kỹ năng Giao tiếp Chuyên nghiệp"),
                (now.AddMonths(-3), 2, "Trần Thị Thu Hương", "CREATE_COURSE", "Course", "1", "Tạo khóa học: Lập trình C# Cơ bản"),
                (now.AddMonths(-3), 2, "Trần Thị Thu Hương", "SUBMIT_APPROVAL", "Course", "1", "Gửi duyệt khóa học: Lập trình C# Cơ bản"),
                (now.AddMonths(-3).AddDays(2), 1, "Nguyễn Văn Quản Trị", "APPROVE_COURSE", "Course", "1", "Duyệt khóa học: Lập trình C# Cơ bản"),
                (now.AddMonths(-3).AddDays(3), 2, "Trần Thị Thu Hương", "PUBLISH_COURSE", "Course", "1", "Phát hành khóa học: Lập trình C# Cơ bản"),
                (now.AddMonths(-3), 2, "Trần Thị Thu Hương", "CREATE_BATCH", "Batch", "1", "Tạo lớp học: IT001-B01 - C# Cơ bản Khóa 1"),
                (now.AddMonths(-3).AddDays(1), 2, "Trần Thị Thu Hương", "OPEN_REGISTRATION", "Batch", "1", "Mở đăng ký lớp: IT001-B01"),
                (now.AddMonths(-3), 7, "Nguyễn Thị Bích Ngọc", "ENROLL", "Enrollment", "1", "Đăng ký học: C# Cơ bản - IT001-B01"),
                (now.AddMonths(-3).AddDays(1), 5, "Hoàng Quốc Bảo", "APPROVE_ENROLLMENT", "Enrollment", "1", "Duyệt đăng ký học của Nguyễn Thị Bích Ngọc"),
                (now.AddDays(-7), 3, "Lê Minh Tuấn", "MARK_ATTENDANCE", "Session", "1", "Điểm danh buổi 1 - Lớp IT001-B02"),
                (now.AddMonths(-1), 7, "Nguyễn Thị Bích Ngọc", "SUBMIT_QUIZ", "Quiz", "1", "Nộp bài kiểm tra C# - Đạt 83.33%"),
                (now.AddMonths(-1), 2, "Trần Thị Thu Hương", "ISSUE_CERTIFICATE", "Certificate", "1", "Cấp chứng chỉ: CERT-IT001-2025-001 cho Nguyễn Thị Bích Ngọc"),
                (now.AddDays(-10), 2, "Trần Thị Thu Hương", "CREATE_COURSE", "Course", "3", "Tạo khóa học: ASP.NET Core MVC Nâng cao"),
                (now.AddDays(-8), 2, "Trần Thị Thu Hương", "SUBMIT_APPROVAL", "Course", "3", "Gửi duyệt khóa học: ASP.NET Core MVC Nâng cao"),
            };

            int id = 1;
            foreach (var (ts, uid, uname, action, objType, objId, desc) in logs)
            {
                AuditLogs.Add(new AuditLog { Id = id++, Timestamp = ts, UserId = uid, UserName = uname, Action = action, ObjectType = objType, ObjectId = objId, Description = desc });
            }
            _nextAuditLogId = id;
        }

        private void SeedNotifications()
        {
            var now = DateTime.Now;
            Notifications.Add(new Notification { Id = NextNotificationId(), UserId = 7, Title = "Đăng ký thành công", Message = "Bạn đã đăng ký khóa học C# Cơ bản (Khóa 3/2025) thành công.", IsRead = false, CreatedAt = now.AddDays(-1), Type = "success" });
            Notifications.Add(new Notification { Id = NextNotificationId(), UserId = 6, Title = "Yêu cầu duyệt mới", Message = "Nguyễn Thị Hồng Nhung đã đăng ký khóa học C# Cơ bản và cần bạn duyệt.", IsRead = false, CreatedAt = now.AddDays(-2), Type = "warning", ActionUrl = "/Approvals" });
            Notifications.Add(new Notification { Id = NextNotificationId(), UserId = 7, Title = "Chứng chỉ đã được cấp", Message = "Chứng chỉ C# Cơ bản của bạn đã được cấp. Mã: CERT-IT001-2025-001", IsRead = true, CreatedAt = now.AddMonths(-1), Type = "success" });
            Notifications.Add(new Notification { Id = NextNotificationId(), UserId = 1, Title = "Yêu cầu duyệt khóa học", Message = "Có 1 khóa học mới đang chờ duyệt: ASP.NET Core MVC Nâng cao", IsRead = false, CreatedAt = now.AddDays(-8), Type = "info", ActionUrl = "/Approvals" });
        }
    }
}
