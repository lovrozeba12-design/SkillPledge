using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;

namespace SkillPledge.Controllers;

public class ProjectsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.SkillsNeeded)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .Include(project => project.Pledges)
                .ThenInclude(pledge => pledge.User)
            .Include(project => project.Pledges)
                .ThenInclude(pledge => pledge.Skill)
            .FirstOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }
}
