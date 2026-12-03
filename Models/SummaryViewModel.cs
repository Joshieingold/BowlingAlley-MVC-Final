using System;
using System.Collections.Generic;

namespace ProjectDbStarter.Models
{
    public class SummaryRow
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = "";
        public Division TeamDivision { get; set; }
        public bool RegistrationPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

    public class SummaryViewModel
    {
        public int TotalTeams { get; set; }
        public int PaidTeams { get; set; }
        public int UnpaidTeams { get; set; }
        public DateTime? MostRecentPaymentDate { get; set; }
        public List<SummaryRow> Teams { get; set; } = new List<SummaryRow>();
    }
}