using Microsoft.AspNetCore.Mvc;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Enums;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Services;
using TrainingManagementSystem.ViewModels;

namespace TrainingManagementSystem.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController(IAuthService auth, NotificationService notify) : base(auth, notify) { }

        // ── Demo mode: pick any user ──────────────────────────────────────
        public IActionResult Login(bool forceSwitch = false)
        {
            // Only redirect away if user is logged in AND this is not a forced account switch
            if (!forceSwitch && _auth.IsLoggedIn(HttpContext.Session))
                return RedirectToAction("Index", "Dashboard");

            var vm = new LoginViewModel { AvailableUsers = _store.Users.Where(u => u.IsActive).ToList() };
            ViewBag.Mode = "demo";
            return View(vm);
        }

        [HttpPost]
        public IActionResult Login(int selectedUserId)
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == selectedUserId && u.IsActive);
            if (user == null) { AddError("Người dùng không hợp lệ."); return RedirectToAction("Login"); }
            _auth.Login(HttpContext.Session, selectedUserId);
            AddSuccess($"Chào mừng {user.FullName}! Đã đăng nhập với vai trò {Helpers.StatusHelper.RoleLabel(user.Role)}.");
            return RedirectToAction("Index", "Dashboard");
        }

        // ── Switch account: log out then show login picker ────────────────
        public IActionResult SwitchAccount()
        {
            _auth.Logout(HttpContext.Session);
            return RedirectToAction("Login", new { forceSwitch = false });
        }

        // ── Username/Password mode ────────────────────────────────────────
        public IActionResult LoginPassword()
        {
            ViewBag.Mode = "password";
            return View();
        }

        [HttpPost]
        public IActionResult LoginPassword(string username, string password)
        {
            // Simple mock: password = "demo123" for all, or match username/username
            var user = _store.Users.FirstOrDefault(u =>
                (u.Username == username || u.Email == username) && u.IsActive);

            if (user == null || (password != "demo123" && password != user.Username))
            {
                AddError("Tên đăng nhập hoặc mật khẩu không đúng. (Mật khẩu mẫu: demo123 hoặc trùng tên username)");
                ViewBag.Username = username;
                ViewBag.Mode = "password";
                return View();
            }
            _auth.Login(HttpContext.Session, user.Id);
            AddSuccess($"Chào mừng {user.FullName}!");
            return RedirectToAction("Index", "Dashboard");
        }

        // ── Free registration ─────────────────────────────────────────────
        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Departments = _store.Departments;
            return View();
        }

        [HttpPost]
        public IActionResult Register(string fullName, string email, string username,
            string password, int departmentId, string registerType = "employee",
            string? certFile = null, string? experience = null)
        {
            if (_store.Users.Any(u => u.Username == username || u.Email == email))
            {
                AddError("Tên đăng nhập hoặc email đã tồn tại.");
                ViewBag.Departments = _store.Departments;
                return View();
            }
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                AddError("Vui lòng điền đầy đủ thông tin bắt buộc.");
                ViewBag.Departments = _store.Departments;
                return View();
            }

            bool isTrainer = registerType == "trainer";
            var newUser = new User
            {
                Id = _store.NextUserId(),
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Username = username.Trim(),
                Role = UserRole.Employee, // Always start as Employee; trainer approval needed
                DepartmentId = departmentId > 0 ? departmentId : 1,
                IsActive = !isTrainer, // Trainer accounts need approval first
                CreatedAt = DateTime.Now
            };
            _store.Users.Add(newUser);

            // Log
            var auditSvc = HttpContext.RequestServices.GetRequiredService<AuditService>();
            auditSvc.Log(newUser.Id, "REGISTER", "User", newUser.Id.ToString(),
                $"Tài khoản mới đăng ký: {newUser.FullName} ({(isTrainer ? "Đơn xin làm Giảng viên" : "Nhân viên")})");

            if (isTrainer)
            {
                // Notify admins and HR
                var notifySvc = HttpContext.RequestServices.GetRequiredService<NotificationService>();
                foreach (var admin in _store.Users.Where(u =>
                    u.Role == UserRole.Admin || u.Role == UserRole.HRManager))
                {
                    notifySvc.Send(admin.Id, "Đơn xin làm Giảng viên mới",
                        $"{fullName} đã nộp đơn xin làm Giảng viên và đang chờ duyệt.",
                        "warning", "/Admin/Users");
                }
                AddSuccess($"Đơn đăng ký Giảng viên đã được gửi. Tài khoản sẽ được kích hoạt sau khi Admin duyệt.");
            }
            else
            {
                AddSuccess($"Đăng ký thành công! Bạn có thể đăng nhập ngay.");
            }
            return RedirectToAction("LoginPassword");
        }

        public IActionResult Logout()
        {
            _auth.Logout(HttpContext.Session);
            return RedirectToAction("Login");
        }
    }
}
