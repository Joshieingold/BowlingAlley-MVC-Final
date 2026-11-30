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

        //Admin authorization
        [HttpGet("")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Index(string? division, bool? paid)
        {
            IQueryable<Team> query = db.Teams;

            Division? selectedDivision = null;
            if (!string.IsNullOrWhiteSpace(division))
            {
                if (Enum.TryParse<Division>(division, ignoreCase: true, out var parsedDivision))
                {
                    selectedDivision = parsedDivision;
                    query = query.Where(t => t.TeamDivision == parsedDivision);
                }
                else
                {
                    query = query.Where(_ => false);
                }
            }
            if (paid.HasValue)
            {
                query = query.Where(t => t.RegistrationPaid == paid.Value);
            }
            // Call upon AdminIndexViewModel
            var vm = new AdminIndexViewModel
            {
                Teams = query.OrderBy(t => t.TeamName).ToList(),
                SelectedDivision = selectedDivision,
                Paid = paid,
                Divisions = Enum.GetValues<Division>().ToList()
            };

            return View("~/Views/Admin/Index.cshtml", vm);
        }
    }
}