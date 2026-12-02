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

    // New link for testing: /Admin/Teams/DeleteTeam?id=(id goes here. No brackets.)

    [HttpGet]
    public IActionResult DeleteTeam(int id)
    {
        // Replaced var with this
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        List<Player> players = db.Players.Where(p => p.TeamId == id).ToList();

        TeamViewModel vm = new TeamViewModel
        {
            TeamId = team.TeamId,
            TeamName = team.TeamName,
            TeamDivision = team.TeamDivision,
            RegistrationPaid = team.RegistrationPaid,
            PaymentDate = team.PaymentDate
        };

        return View(vm);
    }

    // No more int id. Or any of the [DONE] comments.
    // You guys would never know this, but for all of my assignments I would keep the TODOS around just so I could remember what each code snippet I finished did.
    // But if you'd rather me remove them, then I will from now on.
    [HttpPost, ActionName("DeleteTeam")]
    public IActionResult DeleteTeamConfirm(int id)
    {
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        List<Player> players = db.Players.Where(p => p.TeamId == id).ToList();
        db.Players.RemoveRange(players);
        db.Teams.Remove(team);
        db.SaveChanges();

        TempData["Success"] = $"Team {team.TeamName} was deleted.";
        return RedirectToAction("Index", "Admin");
    }
}
