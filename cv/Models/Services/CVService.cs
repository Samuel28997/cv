using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;

namespace cv.Models
{
	public class CVService
	{

        private readonly ApplicationDbContext _context;
        private readonly UserService _userService;


        public CVService(ApplicationDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task CreateCv(CV cv, User user)
        {
            _context.Add(cv);
            
            var existingUser = await _context.Users.FindAsync(user.Id);
            _context.SaveChanges();
            if (existingUser != null) { existingUser.CVId = cv.CVId; }
            _context.SaveChanges();
        }

        public async Task UserVisitsCvAsync(int userId, int cvId)
        {
            bool visitedAlready = _context.UserVisitsCV
                       .Any(uv => uv.UserId == userId && uv.CVId == cvId);

            if (!visitedAlready) 
            { 

            UserVisitsCV userVisitsCV = new UserVisitsCV();

            userVisitsCV.CVId = cvId;
            userVisitsCV.UserId = userId;

            _context.Add(userVisitsCV);
            await _context.SaveChangesAsync();
            }
        }

        public async Task<CV> GetCvAsync(int? Id) 
        {
            var CV = await _context.CVs.FindAsync(Id);
            return CV;
        }
        public async Task SaveCvPictureAsync(int? id, Image image)
        {
            var byteImage = _userService.ImageToByteArray(image);

                var CV = await _context.CVs.FindAsync(id);

                CV.CVPicture = byteImage;
                _context.Update(CV);
                await _context.SaveChangesAsync();
        }

        public async Task UpdateCvAsync(EditCvViewModel cvModel)
        {
                var existingCV = await _context.CVs.FindAsync(cvModel.CVId);
            
                existingCV.Skills = cvModel.Skills;
                existingCV.Experience = cvModel.Experience;
                existingCV.Education = cvModel.Education;
                existingCV.Summary = cvModel.Summary;

            if (cvModel.CVPicture != null) 
            { 
                existingCV.CVPicture = cvModel.CVPicture; 
            }
                _context.Update(existingCV);
                await _context.SaveChangesAsync();
             
        }

        public async Task<byte[]> GetCvPictureAsync(int? id)
        {
            var CV = await _context.CVs.FindAsync(id);
            return CV.CVPicture;
        }
    }
}
