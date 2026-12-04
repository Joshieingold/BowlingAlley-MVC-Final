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
        if (!teamId.HasValue)
        {
            List<Team> allTeams = db.Teams
                .OrderBy(t => t.TeamId)
                .ToList();

            List<Player> allPlayers = db.Players
                .OrderBy(p => p.PlayerId)
                .ToList();

            List<TeamViewModel> teamVms = new List<TeamViewModel>();
            Dictionary<int, List<PlayerViewModel>> playersByTeam = new Dictionary<int, List<PlayerViewModel>>();

            foreach (Team teamItem in allTeams)
            {
                TeamViewModel teamVm = new TeamViewModel(teamItem);
                teamVms.Add(teamVm);
                playersByTeam[teamItem.TeamId] = new List<PlayerViewModel>();
            }

            foreach (Player playerItem in allPlayers)
            {
                if (playersByTeam.ContainsKey(playerItem.TeamId))
                {
                    PlayerViewModel playerVm = new PlayerViewModel(playerItem);
                    playersByTeam[playerItem.TeamId].Add(playerVm);
                }
            }

            ViewBag.ShowAllTeams = true;
            ViewBag.PlayersByTeam = playersByTeam;
            return View(teamVms);
        }

        int selectedTeamId = teamId.Value;
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == selectedTeamId);
        if (team == null)
        {
            return NotFound();
        }

        List<Player> teamPlayers = db.Players
            .Where(p => p.TeamId == selectedTeamId)
            .OrderBy(p => p.PlayerId)
            .ToList();

        List<PlayerViewModel> playerVms = new List<PlayerViewModel>();
        foreach (Player player in teamPlayers)
        {
            PlayerViewModel vmItem = new PlayerViewModel(player);
            playerVms.Add(vmItem);
        }

        ViewBag.ShowAllTeams = false;
        ViewBag.TeamId = team.TeamId;
        ViewBag.TeamName = team.TeamName;

        return View(playerVms);
    }

    [HttpGet]
    public IActionResult AddPlayer(int teamId)
    {
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == teamId);
        if (team == null)
        {
            return NotFound();
        }

        PlayerViewModel vm = new PlayerViewModel
        {
            TeamId = team.TeamId
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult AddPlayer(PlayerViewModel vm)
    {
        Team? team = db.Teams.FirstOrDefault(t => t.TeamId == vm.TeamId);
        if (team == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            vm.TeamId = team.TeamId;
            return View(vm);
        }

        Player newPlayer = new Player
        {
            TeamId = team.TeamId,
            PlayerName = vm.PlayerName.Trim(),
            City = vm.City.Trim(),
            Province = "NB",
            Email = vm.Email.Trim(),
            Phone = vm.Phone.Trim()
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
}