namespace ProjectDbStarter.Models
{
    // Class will generate all the values needed and have them accessable.
    public class SummaryViewModel
    {
        // This should probably be stored in a const to be changed later easily
        private const double REGISTRATION_FEE = 200;
        private const int MAX_TEAMS = 50;
        private const int MAX_PLAYERS = 4;

        public int TotalTeams { get; private set; }
        public int TeamsWithFourPlayers { get; private set; }
        public int TeamsLTFourPlayers { get; private set; }
        public int PaidTeams { get; private set; }
        public int UnpaidTeams { get; private set; }
        public int TeamSpacesRemaining { get; private set; }
        public int TotalPlayers { get; private set; }
        public double RegistrationFeesCollected { get; private set; }

        public SummaryViewModel(List<Team> allTeams, List<Player> allPlayers, Division? divison)
        {
            TotalTeams = allTeams.Count();
            TeamsWithFourPlayers = allPlayers.GroupBy(p => p.TeamId).Count(g => g.Count() == 4);
            TeamsLTFourPlayers = TotalTeams - TeamsWithFourPlayers;
            PaidTeams = allTeams.Count(p => p.RegistrationPaid == true);
            UnpaidTeams = TotalTeams - PaidTeams;
            TotalPlayers = allPlayers.Count();
            RegistrationFeesCollected = PaidTeams * REGISTRATION_FEE;

            // Need to handle this specially so I can use it for the
            // By Division page as well
            if (divison == null)
            {
                TeamSpacesRemaining = GetSpacesRemaining(allTeams, allPlayers);
            }
            else
            {
                TeamSpacesRemaining = 0;
            }
        }

        private int GetSpacesRemaining(List<Team> teams, List<Player> players)
        {
            int spaces = 0;
            Dictionary<int, int> playerCounts = players
                .GroupBy(p => p.TeamId)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (Team t in teams)
            {
                int currentPlayerCount = playerCounts[t.TeamId];
                if (currentPlayerCount < MAX_PLAYERS)
                {
                    spaces += MAX_PLAYERS - currentPlayerCount;
                }
            }
            return spaces;
        }
    }
}
