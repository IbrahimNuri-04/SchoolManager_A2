using Microsoft.EntityFrameworkCore;
using SchoolManager.Models;

namespace SchoolManager.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new SchoolManagerContext(
                serviceProvider.GetRequiredService<DbContextOptions<SchoolManagerContext>>());

            if (context.Student.Any() || context.Course.Any())
            {
                return;
            }

            var students = new Student[]
            {
                new Student { Name = "Alice Johnson", Gender = "Female", DateOfBirth = new DateTime(2000, 1, 1), Email = "alice@example.com", PhoneNumber = "123-456-7890" },
                new Student { Name = "Ibrahim Nuri", Gender = "Male", DateOfBirth = new DateTime(2004, 2, 1), Email = "Ibrahim@example.com", PhoneNumber = "234-567-8901" },
                new Student { Name = "Sharef Braini", Gender = "Male", DateOfBirth = new DateTime(2004, 5, 22), Email = "Sharef@example.com", PhoneNumber = "345-678-9012" },
                new Student { Name = "Diana Prince", Gender = "Female", DateOfBirth = new DateTime(1998, 4, 4), Email = "diana@example.com", PhoneNumber = "456-789-0123" },
                new Student { Name = "Ahmed Abdulsalam", Gender = "Male", DateOfBirth = new DateTime(2004, 2, 14), Email = "evan@example.com", PhoneNumber = "567-890-1234" },
                new Student { Name = "Fiona Green", Gender = "Female", DateOfBirth = new DateTime(1997, 6, 6), Email = "fiona@example.com", PhoneNumber = "678-901-2345" },
                new Student { Name = "George Black", Gender = "Male", DateOfBirth = new DateTime(1996, 7, 7), Email = "george@example.com", PhoneNumber = "789-012-3456" },
            };
            context.Student.AddRange(students);
            context.SaveChanges();

            var courses = new Courses[]
            {
            new Courses { Title = "Advanced Web Programming", Description = "Learn to build modern, scalable full-stack", Credits = 3, DateCreated = DateTime.Now },
            new Courses { Title = "Software Design", Description = "Study software architecture, design patterns", Credits = 3, DateCreated = DateTime.Now },
            new Courses { Title = "Programming Languages", Description = "Explore different programming paradigms, syntax", Credits = 3, DateCreated = DateTime.Now },
            new Courses { Title = "Research Methods", Description = "Introduction to scientific research methodologies", Credits = 3, DateCreated = DateTime.Now },
            new Courses { Title = "Computer Science", Description = "Foundational concepts of algorithms, data structures", Credits = 3, DateCreated = DateTime.Now },
            new Courses { Title = "Information Systems", Description = "Understand the integration of information technology", Credits = 3, DateCreated = DateTime.Now },
            };
            context.Course.AddRange(courses);
            context.SaveChanges();
        }
    }
}