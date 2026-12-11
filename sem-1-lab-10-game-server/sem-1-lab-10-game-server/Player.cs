namespace sem_1_lab_10_game_server
{
    public class Player
    {
        public string Login { get; }
        public int Level { get; set; }
        public int Health { get; set; }
        public bool IsOnline { get; set; }

        public Player(string login, int level, int health, bool isOnline)
        {
            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }
    }
}