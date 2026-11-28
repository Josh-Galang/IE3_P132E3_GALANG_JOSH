using Microsoft.EntityFrameworkCore;

namespace IE3_P1.Data
{
    // Adds starter courses and subjects (only when those tables are empty) so the
    // Enrolment page's dropdown and multi-select have something to show.
    public static class DbSeeder
    {
        public static void Seed(SqliteDbContext db)
        {
            if (!db.Courses.Any())
            {
                db.Courses.AddRange(
                    new Course { Code = "BSIT",  Title = "Bachelor of Science in Information Technology", Subject = "Information Technology", Credits = 4.0m },
                    new Course { Code = "BSCS",  Title = "Bachelor of Science in Computer Science",       Subject = "Computer Science",       Credits = 4.0m },
                    new Course { Code = "BSIE",  Title = "Bachelor of Science in Industrial Engineering", Subject = "Engineering",            Credits = 5.0m },
                    new Course { Code = "BSBA",  Title = "Bachelor of Science in Business Administration", Subject = "Business",              Credits = 3.0m },
                    new Course { Code = "BSN",   Title = "Bachelor of Science in Nursing",                Subject = "Health Sciences",        Credits = 6.0m }
                );
            }

            if (!db.Subjects.Any())
            {
                db.Subjects.AddRange(
                    new Subject { Code = "MATH101", Name = "College Algebra",               Description = "Equations, functions and graphs." },
                    new Subject { Code = "PROG101", Name = "Introduction to Programming",   Description = "Programming fundamentals and problem solving." },
                    new Subject { Code = "DB101",   Name = "Database Systems",              Description = "Relational modelling and SQL." },
                    new Subject { Code = "ENG101",  Name = "Technical Communication",       Description = "Reading, writing and presenting." },
                    new Subject { Code = "NET101",  Name = "Computer Networks",             Description = "Network models, protocols and security basics." },
                    new Subject { Code = "WEB101",  Name = "Web Development",               Description = "HTML, CSS, JavaScript and REST APIs." }
                );
            }

            db.SaveChanges();
        }
    }
}
