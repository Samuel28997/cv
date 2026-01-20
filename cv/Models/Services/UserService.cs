using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cv.Models
{
	public class UserService
	{
        private readonly ApplicationDbContext _context; 
        

        public UserService(ApplicationDbContext context, UserManager<User> userManager) { 

            _context = context;
        }
        
        public async Task<User> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

            return user;
        }

        public int CountVisitors(User user)
        {
            return _context.UserVisitsCV.Where(c => c.CVId == user.CVId).ToList().Count();
        }

        public async Task<List<User>> GetThreeRandomUsersAsync(User? user, bool isLoggedIn)
        {
            if (isLoggedIn)
            {
                var random = new Random();
                return await _context.Users
                    .Where(u => u.Id != user.Id && !u.Deactivated && u.CVId != null) 
                    .OrderBy(u => Guid.NewGuid()) // Random order
                    .Take(3)
                    .ToListAsync(); 
            }
            else
            {
                if (await _context.Users.CountAsync(u => !u.IsPrivate && u.CVId != null) > 3) 
                {
                    var random = new Random();
                    return await _context.Users
                        .Where(u => !u.IsPrivate && !u.Deactivated && u.CVId != null)
                        .OrderBy(u => Guid.NewGuid())    // Random order
                        .Take(3)
                        .ToListAsync(); 
                }
                else
                {
                    return await _context.Users
                        .Where(u => !u.IsPrivate && !u.Deactivated && u.CVId != null ) 
                        .ToListAsync(); 
                }
            }
        }
 
        public async Task AddUserAsync(RegisterViewModel model)

        {    
            var passwordHasher = new PasswordHasher<User>();
            string hashPW = passwordHasher.HashPassword(model, model.Password);

                var user = new User
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Address = model.Address,
                    PasswordHash = hashPW,
                    
                };
                
                 _context.Add(user);
                await _context.SaveChangesAsync();
        }

        public byte[] ImageToByteArray(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        public async Task<byte[]> GetProfilePictureAsync(int UserId)
        {
            var user = await _context.Users.FindAsync(UserId);

            return user.ProfilePicture;
        }

        public async Task SaveUserChangesAsync(User user)
        {
            var existingUser = await _context.Users.FindAsync(user.Id);

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Address = user.Address;
            existingUser.IsPrivate = user.IsPrivate;

            if (user.ProfilePicture != null) 
            {
                existingUser.ProfilePicture = user.ProfilePicture;
                    }

            _context.Update(existingUser);
            await _context.SaveChangesAsync();
        }

        public List<User> SearchSimilarUsers(List<string> searchTerms, bool isLoggedIn, int visitedUserId, int visingUserId)
        {
            var users = _context.Users.Include(u => u.CV).Where(u => !u.Deactivated && u.CVId != null && u.Id !=visitedUserId);

            users = users.Where(u =>
                    searchTerms.Any(term => u.CV.Skills.Contains(term)));

            if (!isLoggedIn)
            {
                users = users.Where(u => !u.IsPrivate);
            }
            else
            {
                users = users.Where(u => u.Id != visingUserId);
            }

            return users.ToList();
        }

        public List<User>? Search(List<string> searchTerms, int loggedInUserId)
        {
            var users = _context.Users.Include(u => u.CV).Where(u => !u.Deactivated && u.CVId!=null && u.Id!=loggedInUserId);

            if (searchTerms.Count()>1) 
            {
                
                    //ifall två sökord, och de matchar för- och efternamn
                if (searchTerms.Count()==2 && users.Any(u => searchTerms.Any(term => u.FirstName.Equals(term)) && searchTerms.Any(term => u.LastName.Equals(term))))
                {
                    users = users.Where(u =>
                    searchTerms.Any(term => u.FirstName.Equals(term)) &&
                    searchTerms.Any(term => u.LastName.Equals(term)));
                }

                //2 eller mer sökord, två av de måste åtminstinne matcha med en av namnen och kompetens
                //(så går ej att söka på två kompetens/skills utan ett namn)
                else
                {
                    users = users.Where(u =>
                    searchTerms.Any(term => u.FirstName.Equals(term) || u.LastName.Equals(term)) &&
                    searchTerms.Any(term => u.CV.Skills.Contains(term)));
                }
            }

            //ett sökord, ska matcha med någon av för- och efternamn
            else
            {
                users = users.Where(u => 
                searchTerms.Any(term => u.FirstName.Equals(term) ||  u.LastName.Equals(term)));
            }

             return users.ToList();
        }

        //metodoverloading på förra, den här versionen för ej inloggade användare
        //som inte ska kunna se privata profiler
        public List<User>? Search(List<string> searchTerms)
        {
            var users = _context.Users.Include(u => u.CV).Where(u => !u.Deactivated && u.CVId != null && !u.IsPrivate);

            if (searchTerms.Count() > 1)
            {

                //ifall två sökord, och de matchar för- och efternamn
                if (searchTerms.Count() == 2 && users.Any(u => searchTerms.Any(term => u.FirstName.Equals(term)) && searchTerms.Any(term => u.LastName.Equals(term))))
                {
                    users = users.Where(u =>
                    searchTerms.Any(term => u.FirstName.Equals(term)) &&
                    searchTerms.Any(term => u.LastName.Equals(term)));
                }

                //2 eller mer sökord, två av de måste åtminstinne matcha med en av namnen och kompotens
                //(så går ej att söka på två kompetens/skills utan ett namn)
                else
                {
                    users = users.Where(u =>
                    searchTerms.Any(term => u.FirstName.Equals(term) || u.LastName.Equals(term)) &&
                    searchTerms.Any(term => u.CV.Skills.Contains(term)));
                }
            }

            //ett sökord, ska matcha med någon av för- och efternamn
            else
            {
                users = users.Where(u =>
                searchTerms.Any(term => u.FirstName.Equals(term) || u.LastName.Equals(term)));
            }

            return users.ToList();
        }

        public User GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }


        public async Task<User> GetUserProfileAsync(int id, bool isLoggedIn)
        {
            var user = await _context.Users
                .Include(u => u.CV)
                .Include(u => u.UserProjects)
                    .ThenInclude(up => up.Project)
                .FirstOrDefaultAsync(u => u.Id == id && !u.Deactivated);

            if (user == null)
            {
                return null;
            }

            if (user.IsPrivate && !isLoggedIn)
            {
                return null;
            }

            return user;
        }

        public async Task<List<Project>> GetUserProjectsAsync(int userId)
        {
            var projects = await _context.Projects
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .Where(p => p.UserProjects.Any(up => up.UserId == userId))
                .ToListAsync();

            return projects;
        }

        public Boolean ComparePassword(User user, string enteredPW)
        {
            var passwordHasher = new PasswordHasher<User>();
            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, enteredPW);

            return verificationResult == PasswordVerificationResult.Success;
        }

        public async Task<Boolean> validEmailAndPasswordAsync(string email, string password)
        {
            User user = await GetUserByEmailAsync(email);

            if (user != null && ComparePassword(user, password))
            {

                return true;
            }

            else
            {
                return false;
            }
        }

        public async Task ChangePasswordAsync(User user)
        {
                _context.Update(user);
                await _context.SaveChangesAsync();
        }

        public async Task DeactivateAccount(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if(user != null && !user.Deactivated)
            {
                user.Deactivated = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
