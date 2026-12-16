using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Authorize(Policy = "AdminOnly")]
[Route("Admin/Operations/[action]")]
public class AdminOperationsController(BowlingDbContext db) : AdminController(db)
{
    // Will update a teams payment date and change their RegistrationPaid boolean to true.
    [HttpPost]
    public IActionResult MarkPaid(int id)
    {
        try
        {
            // Find the team based on the passed in team
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                TempData["404"] = $"Could not find the Team ID: {id} to mark as paid. ";
                return NotFound();
            }

            // Cannot be marked as paid if they have less than 4 players cause they are invalid.
            List<Player> players = [.. db.Players.Where(p => p.TeamId == id)];
            if (players.Count != BusinessConstants.MAX_PLAYERS)
            {
                TempData["Failure"] = $"Team must have 4 players to be marked as paid.";
                return RedirectToAction("Index", "Admin");
            }

            // Update the values
            team.RegistrationPaid = true;
            team.PaymentDate = DateTime.Today;
            db.SaveChanges(); //NOTE: I wonder if this does as we hope

            // Handle Redirect
            TempData["Success"] = $"Team \"{team.TeamName}\" has been marked as paid.";
            return RedirectToAction("Index", "Admin");
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
    }

    // Shows a summary of statistics based on the Players and Teams in the DB
    [HttpGet]
    public IActionResult Summary()
    {
        try
        {
            List<Team> teams = [.. db.Teams];
            List<Player> players = [.. db.Players];

            // Work is handled in the SummaryViewModel
            return View(new SummaryViewModel(teams, players, null)); // Null refers to the division which is all
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
            
        }
    }

    // Shows Registration Summary grouped by division
    [HttpGet]
    public IActionResult DivisionSummary()
    {
        try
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
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
    }
}
