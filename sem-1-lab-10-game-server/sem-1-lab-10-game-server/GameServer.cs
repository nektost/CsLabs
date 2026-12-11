using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_10_game_server
{
    public class GameServer
    {
        private List<Player> players = new List<Player>();
        private Dictionary<string, Player> playersByLogin = new Dictionary<string, Player>();

        public void AddPlayer(Player player)
        {
            if (playersByLogin.ContainsKey(player.Login))
            {
                throw new System.InvalidOperationException("Игрок с таким логином уже существует");
            }

            players.Add(player);
            playersByLogin.Add(player.Login, player);
        }

        public void RemovePlayer(string login)
        {
            if (!playersByLogin.ContainsKey(login))
            {
                throw new System.InvalidOperationException("Игрок не найден");
            }

            Player player = playersByLogin[login];
            players.Remove(player);
            playersByLogin.Remove(login);
        }

        public List<Player> GetAllPlayers()
        {
            return players;
        }

        public Player FindByLogin(string login)
        {
            if (playersByLogin.ContainsKey(login))
            {
                return playersByLogin[login];
            }
            return null;
        }

        public static GameServer Load(string path)
        {
            GameServer server = new GameServer();
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split('|');
                string login = parts[0];
                int level = int.Parse(parts[1]);
                int health = int.Parse(parts[2]);
                bool isOnline = bool.Parse(parts[3]);

                server.AddPlayer(new Player(login, level, health, isOnline));
            }

            return server;
        }
    }
}