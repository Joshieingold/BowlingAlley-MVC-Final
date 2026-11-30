using System.Collections.Generic;

namespace ProjectDbStarter.Models
{
    public class AdminIndexViewModel
    {
        public List<Team> Teams { get; set; } = new();
        public Division? SelectedDivision { get; set; }
        public bool? Paid { get; set; }
        public List<Division> Divisions { get; set; } = new();
    }
}