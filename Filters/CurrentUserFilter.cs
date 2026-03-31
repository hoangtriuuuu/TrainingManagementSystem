using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TrainingManagementSystem.Services;

namespace TrainingManagementSystem.Filters
{
    /// <summary>
    /// Action filter that injects CurrentUser and UnreadCount into ViewData for all views
    /// </summary>
    public class CurrentUserFilter : IActionFilter
    {
        private readonly IAuthService _auth;
        private readonly NotificationService _notify;

        public CurrentUserFilter(IAuthService auth, NotificationService notify)
        {
            _auth = auth;
            _notify = notify;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.Controller is Controller controller)
            {
                var user = _auth.GetCurrentUser(context.HttpContext.Session);
                controller.ViewData["CurrentUser"] = user;
                controller.ViewData["UnreadCount"] = user != null ? _notify.GetUnreadCount(user.Id) : 0;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
