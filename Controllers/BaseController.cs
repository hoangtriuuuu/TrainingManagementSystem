using Microsoft.AspNetCore.Mvc;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Models;
using TrainingManagementSystem.Services;

namespace TrainingManagementSystem.Controllers
{
    /// <summary>
    /// Base controller: provides CurrentUser, session auth check, TempData helpers
    /// </summary>
    public abstract class BaseController : Controller
    {
        protected readonly IAuthService _auth;
        protected readonly InMemoryDataStore _store = InMemoryDataStore.Instance;
        protected readonly NotificationService _notify;

        protected BaseController(IAuthService auth, NotificationService notify)
        { _auth = auth; _notify = notify; }

        protected User? CurrentUser => _auth.GetCurrentUser(HttpContext.Session);

        protected IActionResult RequireLogin()
        {
            if (!_auth.IsLoggedIn(HttpContext.Session)) return RedirectToAction("Login", "Account");
            return null!;
        }

        protected void AddSuccess(string msg) => TempData["Success"] = msg;
        protected void AddError(string msg) => TempData["Error"] = msg;
        protected void AddInfo(string msg) => TempData["Info"] = msg;
    }
}
