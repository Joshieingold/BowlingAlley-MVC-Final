using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.Models
{
    // Stores a copy of a Team Model to be editted and validated
    public class TeamViewModel
    {
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Team name must be provided")]
        public string TeamName { get; set; }

        [Required(ErrorMessage = "Team must be associated with a division")]
        public Division TeamDivision { get; set; }

        [Required(ErrorMessage = "Confirm regisitration status")]
        public bool RegistrationPaid { get; set; }
        public DateTime? PaymentDate { get; set; }

        public TeamViewModel() { }

        public TeamViewModel(Team t)
        {
            TeamId = t.TeamId;
            TeamName = t.TeamName;
            TeamDivision = t.TeamDivision;
            RegistrationPaid = t.RegistrationPaid;
            PaymentDate = t.PaymentDate;
        }
    }
}
