using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Authorize(Policy = "AdminOnly")]
[Route("Admin/Operations/[action]")]
public class AdminOperationsController(BowlingDbContext db) : AdminController(db)
{
    // [DONE]: Mark a team as paid and record the payment date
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

    // TODO: Shows overall registration summary
    [HttpGet]
    public IActionResult Summary()
    {
        return View();
    }

    // TODO: Shows registration summary grouped by division
    [HttpGet]
    public IActionResult DivisionSummary()
    {
        return View();
    }
}
