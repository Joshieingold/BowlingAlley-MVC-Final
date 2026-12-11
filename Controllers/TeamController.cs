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
            TeamViewModel tvm = new (); 
            
            //TODO: change to const
            for(int i = 0; i < 4; i++)
            {   
                PlayerViewModel currentPlayer = new();
                tpvm.Players.Add(currentPlayer);
            }
            tpvm.Team = tvm;
            return View(tpvm);
        }

        // TODO: Adds the team in the db if it meets criteria
        [HttpPost]
        public IActionResult Register(TeamPlayerViewModel tpvm)
        {
            if(!ModelState.IsValid || tpvm.Team == null || tpvm.Players == null)
            {
                return View(tpvm);
            }

            try {
            // Convert the team from tpvm to a normal team obj
            Team regTeam = new(tpvm.Team);
            // Add the team to the db (This will create the id)
            db.Add(regTeam);
            db.SaveChanges();
            // get the id for the team from the new db object ref
            int teamId = regTeam.TeamId;
            // create all normal player objs from tpvm.playerViewModels
            List<Player> newPlayers = new();

            foreach(var PlayerViewModel in tpvm.Players)
            {
                Player bowler = new(){
                PlayerName = PlayerViewModel.PlayerName,
                City = PlayerViewModel.City,
                Province = PlayerViewModel.Province,
                Email = PlayerViewModel.Email,
                Phone = PlayerViewModel.Phone,
                TeamId = regTeam.TeamId
            };
            // add all players to the db.
            newPlayers.Add(bowler);
            }
            db.AddRange(newPlayers);
            db.SaveChanges();
            TempData["Success"] = $"Successfully registered \"{regTeam.TeamName}\"!";
            return RedirectToAction("Index", "Admin");
            } catch
            {
                ModelState.AddModelError("", "Unable to register this team/players.");
                return View(tpvm);
            } 
        }
    }
}

