using Microsoft.AspNetCore.SignalR;
using ProjectDbStarter.Models;

namespace ProjectDbStarter.Models
{
 public class TeamPlayerViewModel
    {
        public TeamViewModel Team { get; set; }
        public List <PlayerViewModel> Players { get; set; }

        public TeamPlayerViewModel (TeamViewModel tpvm, List<PlayerViewModel> lpvm)
        {
            Team = tpvm;
            Players = lpvm;
        }
    }
}