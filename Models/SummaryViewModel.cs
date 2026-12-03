namespace ProjectDbStarter.Models
{
    public class SummaryViewModel
    {
        private const double COST_TO_REGISTER = 200;

        public int TotalTeams { get; set; }
        public int PaidTeams { get; set; }
        public int UnpaidTeams { get; set; }
        public DateTime? MostRecentPaymentDate { get; set; }

        public string DetermineMoney(int numEntries)
        {
            return $"{COST_TO_REGISTER * numEntries:C}";
        }
    }
}
