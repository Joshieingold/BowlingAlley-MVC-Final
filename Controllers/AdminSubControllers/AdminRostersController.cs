using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Authorize(Policy = "AdminOnly")]
[Route("Admin/Rosters/[action]")]
public class AdminRostersController(BowlingDbContext db) : AdminController(db)
{
    // Displays the view for Managing players and can be narrowed down to a single ID.
    [HttpGet]
    public IActionResult ManagePlayers(int? teamId)
    {
        // Showing a Specific Team / Players
        if (teamId != null)
        {
            List<TeamPlayerViewModel> rView = ManagePlayers_GetSingleTeam(teamId);
            return View(rView);
        }
        // Shows all teams and all player
        return View(ManagePlayers_GetAllTeams());
    }

    // Admin can create and add a player to a team.
    [HttpGet]
    public IActionResult AddPlayer(int teamId)
    {
        // Get the team they are associated with
        try
        {
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == teamId);
            if (team == null)
            {
                TempData["404"] = $"Could not find the Team ID: {teamId} to Add player to.";
                return NotFound();
            }
            List<Player> players = [.. db.Players.Where(p => p.TeamId == teamId)];
            if (players.Count > BusinessConstants.MAX_PLAYERS)
            {
                TempData["Failure"] =
                    $"Cannot add more than {BusinessConstants.MAX_PLAYERS} players to \"{team.TeamName}\".";
                return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId });
            }
            PlayerViewModel vm = new();
            vm.TeamId = team.TeamId; // Associate the team member with the Team Id.
            return View(vm);
        }
        catch (Exception)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId });
        }
    }

    // Handles adding a player to a team.
    [HttpPost]
    public IActionResult AddPlayer(PlayerViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == vm.TeamId);
            if (team == null)
            {
                TempData["404"] = $"Could not find the Team ID: {vm.TeamId} to Add player to.";
                return NotFound();
            }
            // Should not get hit
            List<Player> players = [.. db.Players.Where(p => p.TeamId == vm.TeamId)];
            if (players.Count >= BusinessConstants.MAX_PLAYERS)
            {
                TempData["Failure"] =
                    $"Cannot add more than {BusinessConstants.MAX_PLAYERS} players to \"{team.TeamName}\".";
                return RedirectToAction("ManagePlayers", "AdminRosters", new { vm.TeamId });
            }

            Player newPlayer = new(vm);
            db.Players.Add(newPlayer);
            db.SaveChanges();

            TempData["Success"] =
                $"Added player \"{newPlayer.PlayerName}\" to \"{team.TeamName}\".";
            return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId = vm.TeamId });
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("ManagePlayers", "AdminRosters");
        }
    }

    // Gets a player by Id and generates a model for the admin to edit.
    [HttpGet]
    public IActionResult EditPlayer(int id)
    {
        //BUG: This somehow removes the HasPaid boolean.
        try
        {
            Player? player = db.Players.FirstOrDefault(p => p.PlayerId == id);
            if (player == null)
            {
                TempData["404"] = $"Could not find the Player ID: {id} to Edit.";
                return NotFound();
            }

            PlayerViewModel vm = new(player);
            return View(vm);
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("ManagePlayers", "AdminRosters");
        }
    }

    // Updates the DB with the updated user model
    [HttpPost]
    public IActionResult EditPlayer(PlayerViewModel vm)
    {
        // Validation //
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        try
        {
            Player? player = db.Players.FirstOrDefault(p => p.PlayerId == vm.PlayerId);
            if (player == null)
            {
                TempData["404"] = $"Could not find the Player ID: {vm.PlayerId} to Update.";
                return NotFound();
            }

            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == player.TeamId);
            if (team == null)
            {
                TempData["404"] = $"Could not find the Team ID: {vm.TeamId} to Update.";
                return NotFound();
            }
            // End Validation //

            // Update the values for the player.
            player.PlayerName = vm.PlayerName.Trim();
            player.City = vm.City.Trim();
            player.Email = vm.Email.Trim();
            player.Phone = vm.Phone.Trim();
            player.TeamId = team.TeamId;

            db.SaveChanges();
            TempData["Success"] = $"Updated player \"{player.PlayerName}\".";
            return RedirectToAction(
                "ManagePlayers",
                "AdminRosters",
                new { teamId = player.TeamId }
            );
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("ManagePlayers", "AdminRosters");
        }
    }

    // Shows the confirmation page before deleting a player
    [HttpGet]
    public IActionResult DeletePlayer(int id)
    {
        Player? player = db.Players.FirstOrDefault(p => p.PlayerId == id);
        if (player == null)
        {
            TempData["404"] = $"Could not find the Player ID: {id} to Remove.";
            return NotFound();
        }
        PlayerViewModel vm = new(player);
        return View(vm);
    }

    // Deletes a player by Id
    [HttpPost]
    [ActionName("DeletePlayer")]
    public IActionResult DeletePlayerConfirmed(int id)
    {
        try
        {
            // find the player to delete
            Player? player = db.Players.FirstOrDefault(p => p.PlayerId == id);
            if (player == null)
            {
                TempData["404"] = $"Could not find the Player ID: {id} to Remove.";
                return NotFound();
            }
            // Get the team so we can display the name
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == player.TeamId);
            if (team == null)
            {
                TempData["404"] =
                    $"Could not find the Team ID: {player.TeamId} associated with removed player.";
                return NotFound();
            }

            // storing data that will be passed to the user / website after deleted.
            int teamId = player.TeamId;
            string playerName = player.PlayerName;

            // Remove the player
            db.Players.Remove(player);
            db.SaveChanges();

            TempData["Success"] = $"Removed player \"{playerName}\" from \"{team.TeamName}\".";
            return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId = teamId });
        }
        catch (Exception e)
        {
            TempData["Failure"] = $"Encountered an unexpected error";
            return RedirectToAction("ManagePlayers", "AdminRosters");
        }
    }

    /////////////
    // Helpers //
    /////////////

    // Will give a List of team player view models with just one item.
    private List<TeamPlayerViewModel> ManagePlayers_GetSingleTeam(int? teamId)
    {
        try
        {
            Team? team = db.Teams.FirstOrDefault(t => t.TeamId == teamId);
            // Team Cannot be null
            if (team == null)
                throw new FileNotFoundException(); //NOTE: This should probably be handled better
            List<Player> teamPlayers =
            [
                .. db.Players.Where(p => p.TeamId == teamId).OrderBy(p => p.PlayerName),
            ];

            // Create the view Models
            List<PlayerViewModel> playerVms = [];
            foreach (Player player in teamPlayers)
            {
                PlayerViewModel pViewModel = new(player);
                playerVms.Add(pViewModel);
            }
            TeamViewModel tViewModel = new(team);

            // Return the final object with just one item in it;
            List<TeamPlayerViewModel> tpViewModel = [];
            TeamPlayerViewModel tpvm = new(tViewModel, playerVms);
            tpViewModel.Add(tpvm);
            return tpViewModel;
        }
        catch (Exception e)
        {
            throw e;
        }
    }

    // Default to showing all Teams / Players
    private List<TeamPlayerViewModel> ManagePlayers_GetAllTeams()
    {
        try
        {
            List<Team> allTeams =
            [
                .. db.Teams.OrderBy(t => t.TeamDivision).ThenBy(d => d.TeamName),
            ];
            List<Player> allPlayers = [.. db.Players.OrderBy(p => p.PlayerId)];
            List<TeamPlayerViewModel> finalModel = [];

            foreach (Team t in allTeams)
            {
                // We just get the player for each team
                List<Player> currentTeamsPlayers =
                [
                    .. db.Players.Where(p => p.TeamId == t.TeamId).OrderBy(p => p.PlayerName),
                ];
                // Get everything as models.
                TeamViewModel teamModel = new(t);
                List<PlayerViewModel> playerViewModels = [];
                foreach (Player p in currentTeamsPlayers)
                {
                    playerViewModels.Add(new(p));
                }
                // Add to the return list
                TeamPlayerViewModel currentModel = new(teamModel, playerViewModels);
                finalModel.Add(currentModel);
            }
            return finalModel;
        }
        catch (Exception e)
        {
            throw e;
        }
    }
}