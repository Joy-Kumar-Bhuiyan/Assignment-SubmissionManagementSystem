using BackendApi.Models;
using BackendApi.Services;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, PasswordService passwordService, IConfiguration configuration)
    {
        if (await db.Users.AnyAsync()) return;

        var adminPassword = GetRequiredSeedPassword(configuration, "AdminPassword");
        var teacherPassword = GetRequiredSeedPassword(configuration, "TeacherPassword");
        var studentPassword = GetRequiredSeedPassword(configuration, "StudentPassword");

        var demoClass = new ClassEntity { Name = "Class 10", Section = "A" };
        var demoSubject = new Subject { Name = "Mathematics", Code = "MATH10" };
        db.Classes.Add(demoClass);
        db.Subjects.Add(demoSubject);

        db.Users.AddRange(
            new User
            {
                Email = "admin@school.com",
                PasswordHash = passwordService.Hash(adminPassword),
                Role = "Admin"
            },
            new User
            {
                Email = "teacher@school.com",
                PasswordHash = passwordService.Hash(teacherPassword),
                Role = "Teacher"
            },
            new User
            {
                Email = "student@school.com",
                PasswordHash = passwordService.Hash(studentPassword),
                Role = "Student",
                Class = demoClass
            }
        );

        db.TeacherAllocations.Add(new TeacherAllocation
        {
            TeacherEmail = "teacher@school.com",
            Class = demoClass,
            Subject = demoSubject
        });

        var reviewAssignment = new Assignment
        {
            Title = "Algebra practice",
            Description = "Solve two linear equations and explain your steps.",
            MaxMarks = 20,
            DueDate = DateTime.UtcNow.AddDays(30),
            Class = demoClass,
            Subject = demoSubject
        };
        db.Assignments.AddRange(reviewAssignment, new Assignment
        {
            Title = "Geometry reflection",
            Description = "Write a short explanation of area and perimeter with one example.",
            MaxMarks = 20,
            DueDate = DateTime.UtcNow.AddDays(30),
            Class = demoClass,
            Subject = demoSubject
        });
        db.Submissions.Add(new Submission
        {
            Assignment = reviewAssignment,
            StudentEmail = "student@school.com",
            AnswerText = "Example answer for the shared demonstration.",
            Status = "UnderReview"
        });

        await db.SaveChangesAsync();
    }

    private static string GetRequiredSeedPassword(IConfiguration configuration, string key)
    {
        var password = configuration[$"SeedData:{key}"];
        if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
        {
            throw new InvalidOperationException($"SeedData:{key} is required and must be at least 12 characters when demo seeding is enabled.");
        }

        return password;
    }
}
