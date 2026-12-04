using System.ComponentModel.DataAnnotations;

// All validation comes from the DB's field limitations
namespace ProjectDbStarter.Models
{
    public class PlayerViewModel
    {
        // NOTE: Not sure if this is required or not but we will see later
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
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Player provide a valid Phone Number.")]
        [Phone]
        public string Phone { get; set; }

        public PlayerViewModel(Player p)
        {
            PlayerId = p.PlayerId;
            TeamId = p.TeamId;
            //I *think* TeamId = PlayerId was a mistake? Undo if I'm wrong            
            PlayerName = p.PlayerName;
            City = p.City;
            Province = p.Province;
            Email = p.Email;
            Phone = p.Phone;
        }

        public PlayerViewModel() { }
    }
}

// See Player.cs for why I suddenly tweaked this