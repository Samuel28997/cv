using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;

namespace cv.Models
{
	public class ProjectService
	{

        public readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task Create(Project project)
        {

            {
                _context.Add(project);
                _context.SaveChanges();

                int projectId = project.ProjectId;

                var userProject = new UserProject();
                {
                    userProject.UserId = project.CreatorId;
                    userProject.ProjectId = projectId;
                }

                _context.UserProjects.Add(userProject);
                _context.SaveChanges();

            }
        }

        [HttpGet]
        public Project GetProject(int id)
        {
            return _context.Projects.Find(id);
        }
    
        [HttpPost]
        public async Task SaveEdit(int id, Project project)
        {
            var existingProject = GetProject(id);

            existingProject.Title = project.Title;
            existingProject.Description = project.Description;

            await _context.SaveChangesAsync();
        }

        public Project? GetLastProject(int userId)
        {
            //hämtar sista userProject som usern inte har gått med i redan
            var userProject = _context.UserProjects
                .Where(up => !_context.UserProjects.Any(u => u.UserId == userId && u.ProjectId == up.ProjectId))
                .OrderBy(up => up.ProjectId)
                .LastOrDefault();

            if (userProject == null)
            {
                return null;
            }

            return _context.Projects.FirstOrDefault(p => p.ProjectId == userProject.ProjectId);
        }

        public Project? GetLastProject()
        {
            //hämtar sista userProject som usern inte har gått med i redan
            var userProject = _context.UserProjects
                .OrderBy(up => up.ProjectId)
                .LastOrDefault();

            if (userProject == null)
            {
                return null;
            }

            return _context.Projects.FirstOrDefault(p => p.ProjectId == userProject.ProjectId);
        }


        //Hämtar alla projekt
        public List<Project> GetList()
        {
            var projects = _context.Projects
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User)
                .ToList();

            foreach (var project in projects)
            {
                project.UserProjects = project.UserProjects
                    .Where(up => !up.User.IsPrivate).ToList();
            }
            return projects; 
        }

        [HttpGet]
        public Project GetDetails(int id, bool isLoggedIn)
        {
            var project = _context.Projects.Include(p => p.UserProjects).ThenInclude(up => up.User).FirstOrDefault(p => p.ProjectId == id);

            if (project != null)
            {
                if (isLoggedIn) 
                {
                    project.UserProjects = project.UserProjects.Where(up => !up.User.Deactivated).ToList();
                }
                else
                {
                    project.UserProjects = project.UserProjects.Where(up => !up.User.IsPrivate && !up.User.Deactivated).ToList();
                }
            }

            return project;
        }

        public void AddUserToProject(int userId, int projectId)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                throw new Exception("Användaren hittades inte.");
            }

            if (user.Deactivated)
            {
                throw new Exception("Du kan inte gå med i projektet eftersom ditt konto är deaktiverat.");
            }

            var project = _context.Projects.Include(p => p.UserProjects)
                .FirstOrDefault(p => p.ProjectId == projectId)
                ?? throw new Exception("Projektet hittades inte.");

            if (project.UserProjects.Any(up => up.UserId == userId))
                throw new Exception("Användaren är redan medlem i projektet.");

            project.UserProjects.Add(new UserProject
            {
                UserId = userId,
                ProjectId = projectId
            });

            _context.SaveChanges();
        }


        public void RemoveUserFromProject(int userId, int projectId)
        {
            var project = _context.Projects.Include(p => p.UserProjects)
                .FirstOrDefault(p => p.ProjectId == projectId)
                ?? throw new InvalidOperationException("Projektet hittades inte.");

            var userProject = project.UserProjects.FirstOrDefault(up => up.UserId == userId)
                ?? throw new InvalidOperationException("Användaren är inte medlem i projektet.");

            _context.UserProjects.Remove(userProject);
            _context.SaveChanges();
        }

        public void RemoveUserFromAllProjects(int userId)
        {
            var userProjects = _context.UserProjects.Where(up => up.UserId == userId).ToList();

            if (userProjects.Any())
            {
                _context.UserProjects.RemoveRange(userProjects);
                _context.SaveChanges();
            }
        }

    }
}
