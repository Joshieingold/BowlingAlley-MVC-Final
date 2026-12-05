namespace ProjectDbStarter.Models
{
    public class TeamPlayerViewModel
    {   //added default values so I could use a default contructor.
        public TeamViewModel Team { get; set; } = new TeamViewModel();
        public List<PlayerViewModel> Players { get; set; } = new List<PlayerViewModel>();

        public TeamPlayerViewModel()
        {}

        public TeamPlayerViewModel(TeamViewModel tvm, List<PlayerViewModel> lpvm)
        {
            Team = tvm;
            Players = lpvm;
        }
    }
}
