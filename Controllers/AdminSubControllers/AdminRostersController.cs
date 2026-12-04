using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Authorize(Policy = "AdminOnly")]
[Route("Admin/Rosters/[action]")]
public class AdminRostersController(BowlingDbContext db) : AdminController(db)
{
    [HttpGet]
    public IActionResult ManagePlayers(int? teamId)
    {
        // Showing a Specific Team / Players
        if (teamId != null)
        {
            List<TeamPlayerViewModel> rView = ManagePlayers_GetSingleTeam(teamId);
            return View(rView);
        }

        return View(ManagePlayers_GetAllTeams());
    }

    [HttpGet]
    public IActionResult AddPlayer(int teamId)
    {
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == teamId);
        if (team == null)
        {
            return NotFound();
        }

        PlayerViewModel vm = new();
        vm.TeamId = team.TeamId;

        return View(vm);
    }

    [HttpPost]
    public IActionResult AddPlayer(PlayerViewModel vm)
    {
        // The team id for the vm should remain so this is okay
        if (!ModelState.IsValid)
            return View(vm);

        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == vm.TeamId);
        if (team == null)
        {
            return NotFound();
        }

        Player newPlayer = new Player
        {
            TeamId = team.TeamId,
            PlayerName = vm.PlayerName.Trim(),
            City = vm.City.Trim(),
            Province = "NB",
            Email = vm.Email.Trim(),
            Phone = vm.Phone.Trim(),
        };

        db.Players.Add(newPlayer);
        db.SaveChanges();
        TempData["Success"] = $"Added player \"{newPlayer.PlayerName}\" to {team.TeamName}.";
        return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId = team.TeamId });
    }

    [HttpGet]
    public IActionResult EditPlayer(int id)
    {
        Player? player = db.Players.FirstOrDefault(p => p.PlayerId == id);
        if (player == null)
        {
            return NotFound();
        }

        PlayerViewModel vm = new PlayerViewModel(player);

        return View(vm);
    }

    [HttpPost]
    public IActionResult EditPlayer(PlayerViewModel vm)
    {
        Player? player = db.Players.FirstOrDefault(p => p.PlayerId == vm.PlayerId);
        if (player == null)
        {
            return NotFound();
        }

        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == player.TeamId);
        if (team == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            vm.TeamId = player.TeamId;
            return View(vm);
        }

        player.PlayerName = vm.PlayerName.Trim();
        player.City = vm.City.Trim();
        player.Email = vm.Email.Trim();
        player.Phone = vm.Phone.Trim();
        player.TeamId = team.TeamId;

        db.SaveChanges();
        TempData["Success"] = $"Updated player \"{player.PlayerName}\".";
        return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId = player.TeamId });
    }

    [HttpPost]
    public IActionResult RemovePlayer(int id)
    {
        Player? player = db.Players.FirstOrDefault(p => p.PlayerId == id);
        if (player == null)
        {
            return NotFound();
        }

        int teamId = player.TeamId;
        string playerName = player.PlayerName;
        db.Players.Remove(player);
        db.SaveChanges();

        TempData["Success"] = $"Removed player \"{playerName}\".";
        return RedirectToAction("ManagePlayers", "AdminRosters", new { teamId = teamId });
    }

    /////////////
    // Helpers //
    /////////////

    // Will give a List of team player view models with just one item.
    private List<TeamPlayerViewModel> ManagePlayers_GetSingleTeam(int? teamId)
    {
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == teamId);
        // Team Cannot be null
        if (team == null)
            throw new FileNotFoundException();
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

    // Default to showing all Teams / Players
    private List<TeamPlayerViewModel> ManagePlayers_GetAllTeams()
    {
        List<Team> allTeams = [.. db.Teams.OrderBy(t => t.TeamId)];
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
}

