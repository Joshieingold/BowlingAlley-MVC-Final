namespace ProjectDbStarter.Models
{
    // Ideally used to store a team and its players
    public class TeamPlayerViewModel(TeamViewModel tvm, List<PlayerViewModel> lpvm)
    {
        public TeamViewModel Team { get; set; } = tvm;
        public List<PlayerViewModel> Players { get; set; } = lpvm;
    }
}
