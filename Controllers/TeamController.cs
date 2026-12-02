using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Models;
using SQLitePCL;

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
            // IDE0305.. Honestly I like the .toList() syntax better but okay
            List<Team> teams =
            [
                // Organize the teams by their name,
                // then filter it so its only people who have paid
                .. db.Teams.OrderBy(e => e.TeamName).Where(t => t.RegistrationPaid == true),
            ];

            return View(teams);
        }

        // TODO: Shows a READ ONLY details for a team including players
        [HttpGet]
        public IActionResult Details(int id)
        {
            return View();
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
