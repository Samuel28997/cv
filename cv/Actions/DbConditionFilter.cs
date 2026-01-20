using cv.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace cv
{
    public class DatabaseConditionFilter : IActionFilter
    {
        private readonly MessageService _messageService;
        private readonly UserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DatabaseConditionFilter(MessageService messageService, UserService userService, IHttpContextAccessor httpContextAccessor)
        {
            _messageService = messageService;
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        public User LoggedInUserAsync()
        {
            var userEmail = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;

            var user =  _userService.GetUserByEmail(userEmail);
            return user;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var user = LoggedInUserAsync();
            if (user != null)
            {
                var hasUnreadMessages = _messageService.HasUnreadMessages(user.Id);
                if (hasUnreadMessages) 
                {
                    int unreadMessagesCounter = _messageService.UnreadMessagesCounter(user.Id);
                    context.HttpContext.Items["UnreadMessagesCounter"] = unreadMessagesCounter;
                }
                context.HttpContext.Items["HasUnreadMessages"] = hasUnreadMessages;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            
        }
    }

}
