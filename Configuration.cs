using System.Collections.Generic;
using System.Data.Entity.Migrations;

namespace UniversityManagement.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<UniversityManagement.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(UniversityManagement.Models.ApplicationDbContext context)
        {
            // Add campus seed data
            var campuses = new List<Models.UniversityCampus>
            {
                new Models.UniversityCampus { Name = "Albany Campus" },
                new Models.UniversityCampus { Name = "Wellington Campus" },
                new Models.UniversityCampus { Name = "Manawatu Campus" }
            };

            campuses.ForEach(c => context.UniversityCampuses.AddOrUpdate(p => p.Name, c));
            context.SaveChanges();

            // Add student seed data
            var students = new List<Models.Student>
            {
                new Models.Student { Name = "John Smith", Address = "123 Main Street, Auckland", CampusID = 1 },
                new Models.Student { Name = "Lisa Brown", Address = "456 Queen Street, Wellington", CampusID = 2 },
                new Models.Student { Name = "Mike Johnson", Address = "789 High Street, Palmerston North", CampusID = 3 },
                new Models.Student { Name = "Sarah Wilson", Address = "321 College Road, Auckland", CampusID = 1 },
                new Models.Student { Name = "David Lee", Address = "654 Park Avenue, Wellington", CampusID = 2 }
            };

            students.ForEach(s => context.Students.AddOrUpdate(p => p.Name, s));
            context.SaveChanges();
        }
    }
}