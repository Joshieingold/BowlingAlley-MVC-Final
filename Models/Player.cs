namespace ProjectDbStarter.Models
{
    public class Player
    {
        public int PlayerId { get; set; }
        public int TeamId { get; set; }
        public string PlayerName { get; set; }
        public string City { get; set; }
        public string Province { get; set; } = "NB";
        public string Email { get; set; }
        public string Phone { get; set; }

        public Player() { }

        public Player(PlayerViewModel vm)
        {
            PlayerId = vm.PlayerId;
            TeamId = vm.TeamId;
            PlayerName = vm.PlayerName;
            City = vm.City;
            Province = vm.Province;
            Email = vm.Email;
            Phone = vm.Phone;
        }
    }
}

// VERY sorry for tweaking Player. I just kept getting an error when trying to make a new player
// and realized it was because it was looking for the Province field. As always, feel free to change!