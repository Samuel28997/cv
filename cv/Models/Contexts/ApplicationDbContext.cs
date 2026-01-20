using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
namespace cv.Models
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<CV> CVs { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<UserProject> UserProjects { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ProfileView> ProfileViews { get; set; }
         
        public DbSet<UserVisitsCV> UserVisitsCV {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            // Suppress PendingModelChangesWarning
            optionsBuilder.ConfigureWarnings(warnings => warnings
                .Ignore(RelationalEventId.PendingModelChangesWarning));
       
            if (!optionsBuilder.IsConfigured)
            {
                var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json");
                var configuration = builder.Build();
                optionsBuilder.UseLazyLoadingProxies().UseSqlServer(configuration.GetConnectionString("Classes"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CV>().HasData(
                new CV
                {
                    CVId = 1,
                    Summary = "Driven utvecklare med fokus på frontend.",
                    Skills = "HTML, CSS, JavaScript",
                    Experience = "Frontend-utvecklare på Google (2019-2023)",
                    Education = "Kandidatexamen i datavetenskap, Stockholm Universitet, 2018",
                },
				new CV
				{
                    CVId = 2,
					Summary = "Jag är en mjukvaruutvecklare med 5 års erfarenhet.",
					Skills = "C#, SQL, ASP.NET Core, JavaScript",
					Experience = "Arbetat på Samsung som utvecklare mellan 2018–2024.",
					Education = "Kandidatexamen i systemvetenskap, Örebro Universitet, 2017.",
                }
            );

            var passwordHasher = new PasswordHasher<User>();

            modelBuilder.Entity<User>().HasData(

                new User
                {
                    Id = 1,
                    FirstName = "Sven",
                    LastName = "Svensson",
                    Address = "Kungsgatan 13",
                    Email = "sven.svensson@gmail.com",
                    UserName = "sven.svensson@gmail.com",
                    PasswordHash = passwordHasher.HashPassword(null, "password1"),
                    IsPrivate = true,
                    Deactivated = false,
                    CVId = 1
                },
				new User
				{
                    Id = 2,
					FirstName = "Isak",
					LastName = "Isaksson",
					Address = "Drottinggatan 41",
                    Email = "isak.isaksson32@hotmail.com",
                    UserName = "isak.isaksson32@hotmail.com",
                    PasswordHash = passwordHasher.HashPassword(null, "password2"),
                    IsPrivate = false,
                    Deactivated = false,
					CVId = 2
				}
			);

            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    ProjectId = 1,
                    Title = "CV-hanterare",
                    Description = "Bygg en applikation för att skapa och hantera CV:n.",
                    CreatorId = 1
                },
                new Project
                {
                    ProjectId = 2,
                    Title = "E-handelsplattform",
                    Description = "Utveckling av en responsiv e-handelsplattform för små företag.",
                    CreatorId = 2
                }
            );

			modelBuilder.Entity<UserProject>(entity =>
			{
				entity.HasKey(up => new { up.UserId, up.ProjectId }); // Composite primary key

				entity.HasOne(up => up.User)
					.WithMany(u => u.UserProjects)
					.HasForeignKey(up => up.UserId)
					.OnDelete(DeleteBehavior.Restrict);

				entity.HasOne(up => up.Project)
					.WithMany(p => p.UserProjects)
					.HasForeignKey(up => up.ProjectId)
					.OnDelete(DeleteBehavior.Restrict);

                entity.HasData
                (
                    new UserProject
                    {
                        UserId = 1,
                        ProjectId = 2
                    },
                    new UserProject
                    {
                        UserId= 2,
                        ProjectId = 1
                    },
                    new UserProject
                    {
                        UserId = 2,
                        ProjectId = 2
                    },
                    new UserProject
                    {
                        UserId = 1,
                        ProjectId = 1
                    }
                );
			});

            modelBuilder.Entity<UserVisitsCV>(entity =>
            {
                // Composite primary key
                entity.HasKey(uv => new { uv.UserId, uv.CVId });

                // Foreign key relationship to User
                entity.HasOne(uv => uv.User)
                    .WithMany(u => u.UserVisitsCVs) // Collection navigation property on User
                    .HasForeignKey(uv => uv.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Foreign key relationship to CV
                entity.HasOne(uv => uv.CV)
                    .WithMany(c => c.UserVisitsCVs) // Collection navigation property on CV
                    .HasForeignKey(uv => uv.CVId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict); // Ingen kaskad radering

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Recipient)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict); // Ingen kaskad radering

            modelBuilder.Entity<ProfileView>()
                .HasOne(pv => pv.Viewer)
                .WithMany()
                .HasForeignKey(pv => pv.ViewerId);

            modelBuilder.Entity<ProfileView>()
                .HasOne(pv => pv.ViewedUser)
                .WithMany()
                .HasForeignKey(pv => pv.ViewedUserId);
        }
    }
    
    
}
