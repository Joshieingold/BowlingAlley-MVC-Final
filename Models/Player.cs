namespace ProjectDbStarter.Models
{
    // Model for the DB player
    public class Player
    {
        public int PlayerId { get; set; }
        public int TeamId { get; set; }
        public string PlayerName { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Should not be null! Will throw if any are not implemented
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
