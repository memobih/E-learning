using E_Learning.Domain.Entities;
using E_Learning.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace E_Learning.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        if (!context.Courses.Any())
        {
            var courses = new List<Course>
            {
                new Course
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                    Title = "C# for Beginners",
                    Description = "Learn the basics of C#.",
                    DurationHours = 20,
                    RequiresApproval = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Course
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                    Title = "Advanced Clean Architecture",
                    Description = "Learn enterprise architecture in .NET.",
                    DurationHours = 40,
                    RequiresApproval = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Courses.AddRange(courses);
        }

        if (!context.Learners.Any())
        {
            var learners = new List<Learner>
            {
                new Learner
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000010"),
                    FullName = "Ahmed Ali",
                    Email = "ahmed.ali@example.com",
                    NationalId = "1234567890",
                    Department = "Software Engineering",
                    CreatedAt = DateTime.UtcNow
                },
                new Learner
                {
                    Id = Guid.Parse("00000000-0000-0000-0000-000000000011"),
                    FullName = "Mona Hassan",
                    Email = "mona.hassan@example.com",
                    NationalId = "0987654321",
                    Department = "Information Technology",
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Learners.AddRange(learners);
        }

        await context.SaveChangesAsync();
    }
}
