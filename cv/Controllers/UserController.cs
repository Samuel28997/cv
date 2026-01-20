using cv.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Xml.Serialization;
using cv.Models.Entities;
using System.Text.RegularExpressions;
using Microsoft.IdentityModel.Tokens;
using cv.Models.ViewModels;



namespace cv.Controllers
{
    public class UserController : Controller
    {
        private UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<UserController> _logger;
        private UserService _userService;
        private CVService _cvService;
        private readonly ProjectService _projectService;
        private MessageService _messageService;
        public UserController(MessageService messageService, CVService CVService, UserManager<User> userManager, SignInManager<User> signInManager, ILogger<UserController> logger, UserService service, ProjectService projectService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _userService = service;
            _cvService = CVService;
            _projectService = projectService;
            _messageService = messageService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            LoginViewModel loginViewModel = new LoginViewModel();

            if (User.Identity.IsAuthenticated)  
            {
                return RedirectToAction("Profile"); 
            }
            ViewBag.AcountCreated = TempData["CreatedAccount"];
            ViewBag.CreatedAccountMessage = TempData["RegisterMessage"];
            return View(loginViewModel);
        }

        //anropas när man besöker nåns CV, för att hålla räkning på hur många som besöker ett CV/profil
        public async Task UserVisitsAsync(int userId, int cvId)
        {
            await _cvService.UserVisitsCvAsync(userId, cvId);
        }

        [HttpGet]
        public IActionResult CreateCV()
        {
            return View();
        }

        public async Task<IActionResult> CreateCvAction(Models.CV cv, IFormFile? cvPicture)
        {
            var user = await LoggedInUserAsync();

            if (ModelState.IsValid && user.CVId == null) {

                if (cvPicture != null && cvPicture.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await cvPicture.CopyToAsync(memoryStream);
                        cv.CVPicture = memoryStream.ToArray();
                    }
                }

                await _cvService.CreateCv(cv, user);
                return RedirectToAction("Profile");
            }
            return View("CreateCV", cv);
        }

        [HttpGet]
        public async Task<IActionResult> EditCV()
        {
            var CV = await GetCvAsync();
            EditCvViewModel editCvViewModel = new EditCvViewModel();
            editCvViewModel.CVId = CV.CVId;
            editCvViewModel.Summary = CV.Summary;
            editCvViewModel.Skills = CV.Skills;
            editCvViewModel.Experience = CV.Experience;
            editCvViewModel.Education = CV.Education;

            return View(editCvViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> CV()
        {
            var user = await LoggedInUserAsync();
            var CV = await _cvService.GetCvAsync(user.CVId);

            if (User.Identity.IsAuthenticated) {

                string cvBase64Pic = await CVPicBase64Async();

                if (cvBase64Pic != null)
                {
                    ViewData["CVPicture"] = cvBase64Pic;
                }

                ViewData["User"] = await LoggedInUserAsync();
                ViewData["IsNotVisitor"] = true;
                ViewData["VisitorCount"] = await CountVisitors();

                return View(CV);
            }
            return View();
        }

       [Authorize]
       [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await LoggedInUserAsync();
                
                ViewData["ProfilePicture"] = await ProfilePicBase64Async();
                ViewData["VisitorCount"] = await CountVisitors();

                return View(user);  
            }
            return View();
        }

        [HttpGet]
        public async Task<User?> LoggedInUserAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _userService.GetUserByEmailAsync(userEmail);
            return user;
        }

        [HttpGet]
        public async Task<Models.CV> GetCvAsync()
        {
            var user = await LoggedInUserAsync();
            int? id = user.CVId;
            return await _cvService.GetCvAsync(id);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCVAsync(EditCvViewModel cvModel, IFormFile? cvPicture)
        {
            if (ModelState.IsValid)
            {
                if (cvPicture != null && cvPicture.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await cvPicture.CopyToAsync(memoryStream);
                        cvModel.CVPicture = memoryStream.ToArray();
                    }
                }

                await _cvService.UpdateCvAsync(cvModel);
                    
             return RedirectToAction("CV");

            }
            return View("EditCv", cvModel);
        }

        public string HashPassword(User user)
        {
            var passwordHasher = new PasswordHasher<User>();

            string hashedPW = passwordHasher.HashPassword(user, user.Password);

            return hashedPW;
        }

        public async Task<string> HashPasswordAsync(string email, string password)
        {
            var passwordHasher = new PasswordHasher<User>();

            User user = await _userService.GetUserByEmailAsync(email);

            string hashedPW = passwordHasher.HashPassword(null, password);

            return hashedPW;
        }

        [HttpPost]
        public async Task<IActionResult> UploadProfilePic(IFormFile? profilePicture)
        {

            if (profilePicture != null && profilePicture.Length > 0)
            {
                var user = await LoggedInUserAsync();

                    using (var memoryStream = new MemoryStream())
                    {
                        await profilePicture.CopyToAsync(memoryStream);
                        user.ProfilePicture = memoryStream.ToArray();
                    }
                
                    await _userService.SaveUserChangesAsync(user);

                return RedirectToAction("Profile"); 
            }

            ViewBag.UploadFailed = true;
            return View("Profile");
        }

        public async Task<string> ProfilePicBase64Async()
        {
            var user = await LoggedInUserAsync();
            byte[] byteImage = await _userService.GetProfilePictureAsync(user.Id);
            
            if(byteImage == null) { 
               return null;
            }
            else
            {
                string profilePictureBase64 = Convert.ToBase64String(byteImage);
                return profilePictureBase64;
            }
        }

        public async Task<string> CVPicBase64Async()
        {
            var user = await LoggedInUserAsync();
            byte[] byteImage = await _cvService.GetCvPictureAsync(user.CVId);

            if (byteImage == null)
            {
                return null;
            }
            else
            {
                string cvPictureBase64 = Convert.ToBase64String(byteImage);
                return cvPictureBase64;
            }
        }

        [HttpPost]
        public async Task<Boolean> ValidUserInfoAsync(string email, string password)
        {
            return await _userService.validEmailAndPasswordAsync(email, password);
        }

        [HttpPost]
        public async Task<IActionResult> LoginActionAsync(LoginViewModel lvm)
        {
            if (ModelState.IsValid && await ValidUserInfoAsync(lvm.Email, lvm.Password))
            {
                var user = await _userService.GetUserByEmailAsync(lvm.Email);

                if (user.Deactivated==false) { 

                //security stamp uppdateras innan varje inlogg  
                await _userManager.UpdateSecurityStampAsync(user);

                    //claims används i autentiseringssyfte 
                    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, user.Email)
                };

                //för att spara användaren i webbläsaren
                var identity = new ClaimsIdentity(claims, "ApplicationCookie");
                var principal = new ClaimsPrincipal(identity);

                var result = await _signInManager.PasswordSignInAsync(user, lvm.Password, lvm.RememberMe, false);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Profile");
                    }
                    //när inloggning inte går igenom
                    else
                    {
                        ViewBag.FailedLogin = true;
                        ViewBag.Message = "Inloggningen misslyckades, vänligen se till att email och lösenord är korrekt";
                        return View("Login");

                    }

                    }

                //när kontot är deaktiverat 
                else 
                {
                    ViewBag.FailedLogin = true;
                    ViewBag.Message = "Kontot är avaktiverat";
                    return View("Login");
                }   

            }

            //när model är valid (godkändt data annotation) men email och lösenord är fel
            else if (ModelState.IsValid && !await ValidUserInfoAsync(lvm.Email, lvm.Password))
            {
                ViewBag.FailedLogin = true;
                ViewBag.Message = "Inloggningen misslyckades, vänligen se till att email och lösenord är korrekt";
                return View("Login");
            }

            //när inloggning inte går igenom, användaren får feedback från adata annotations
            else
            {
                return View("Login");
            }
        }

        [HttpGet]
        public async Task<int> CountVisitors()
        {
            var user = await LoggedInUserAsync();
            return _userService.CountVisitors(user);
        }

        public async Task<IActionResult> LogoutAsync()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditUserAsync()
        {
            var user = await LoggedInUserAsync();
            EditUserViewModel eUvM = new EditUserViewModel();
            eUvM.FirstName = user.FirstName;
            eUvM.LastName = user.LastName;  
            eUvM.Address = user.Address;
            eUvM.IsPrivate = user.IsPrivate;
            return View(eUvM);
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.FailedPasswordChange = TempData["FailedPasswordChange"];
            ViewBag.Message = TempData["Message"];
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePasswordActionAsync(ChangePasswordViewModel changePwVm) 
        {

            if (await ValidUserInfoAsync(changePwVm.Email, changePwVm.Password))
            {
                var user = await LoggedInUserAsync();

                var loggedInUser = await LoggedInUserAsync();

                if (loggedInUser.Email==user.Email && changePwVm.NewPassword==changePwVm.NewPasswordRepeat)
                {
                    user.PasswordHash = await HashPasswordAsync(changePwVm.Email, changePwVm.NewPassword);

                    await _userService.ChangePasswordAsync(user);

                    TempData["FailedPasswordChange"] = false;
                    TempData["Message"] = "Lösenordet har ändrats";
                    return RedirectToAction("ChangePassword");
                }

                else if (loggedInUser.Email != user.Email)
                {
                    ViewBag.FailedPasswordChange = true;
                    ViewBag.Message = "Den angivna email stämmer inte överens med inte användarens email";
                    return View("ChangePassword");
                }

                return NoContent();
                
            }

            ViewBag.FailedPasswordChange = true;
            ViewBag.Message = "Fel email eller lösenord";
            return View("ChangePassword");
        }


        [HttpPost]
        public async Task<IActionResult> SaveUserAsync(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await LoggedInUserAsync();

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Address = model.Address;
                user.IsPrivate = model.IsPrivate;

                await _userService.SaveUserChangesAsync(user);

                return RedirectToAction("Profile", "User");
            }
            return View("EditUser", model);

        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(RegisterViewModel model)
        {
            if (ModelState.IsValid && await _userService.GetUserByEmailAsync(model.Email) == null)
            {
               
                 await _userService.AddUserAsync(model);
                 TempData["CreatedAccount"] = true;
                 TempData["RegisterMessage"] = "Konto har skapats";
                 return RedirectToAction("Login", "User");
                
            }

            else if(await _userService.GetUserByEmailAsync(model.Email) != null)
            {
                ViewBag.EmailExists = true;
                ViewBag.EmailMessage = "Det angivna email är inte tillgänglig, testa ett annat email";
                return View("Register", model); 
            }

            else
            {
                ViewBag.RegisterFailed = true;
                ViewBag.Message = "Registrering misslyckades, vänligen kontrollera informationen";
                return View("Register", model);
            }
        }

        
        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        // Sök efter användare
        [HttpGet]
        public async Task<IActionResult> SearchAction(SearchViewModel searchViewModel)
        {
            string searchTerms = searchViewModel.SearchString;

            //Denna if gör att det inte blir NullReferenceException på Regex.Replace-raden
            //om användaren söker med endast mellanrum
            if (searchTerms.IsNullOrEmpty())
            {
                searchTerms = string.Empty;
                ViewBag.SearchTermEmpty = true;
                return View("Search");
            }

            // tar bort extra space (" ") i början/slutet/mellan ord och komma tecken
            searchTerms = Regex.Replace(searchTerms.Trim(), @"[\s,]+", " ");

            var loggedInUser = await LoggedInUserAsync();

            List<string> searchTermList = searchTerms.Split(" ").ToList();

            if (User.Identity.IsAuthenticated)
            {

                List<User> searchResult = _userService.Search(searchTermList, loggedInUser.Id);

                ViewBag.SearchTerms = searchTerms;
                ViewBag.Search = true;

                return View("Search", searchResult);

            }

            else
            {
                List<User> searchResult = _userService.Search(searchTermList);
                ViewBag.SearchTerms = searchTerms;
                ViewBag.Search = true;
                return View("Search", searchResult);
            }
        }


        // Hämtar liknande användare om det finns
        [HttpGet]
        public async Task<IActionResult> SearchSimilarUsers(string searchTerms, int userId)
        {
            // tar bort extra space (" ") i början/slutet/mellan ord och komma tecken
            searchTerms = Regex.Replace(searchTerms.Trim(), @"[\s,]+", " ");

            var user = await LoggedInUserAsync();
            int visitingUserId = user.Id;

            List<string> searchTermList = searchTerms.Split(" ").ToList();
            List<User> searchResult = _userService.SearchSimilarUsers(searchTermList, User.Identity.IsAuthenticated, userId, visitingUserId);
            ViewBag.SearchTerms = searchTerms;
            ViewBag.Search = true;
            return View("Search", searchResult);
        }


        // Hämta andra användares profil
        [HttpGet]
        public async Task<IActionResult> UserProfileAsync(int id)
        {
            var visitedUser = await _userService.GetUserProfileAsync(id, User.Identity.IsAuthenticated);

            if (visitedUser == null)
            {
                return NotFound();
            }
            if (visitedUser.CV.CVPicture != null)
            {
                ViewData["CvPicture"] = Convert.ToBase64String(visitedUser.CV.CVPicture);
            }
            if(visitedUser.ProfilePicture != null)
            {
                ViewData["ProfilePicture"] = Convert.ToBase64String(visitedUser.ProfilePicture);

            }
            var visitingUser = await LoggedInUserAsync();

            if(visitingUser!= null && visitedUser.CVId != null && visitedUser.Id!=visitingUser.Id) { 
               await UserVisitsAsync(visitingUser.Id, visitedUser.CVId.Value); 
            }

            //Pre-fill av Messagedatan samt skickar med Visited
            var userProfileViewModel = new UserProfileViewModel 
            {
                User = visitedUser,
                SendMessage = new SendMessageViewModel
                {
                   ReceiverId = visitedUser.Id,
                   SenderId = visitingUser?.Id,
                   SenderName = visitingUser != null ? $"{visitingUser.FirstName} {visitingUser.LastName}" : null,
                   IsUserAuthenticated = User.Identity.IsAuthenticated
                }
            };
           

            return View(userProfileViewModel);
        }

        // Exportera användarens profil
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ExportProfile()
        {
            var user = await LoggedInUserAsync();

            if (user == null)
            {
                return NotFound("Användaren kunde inte hittas.");
            }

            var cv = await _cvService.GetCvAsync(user.CVId);
            var projects = await _userService.GetUserProjectsAsync(user.Id);

            ProfileExport profileExport;
            if (cv != null)
            {
                profileExport = new ProfileExport
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Address = user.Address,
                    Summary = cv.Summary,
                    Skills = cv.Skills,
                    Experience = cv.Experience,
                    Education = cv.Education,
                    Projects = projects.Select(p => new ProjectExport
                    {
                        Title = p.Title,
                        Description = p.Description
                    }).ToList()
                };
            }

            else
            {
                profileExport = new ProfileExport
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Address = user.Address,
                    Projects = projects.Select(p => new ProjectExport
                    {
                        Title = p.Title,
                        Description = p.Description
                    }).ToList()
                };
            }

            var serializer = new XmlSerializer(typeof(ProfileExport));
            using (var memoryStream = new MemoryStream())
            {
                serializer.Serialize(memoryStream, profileExport);
                var xmlData = Encoding.UTF8.GetString(memoryStream.ToArray());

                return File(Encoding.UTF8.GetBytes(xmlData), "application/xml", "ProfilExport.xml");
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeactivateAccount()
        {
            var user = await LoggedInUserAsync(); 

            if (user == null)
            {
                return NotFound("Något gick fel! Användaren hittades inte.");
            }

            _projectService.RemoveUserFromAllProjects(user.Id); 

            await _userService.DeactivateAccount(user.Id);

            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
