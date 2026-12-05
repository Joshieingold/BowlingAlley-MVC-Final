namespace ProjectDbStarter.Models
{
    public class TeamPlayerViewModel
    { //added default values so I could use a default contructor.
        public TeamViewModel Team { get; set; } = new();
        public List<PlayerViewModel> Players { get; set; } = [];

        public TeamPlayerViewModel() { }

        public TeamPlayerViewModel(TeamViewModel tvm, List<PlayerViewModel> lpvm)
        {
            Team = tvm;
            Players = lpvm;
        }
    }
}
