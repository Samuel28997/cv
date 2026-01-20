using System.Diagnostics;
using System.Security.Claims;
using cv.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cv.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private UserService _userService; 
        private ProjectService _projectService;

        public HomeController(ILogger<HomeController> logger, UserService userService, ProjectService projectService)
        {
            _logger = logger;
            _userService = userService;
            _projectService= projectService;
        }
        public async Task<IActionResult> Index()
        {
            var userList = await GetThreeRandomUsers();
            if (User.Identity.IsAuthenticated) 
            {
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                var user = await _userService.GetUserByEmailAsync(userEmail);

                ViewBag.LoggedInUser = true;

                if (_projectService.GetLastProject(user.Id) != null) 
                {
                    ViewBag.ProjectEmpty = false;
                    ViewBag.Project = _projectService.GetLastProject(user.Id);
                    ViewBag.UserId = user.Id;
                
                }
                else
                {
                    ViewBag.ProjectEmpty = true;
                }
                

                return View(userList);
            }

            ViewBag.Project = _projectService.GetLastProject();
            return View(userList);
        }

        [HttpGet]
        public async Task<List<User>> GetThreeRandomUsers()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value; //hämtar mail för den inloggade
            var user = await _userService.GetUserByEmailAsync(userEmail);

            if (User.Identity.IsAuthenticated) { 
                return await _userService.GetThreeRandomUsersAsync(user, true); 
            }

            else 
            {
                return await _userService.GetThreeRandomUsersAsync(null, false);
            }
            
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
