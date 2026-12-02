using System.Data.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Route("Admin/Teams/[action]")]
[Authorize(Policy = "AdminOnly")]
// Once again this is the new way to do Dependency Injection
public class AdminTeamsController(BowlingDbContext db) : AdminController(db)
{
    [HttpGet]
    public IActionResult CreateTeam()
    {
        // Simple life :)
        return View(new TeamViewModel());
    }

    [HttpPost]
    public IActionResult CreateTeam(TeamViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        try
        {
            Team NewTeam = new Team(vm);
            db.Add(NewTeam);
            db.SaveChanges();
            return RedirectToAction("Index", "Team");
        }
        catch
        {
            ModelState.AddModelError("", "Cannot create this team!");
            return View(vm);
        }
    }

    // Get the Team from id and show it in the view
    [HttpGet]
    public IActionResult EditTeam(int id)
    {
        Team? foundTeam = db.Teams.FirstOrDefault(t => t.TeamId == id);
        // Shouldnt be null
        if (foundTeam == null)
        {
            return NotFound($"Team with ID: {id} Not Found");
        }
        TeamViewModel tvo = new(foundTeam);
        return View(tvo);
    }

    // Update the Team from The ViewModel in the db
    [HttpPost]
    public IActionResult EditTeam(TeamViewModel vm)
    {
        // Needs to be valid to submit
        if (!ModelState.IsValid)
        {
            return EditTeam(vm.TeamId);
        }
        try
        {
            Team t = new Team(vm);
            db.Teams.Update(t);
            db.SaveChanges();
            return View();
        }
        catch (Exception ex)
        {
            return View();
        }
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
