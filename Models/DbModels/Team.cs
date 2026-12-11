using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectDbStarter.Models
{
    // DB Model for a team
    public class Team
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = "";

        [Column("DivisionId")]
        public Division TeamDivision { get; set; }
        public bool RegistrationPaid { get; set; }
        public DateTime? PaymentDate { get; set; }

        public Team() { }

        public Team(TeamViewModel vm)
        {
            TeamId = vm.TeamId;
            TeamName = vm.TeamName;
            TeamDivision = vm.TeamDivision;
            RegistrationPaid = vm.RegistrationPaid;
            PaymentDate = vm.PaymentDate;
        }
    }
}
