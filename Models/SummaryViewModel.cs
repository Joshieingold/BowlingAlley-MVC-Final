namespace ProjectDbStarter.Models
{
    // Class will generate all the values needed and have them accessable.
    public class SummaryViewModel
    {
        // This should probably be stored in a const to be changed later easily
        private const double REGISTRATION_FEE = 200;

        public int TotalTeams { get; private set; }
        public int TeamsWithFourPlayers { get; private set; }
        public int TeamsLTFourPlayers { get; private set; }
        public int PaidTeams { get; private set; }
        public int UnpaidTeams { get; private set; }
        public int TeamSpacesRemaining { get; private set; }
        public int TotalPlayers { get; private set; }
        public double RegistrationFeesCollected { get; private set; }

        public SummaryViewModel(List<Team> allTeams, List<Player> allPlayers)
        {
            TotalTeams = allTeams.Count();
            TeamsWithFourPlayers = 1;
            TeamsLTFourPlayers = TotalTeams - TeamsWithFourPlayers;
            PaidTeams = allTeams.Count(p => p.RegistrationPaid == true);
            UnpaidTeams = TotalTeams - PaidTeams;
            TeamSpacesRemaining = 50;
            TotalPlayers = allPlayers.Count();
            RegistrationFeesCollected = PaidTeams * REGISTRATION_FEE;
        }
    }
}
