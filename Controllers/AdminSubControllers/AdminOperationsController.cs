using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Authorize(Policy = "AdminOnly")]
[Route("Admin/Operations/[action]")]
public class AdminOperationsController(BowlingDbContext db) : AdminController(db)
{
    [HttpPost]
    public IActionResult MarkPaid(int id)
    {
        var team = db.Teams.FirstOrDefault(t => t.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        team.RegistrationPaid = true;
        team.PaymentDate = DateTime.Today;
        db.SaveChanges();

        TempData["Success"] = $"Team \"{team.TeamName}\" has been marked as paid.";
        return RedirectToAction("Index", "Admin");
    }

    // TODO: Change a teams status to paid or not paid
    [HttpPost]
    public IActionResult UpdatePaid(int id)
    {
        return View();
    }

    [HttpGet]
    public IActionResult Summary()
    {
        List<Team> teams = [.. db.Teams.ToList()];
        int totalTeams = teams.Count;
        int paidTeams = teams.Count(t => t.RegistrationPaid);
        int unpaidTeams = totalTeams - paidTeams;

        DateTime? mostRecentPaymentDate = teams
            .Where(t => t.RegistrationPaid && t.PaymentDate.HasValue)
            .OrderByDescending(t => t.PaymentDate)
            .Select(t => t.PaymentDate)
            .FirstOrDefault();

        SummaryViewModel vm = new()
        {
            TotalTeams = totalTeams,
            PaidTeams = paidTeams,
            UnpaidTeams = unpaidTeams,
            MostRecentPaymentDate = mostRecentPaymentDate,
        };

        return View(vm);
    }

    // TODO: Shows registration summary grouped by division
    [HttpGet]
    public IActionResult DivisionSummary()
    {
        return View();
    }
}
