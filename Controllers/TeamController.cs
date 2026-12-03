using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Models;

namespace ProjectDbStarter.Controllers
{
    [Authorize]
    public class TeamController(BowlingDbContext db) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            // Order for predictable display
            var teams = db.Teams.OrderBy(e => e.TeamName).ToList();
            return View(teams);
        }

        [HttpGet]
        public IActionResult Paid()
        {
            List<Team> teams =
            [
                .. db
                    .Teams.OrderBy(d => d.TeamDivision)
                    .ThenBy(t => t.TeamName)
                    .Where(t => t.RegistrationPaid == true),
            ];

            return View(teams);
        }

        // Shows a READ ONLY details for a team including players
        [HttpGet]
        public IActionResult Details(int id)
        {
            Team? entry = db.Teams.FirstOrDefault(e => e.TeamId == id);
            List<Player> players = [.. db.Players.Where(p => p.TeamId == id)];

            if (entry == null)
            {
                return NotFound();
            }
            // dont need to check if players is empty
            // because that would be an admin error and shouldnt happen.
            TeamViewModel theTeam = new(entry);
            List<PlayerViewModel> thePlayers = [];
            foreach (Player p in players)
            {
                PlayerViewModel pvm = new(p);
                thePlayers.Add(pvm);
            }
            TeamPlayerViewModel tpvm = new(theTeam, thePlayers);

            return View(tpvm);
        }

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
