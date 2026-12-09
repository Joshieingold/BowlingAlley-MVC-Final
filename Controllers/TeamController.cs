using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

        // Shows a READ ONLY details for a team including players
        [HttpGet]
        public IActionResult Details(int id)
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

        // TODO: Shows a view for registering a team form
        [HttpGet]
        public IActionResult Register()
        {
            TeamPlayerViewModel tpvm = new();
            tpvm.Players.Add(new PlayerViewModel());
            return View(tpvm);
        }

        // TODO: Adds the team in the db if it meets criteria
        [HttpPost]
        public IActionResult Register(TeamPlayerViewModel tpvm, string? action)
        {
            tpvm.Players ??= [];

            if (action == "addPlayer" && tpvm.Players.Count < 4)
            {
                tpvm.Players.Add(new PlayerViewModel());
                ModelState.Clear();
                return View(tpvm);
            }

            if (!ModelState.IsValid)
            {
                return View(tpvm);
            }

            //if (action == "register") {
            //db.Add(tpvm);
            //db.SaveChanges();
            //}
            return RedirectToAction("Index", "Home");
        }
    }
}
