using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Route("Admin/Teams/[action]")]
[Authorize(Policy = "AdminOnly")]
public class AdminTeamsController(BowlingDbContext db) : AdminController(db)
{
    [HttpGet]
    public IActionResult CreateTeam()
    {
        try
        {
            // Verify that you cant have more than 50 teams.
            List<Team> teams = [.. db.Teams];
            if (teams.Count >= BusinessConstants.MAX_TEAMS)
            {
                TempData["Failure"] =
                    $"There cannot be more than {BusinessConstants.MAX_TEAMS} Teams registered.";
                return RedirectToAction("Index", "Admin");
            }
            return View(new TeamViewModel());
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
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
            // Verify Team name does not exist
            if (DuplicateTeamNameExists(vm.TeamName ?? ""))
            {
                ModelState.AddModelError(
                    nameof(vm.TeamName), // Error is associated with the Team Name input
                    $"A team named \"{vm.TeamName}\" already exists."
                );

                return View(vm);
            }
            // Verify that you cant have more than 50 teams.
            List<Team> teams = [.. db.Teams];
            if (teams.Count >= BusinessConstants.MAX_TEAMS)
            {
                TempData["Failure"] =
                    $"There cannot be more than {BusinessConstants.MAX_TEAMS} Teams registered.";
                return RedirectToAction("Index", "Admin");
            }
            try
            {
                Team newTeam = new(vm);
                db.Teams.Add(newTeam);
                db.SaveChanges();
                TempData["Success"] = $"Successfully created new Team: \"{newTeam.TeamName}\".";
                return RedirectToAction("Index", "Admin");
            }
            catch
            {
                ModelState.AddModelError("", "Cannot create this team!");
                return View(vm);
            }
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
    }

    // Get the Team from id and show it in the view
    [HttpGet]
    public IActionResult EditTeam(int id)
    {
        try
        {
            Team? foundTeam = db.Teams.FirstOrDefault(t => t.TeamId == id);
            // Shouldnt be null
            if (foundTeam == null)
            {
                TempData["404"] = $"Team with ID: {id} Does not exist.";
                return NotFound();
            }
            TeamViewModel tvo = new(foundTeam);
            return View(tvo);
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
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
            // Make sure they cannot name a team the same thing
            string lowercaseName = vm.TeamName?.ToLower() ?? "";
            bool duplicateExists = db.Teams.Any(t => t.TeamName.ToLower() == lowercaseName);
            if (DuplicateTeamNameExists(vm.TeamName ?? ""))
            {
                ModelState.AddModelError(
                    nameof(vm.TeamName), // Error is associated with the Team Name input
                    $"A team named \"{vm.TeamName}\" already exists."
                );

                return View(vm);
            }
            Team t = new(vm);
            db.Teams.Update(t);
            db.SaveChanges();
            TempData["Success"] = $"Sucesfully updated Team: \"{t.TeamName}\".";
            return RedirectToAction("Index", "Admin");
        }
        catch (Exception ex)
        {
            //TODO: QA-004 Ensure Used
            ModelState.AddModelError("", "Cannot create this team!");
            return EditTeam(vm);
        }
    }

    [HttpGet]
    public IActionResult DeleteTeam(int id)
    {
        try
        {
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                TempData["404"] = $"Could not find the Team ID: {id} to Delete.";
                return NotFound();
            }
            List<Player> players = [.. db.Players.Where(p => p.TeamId == id)];

            TeamViewModel tvm = new(team);
            List<PlayerViewModel> pvm = [];
            foreach (Player p in players)
            {
                pvm.Add(new(p));
            }
            TeamPlayerViewModel tpvm = new(tvm, pvm);

            return View(tpvm);
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
    }

    [HttpPost, ActionName("DeleteTeam")]
    public IActionResult DeleteTeamConfirm(int id)
    {
        try
        {
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                TempData["404"] = $"Could not find the Team ID: {id} to Delete.";
                return NotFound();
            }

            List<Player> players = [.. db.Players.Where(p => p.TeamId == id)];
            db.Players.RemoveRange(players);
            db.Teams.Remove(team);
            db.SaveChanges();

            TempData["Success"] = $"Team: {team.TeamName} was deleted.";
            return RedirectToAction("Index", "Admin");
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("Index", "Admin");
        }
    }

    private bool DuplicateTeamNameExists(string? newTeamName)
    {
        // Not technically duplicate but shouldnt happen
        if (newTeamName == null)
        {
            return true;
        }
        string lowercaseName = newTeamName;
        return db.Teams.Any(t => t.TeamName.ToLower() == lowercaseName);
    }
}
