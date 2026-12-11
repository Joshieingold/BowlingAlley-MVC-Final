using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Models;

namespace ProjectDbStarter.Controllers
{
    [AllowAnonymous]
    public class TeamController(BowlingDbContext db) : Controller
    {
        // Shows a static page directing user of choices
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Shows a list of all teams that have been paid
        [HttpGet]
        public IActionResult Paid()
        {
            try
            {
                // Filtered By Division, then Team name for clairity
                List<Team> teams =
                [
                    .. db
                        .Teams.OrderBy(d => d.TeamDivision)
                        .ThenBy(t => t.TeamName)
                        .Where(t => t.RegistrationPaid == true),
                ];

                return View(teams);
            }
            catch (Exception e)
            {
                TempData["Failure"] = $"Encountered an unexpected error";
                return RedirectToAction("Index", "Team");
            }
        }

        // Shows a READ ONLY details for a team including players
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                Team? entry = db.Teams.FirstOrDefault(e => e.TeamId == id);
                List<Player> players = [.. db.Players.Where(p => p.TeamId == id)];

                // validation
                if (entry == null)
                {
                    TempData["404"] = $"Could not find the Team ID: {id}.";
                    return NotFound();
                }
                TeamViewModel theTeam = new(entry);
                // Players may be empty but that would be descriptive
                List<PlayerViewModel> thePlayers = [];
                foreach (Player p in players)
                {
                    PlayerViewModel pvm = new(p);
                    thePlayers.Add(pvm);
                }
                TeamPlayerViewModel tpvm = new(theTeam, thePlayers);
                return View(tpvm);
            }
            catch (Exception e)
            {
                TempData["Failure"] = $"Encountered an unexpected error";
                return RedirectToAction("Index", "Team");
            }
        }

        // Shows a view for registering a team and its players
        [HttpGet]
        public IActionResult Register()
        {
            TeamPlayerViewModel tpvm = new();
            TeamViewModel tvm = new();

            for (int i = 0; i < BusinessConstants.MAX_PLAYERS; i++)
            {
                PlayerViewModel currentPlayer = new();
                tpvm.Players.Add(currentPlayer);
            }
            tpvm.Team = tvm;
            return View(tpvm);
        }

        // Adds the team in the db if it meets criteria
        [HttpPost]
        public IActionResult Register(TeamPlayerViewModel tpvm)
        {
            if (!ModelState.IsValid || tpvm.Team == null || tpvm.Players == null)
            {
                return View(tpvm);
            }
            try
            {
                // Cannot have a team with the same team name
                string lowercaseName = tpvm.Team.TeamName.ToLower();
                bool duplicateExists = db.Teams.Any(t => t.TeamName.ToLower() == lowercaseName);
                if (duplicateExists)
                {
                    ModelState.AddModelError(
                        $"{nameof(tpvm.Team)}.{nameof(tpvm.Team.TeamName)}", // Error is associated with the Team Name input
                        $"Sorry \"{tpvm.Team.TeamName}\" is already taken."
                    );
                    return View(tpvm);
                }
                // Cannot have more than 50 teams registered!
                if (db.Teams.Count() >= BusinessConstants.MAX_TEAMS)
                {
                    TempData["Failure"] =
                        "Sorry we are not accepting any more teams at the moment.";
                    return View(tpvm);
                }
                // Convert the team from tpvm to a normal team obj
                Team regTeam = new(tpvm.Team);
                // Add the team to the db (This will create the id)
                db.Add(regTeam);
                db.SaveChanges();
                // get the id for the team from the new db object ref
                Team? dbRegTeam = db.Teams.FirstOrDefault(t => t.TeamName == tpvm.Team.TeamName);
                // Make sure we found it again
                if (dbRegTeam == null)
                {
                    return View(tpvm);
                }
                int teamId = dbRegTeam.TeamId;
                // create all normal player objs from tpvm.playerViewModels
                List<Player> newPlayers = new();
                foreach (PlayerViewModel pvm in tpvm.Players)
                {
                    Player bowler = new(pvm);
                    bowler.TeamId = regTeam.TeamId;
                    // add all players to the db.
                    newPlayers.Add(bowler);
                }
                db.Players.AddRange(newPlayers);
                db.SaveChanges();
                TempData["Success"] =
                    $"Successfully registered \"{regTeam.TeamName}\"! Contact an Admin and pay your registraion fee to be listed!";
                return RedirectToAction("Paid", "Team");
            }
            catch
            {
                ModelState.AddModelError("", "Unable to register this team/players.");
                return View(tpvm);
            }
        }
    }
}
