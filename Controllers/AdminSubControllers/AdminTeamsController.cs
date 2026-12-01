using System.Data.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProjectDbStarter.Controllers;
using ProjectDbStarter.Models;

[Route("Admin/Teams/[action]")]
[Authorize(Policy = "AdminOnly")]
// Once again this is the new way to do Dependency Injection
public class AdminTeamsController(BowlingDbContext db) : AdminController(db)
{
    // TODO: Shows The TeamEditVm
    [HttpGet]
    public IActionResult CreateTeam()
    {
        var team = new TeamViewModel();
        return View(team);
    }

    // TODO: Add The TeamEditVm as a Team Obj to Db if meets requirements
    [HttpPost]
    public IActionResult CreateTeam(TeamViewModel vm)
    {   
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        try {
            Team NewTeam = new Team(vm);
            db.Add(NewTeam);
            db.SaveChanges();
            return RedirectToPage("~/Views/Admin/Index.cshtml");
        }
        catch
        {
            ModelState.AddModelError("","Cannot create this team!");
            return View(vm);
        }
    }

    // TODO: Get the Team from id and show it in the view
    [HttpGet]
    public IActionResult EditTeam(int id)
    {
        return View();
    }

    // TODO: Update the Team from The ViewModel in the db
    [HttpPost]
    public IActionResult EditTeam(TeamViewModel vm)
    {
        return View();
    }

    // TODO: Populates the delete page with view model populated with team data
    [HttpGet]
    public IActionResult DeleteTeam(int id)
    {
        return View();
    }

    // TODO: Deletes the team in the database on confirmation
    [HttpPost, ActionName("DeleteTeam")]
    public IActionResult DeleteTeamConfirm(int id)
    {
        return View();
    }
}
