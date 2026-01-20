using cv.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace cv.Controllers
{
	public class ProjectController : Controller
	{
		
        private readonly ILogger<HomeController> _logger;
		private ApplicationDbContext _context;
        private readonly ProjectService _projectService;
        private readonly UserService _userService;
        public ProjectController(ILogger<HomeController> logger, ApplicationDbContext context, ProjectService service, UserService userService)
		{
			_logger = logger;
            _context = context;
            _projectService = service;
            _userService = userService;
        }

        [Authorize]
		[HttpGet]
		public IActionResult Create()
		{
			Project project = new Project();
			return View(project);
		}

        public async Task<User> LoggedInUser()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value; //hämtar mail för den inloggade
            return await _userService.GetUserByEmailAsync(userEmail);
        }

        [Authorize]
        [HttpPost]
		public async Task<IActionResult> Create(Project project, int id)
		{
			var user = await LoggedInUser();

            project.CreatorId = user.Id;

            project.Creator = user;

            if (ModelState.IsValid)
			{
                await _projectService.Create(project);
				return RedirectToAction("List", "Project");
			}

			else 
            { 
                return View(project); 
            }
		}

        public Project? GetLastProject(int userId)
        {
            return _projectService.GetLastProject(userId);
        }

        

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}


        //hämtar projekt som den inloggade har gått med i
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyProjects()
        {
            var user = await LoggedInUser();
            int userId = user.Id;
            var projects = _context.Projects
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .Where(p => p.UserProjects.Any(up => up.User.Id == userId))
                .ToList();

            ViewBag.Editable = true;
            ViewBag.UserId = userId;

            return View("List", projects);
        }



        [Authorize]
        [HttpGet]
        //Genom att skriva =null i parametern så tillåter vi
        //anrop på metoden utan att ange en returnUrl, ifall
        //någon vill göra detta i framtiden. Denna parameter
        //är alltså valfri och blir null ifall den inte
        //skickas med. 
        public IActionResult Edit(int id, string returnUrl = null)
        {
            var project = _projectService.GetProject(id);

            if (project == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(userId == null)
            {
                return Unauthorized();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                return BadRequest("Ogiltigt användar-ID");
            }

            if (project.CreatorId != userIdInt)
            {
                return Forbid();
            }

            ViewBag.ReturnUrl = returnUrl;
            return View("EditProject", project);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Project project, string returnUrl = null)
        {
            var existingProject = _projectService.GetProject(id);

            if (existingProject == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            if (!int.TryParse(userId, out var userIdInt))
            {
                return BadRequest("Ogiltigt användar-ID");
            }

            if (existingProject.CreatorId != userIdInt)
            {
                return Forbid(); 
            }

            await _projectService.SaveEdit(id, project);

            return Redirect(returnUrl ?? Url.Action("List", "Project"));
        }

        private int? GetUserId()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //Detta under säger alltså att om userIdString kan parsas till en int
            //så gör den det och "svaret landar" i userId, om inte så returneras
            //(int?)null som är en "nullable integer" vilket innebär att userIdString
            //inte är ett giltgt userId

            //Det bör ju alltid vara ett giltigt ID men tydligen kan fel ske vid
            //specifika situationer och detta tycks vara ett bra sätt att hantera det på
            //utan att allt kraschar vid specifika edge-cases
            return int.TryParse(userIdString, out var userId) ? userId : (int?)null;
        }

        private IActionResult RedirectToReturnUrl(string returnUrl, string fallbackAction = nameof(List))
        {
            return Redirect(returnUrl ?? Url.Action(fallbackAction));
        }

        //Lista alla projekt
        [HttpGet]
        public IActionResult List(string returnUrl = null, bool editable = false)
        {
            var userId = GetUserId();

            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Contains("MyProjects"))
            {
                return RedirectToAction(nameof(MyProjects));
            }

            var projects = _context.Projects
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .ToList();

            if (!User.Identity.IsAuthenticated)
            {
                foreach (var project in projects)
                {
                    project.UserProjects = project.UserProjects
                        .Where(up => !up.User.IsPrivate)
                        .ToList();
                }
            }

            ViewBag.UserId = userId;
            ViewBag.Editable = userId.HasValue && projects.Any(p => p.CreatorId == userId.Value);
            return View(projects);
        }

        [HttpGet]
        public IActionResult Details(int id, string returnUrl)
        {
            var project = _projectService.GetDetails(id, User.Identity.IsAuthenticated);

            if (project == null)
            {
                return NotFound();
            }

            ViewBag.ReturnUrl = returnUrl ?? Url.Action("List");
            return View(project);
        }

        [Authorize]
        [HttpPost]
        public IActionResult JoinProject(int projectID, string returnUrl)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var project = _projectService.GetProject(projectID);
                if (project == null) throw new Exception("Projektet kunde inte hittas.");

                if (project.UserProjects.Any(up => up.UserId == userId.Value)) throw new Exception("Du är redan med i detta projekt.");

                _projectService.AddUserToProject(userId.Value, projectID);
                TempData["Success"] = "Du har gått med i projektet.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ett fel inträffade när du försökte gå med i projektet.";
            }

            return RedirectToReturnUrl(returnUrl);
        }


        [Authorize]
        [HttpPost]
        public IActionResult LeaveProject(int projectID, string returnUrl)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var project = _projectService.GetProject(projectID);
                if (project == null) throw new Exception("Projektet kunde inte hittas.");

                if (project.CreatorId == userId)
                    throw new Exception("Du kan inte lämna ditt eget projekt.");

                _projectService.RemoveUserFromProject(userId.Value, projectID);
                TempData["Success"] = "Du har lämnat projektet.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ett fel inträffade när du försökte lämna projektet.";
            }
            return RedirectToReturnUrl(returnUrl);
        }

    }
}
