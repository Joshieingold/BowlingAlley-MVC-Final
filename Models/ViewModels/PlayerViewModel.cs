using System.ComponentModel.DataAnnotations;

// All validation comes from the DB's field limitations
namespace ProjectDbStarter.Models
{
    // ViewModel for a Player Form.
    public class PlayerViewModel
    {
        public int PlayerId { get; set; }

        [Required(ErrorMessage = "Player must be associated with a team.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Player must have a name.")]
        public string PlayerName { get; set; }

        [Required(ErrorMessage = "Player provide city location.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Player provide province location.")]
        public string Province { get; set; }

        [Required(ErrorMessage = "Player provide a valid Email Address.")]
        [EmailAddress] // look at this cute little c# validation things
        public string Email { get; set; }

        [Required(ErrorMessage = "Player provide a valid Phone Number.")]
        [Phone] // look at this cute little c# validation things
        public string Phone { get; set; }

        public PlayerViewModel(Player p)
        {
            PlayerId = p.PlayerId;
            TeamId = p.TeamId;
            PlayerName = p.PlayerName;
            City = p.City;
            Province = p.Province;
            Email = p.Email;
            Phone = p.Phone;
        }

        // If all the fields are not instantiated there will be an error.
        public PlayerViewModel() { }
    }
}
