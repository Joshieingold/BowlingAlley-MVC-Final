using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Models;

namespace ProjectDbStarter.Controllers
{
    [Authorize]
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

        // TODO: Dont let them register if that would make the teams more than 50
        // TODO: Shows a view for registering a team form
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // TODO: Adds the team in the db if it meets criteria
        [HttpPost]
        public IActionResult Register(TeamViewModel vm)
        {
            return View();
        }
    }
}
