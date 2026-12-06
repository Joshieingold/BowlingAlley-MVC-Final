using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Authorize(Policy = "AdminOnly")]
[Route("Admin/Operations/[action]")]
public class AdminOperationsController(BowlingDbContext db) : AdminController(db)
{
    [HttpPost]
    public IActionResult MarkPaid(int id)
    {
        var team = db.Teams.FirstOrDefault(t => t.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        team.RegistrationPaid = true;
        team.PaymentDate = DateTime.Today;
        db.SaveChanges();

        TempData["Success"] = $"Team \"{team.TeamName}\" has been marked as paid.";
        return RedirectToAction("Index", "Admin");
    }

    // TODO: Change a teams status to paid or not paid
    [HttpPost]
    public IActionResult UpdatePaid(int teamId)
    {
        return View();
    }

    [HttpGet]
    public IActionResult Summary()
    {
        List<Team> teams = [.. db.Teams];
        List<Player> players = [.. db.Players];

        return View(new SummaryViewModel(teams, players, null));
    }

    // Shows registration summary grouped by division
    [HttpGet]
    public IActionResult DivisionSummary()
    {
        List<Team> teams = [.. db.Teams];
        List<Player> players = [.. db.Players];
        List<SummaryViewModel> models = [];
        foreach (Division div in Enum.GetValues<Division>())
        {
            List<Team> filteredTeams = [.. teams.Where(d => d.TeamDivision == div)];
            // Get the teams Ids so we can filter by them for players
            List<int> teamIds = [.. filteredTeams.Select(t => t.TeamId)];
            List<Player> filteredPlayers = [.. players.Where(p => teamIds.Contains(p.TeamId))];
            models.Add(new SummaryViewModel(filteredTeams, filteredPlayers, div));
        }
        return View(models);
    }
}
