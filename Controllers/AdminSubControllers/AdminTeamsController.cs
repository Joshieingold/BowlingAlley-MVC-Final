using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Route("Admin/Teams/[action]")]
[Authorize(Policy = "AdminOnly")]
// Once again this is the new way to do Dependency Injection
public class AdminTeamsController(BowlingDbContext db) : AdminController(db)
{
    // TODO: Shows The TeamEditVm
    [HttpGet]
    public IActionResult CreateTeam()
    {
        return View();
    }

    // TODO: Add The TeamEditVm as a Team Obj to Db if meets requirements
    [HttpPost]
    public IActionResult CreateTeam(TeamViewModel vm)
    {
        return View();
    }

    // TODO: Get the Team from id and show it in the view
    [HttpGet]
    public IActionResult EditTeam(int id)
    {
        return View();
    }

    // TODO: Update the Team from The ViewModel in the db
    [HttpPost]
    public IActionResult EditTeam(TeamViewModel vm)
    {
        return View();
    }

    // [DONE]: Populates the delete page with view model populated with team data
    [HttpGet("{id:int}")]
    public IActionResult DeleteTeam(int id)
    {
        var team = db.Teams.FirstOrDefault(t => t.TeamId == id);
        if (team == null)
        {
            return View("Error", new ErrorViewModel { RequestId = $"Team with ID {id} not found." });
        }

        return View(team);
    }

    // [DONE]: Deletes the team in the database on confirmation
    [HttpPost("{id:int}"), ActionName("DeleteTeam")]
    public IActionResult DeleteTeamConfirm(int id)
    {
        var team = db.Teams.FirstOrDefault(t => t.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        var players = db.Players.Where(p => p.TeamId == id).ToList();
        db.Players.RemoveRange(players);
        db.Teams.Remove(team);
        db.SaveChanges();

        TempData["Success"] = $"Team \"{team.TeamName}\" was deleted.";
        return RedirectToAction("Index", "Admin");
    }
}