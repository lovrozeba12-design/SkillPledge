using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data;

public static class DbSeeder
{
    private const string FirstDemoPassword = "Student123!";
    private const string SecondDemoPassword = "Mentor123!";

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await dbContext.Database.MigrateAsync();

        if (await dbContext.Users.AnyAsync()
            || await dbContext.Skills.AnyAsync()
            || await dbContext.Projects.AnyAsync()
            || await dbContext.Pledges.AnyAsync())
        {
            return;
        }

        var projectOwner = await CreateUserAsync(userManager, "student@skillpledge.test", "Student", FirstDemoPassword);
        var volunteer = await CreateUserAsync(userManager, "mentor@skillpledge.test", "Mentor", SecondDemoPassword);

        var skillNames = new[]
        {
            "Marketing",
            "Business plan",
            "Graphic design",
            "UX design",
            "Web development",
            "Mobile development",
            "Data analysis",
            "Financial planning",
            "Legal advice",
            "Social media",
            "Photography & video",
            "Copywriting"
        };
        var skills = skillNames.Select(name => new Skill { Name = name }).ToList();
        dbContext.Skills.AddRange(skills);
        var skillsByName = skills.ToDictionary(skill => skill.Name);
        var now = DateTime.UtcNow;

        var projects = new[]
        {
            new Project
            {
                Title = "Campus Community Garden",
                Description = "Create a shared garden where environmental science students can test sustainable growing methods and make fresh produce available to local families.",
                Deadline = DateOnly.FromDateTime(now.AddDays(90)),
                Status = ProjectStatus.Open,
                CreatedAt = now.AddDays(-1),
                OwnerId = projectOwner.Id,
                SkillsNeeded = [skillsByName["Marketing"], skillsByName["Photography & video"]]
            },
            new Project
            {
                Title = "Student Wellbeing Check-in",
                Description = "A psychology and computer science collaboration to prototype a private, accessible check-in tool that helps students find campus wellbeing resources.",
                Deadline = DateOnly.FromDateTime(now.AddDays(60)),
                Status = ProjectStatus.InProgress,
                CreatedAt = now.AddDays(-2),
                OwnerId = volunteer.Id,
                SkillsNeeded = [skillsByName["UX design"], skillsByName["Web development"], skillsByName["Copywriting"]]
            },
            new Project
            {
                Title = "Local History Digital Archive",
                Description = "History students are collecting oral histories and photographs, then building a searchable archive in partnership with the town library.",
                Deadline = DateOnly.FromDateTime(now.AddDays(120)),
                Status = ProjectStatus.Open,
                CreatedAt = now.AddDays(-3),
                OwnerId = projectOwner.Id,
                SkillsNeeded = [skillsByName["Web development"], skillsByName["Legal advice"], skillsByName["Photography & video"]]
            },
            new Project
            {
                Title = "Zero-Waste Student Market",
                Description = "Business students are designing a pilot market that helps campus cafes redirect surplus food and gives students affordable meal options.",
                Deadline = DateOnly.FromDateTime(now.AddDays(75)),
                Status = ProjectStatus.Completed,
                CreatedAt = now.AddDays(-4),
                OwnerId = volunteer.Id,
                SkillsNeeded = [skillsByName["Business plan"], skillsByName["Financial planning"], skillsByName["Data analysis"]]
            }
        };
        dbContext.Projects.AddRange(projects);
        dbContext.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                UserId = volunteer.Id,
                Skill = skillsByName["Marketing"],
                Hours = 8,
                Message = "I can help plan the launch and promote the first volunteer day."
            },
            new Pledge
            {
                Project = projects[1],
                UserId = projectOwner.Id,
                Skill = skillsByName["UX design"],
                Hours = 12,
                Message = "Happy to run a student feedback session and refine the first prototype."
            });

        await dbContext.SaveChangesAsync();
    }

    private static async Task<IdentityUser> CreateUserAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string userName,
        string password)
    {
        var user = new IdentityUser
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
            throw new InvalidOperationException($"Could not create development seed user '{email}': {errors}");
        }

        return user;
    }
}
