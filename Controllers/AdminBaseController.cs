using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Models;

namespace ProjectDbStarter.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    [Route("Admin")]
    public class AdminController(BowlingDbContext db) : Controller
    {
        //NOTE: THIS IS SOME MAGIC I MAY REGRET TRYING TO PULL LATER
        // Lists teams with filters by divison, paid/unpaid
        [HttpGet("")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Index(string? division, bool? paid)
        {
            try
            {
                List<Team> teams = [.. db.Teams.OrderBy(e => e.TeamName)];
                // If division is provided filter by it.
                if (!string.IsNullOrEmpty(division))
                {
                    if (Enum.TryParse(division, out Division expectedDivision))
                    {
                        // Fancy I know
                        List<Team> filteredTeams =
                        [
                            .. teams.Where(t => t.TeamDivision == expectedDivision),
                        ];
                        teams = filteredTeams;
                    }
                    else
                    {
                        // They would have given invalid data
                        return BadRequest(); // NOTE: LOOK BACK AT IT, SHE NEVER DO THIS BEFORE BUT SHE GOOD AT IT
                    }
                }
                // If they care about the paid then filter by it
                if (paid != null)
                {
                    List<Team> filteredTeams =
                    [
                        .. teams.Where(t => t.RegistrationPaid == paid.Value),
                    ];
                    teams = filteredTeams;
                }
                return View(teams.OrderBy(t => t.TeamDivision));
            }
            catch (System.Exception)
            {
                TempData["Failure"] = $"Encountered an unexpected error";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
