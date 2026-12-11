using System;

namespace sem_1_lab_12_game_world
{
    public class Player
    {
        public int Health { get; private set; } = 30;

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }

        public void Heal(int amount)
        {
            Health += amount;
            if (Health > 30) Health = 30;
        }
    }

    public abstract class GameObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public abstract char MapSymbol { get; }
        public abstract string Interact(Player player);
    }

    public class Monster : GameObject
    {
        public override char MapSymbol => 'M';

        public override string Interact(Player player)
        {
            player.TakeDamage(10);
            return $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
        }
    }

    public class Campfire : GameObject
    {
        public override char MapSymbol => 'F';

        public override string Interact(Player player)
        {
            if (player.Health == 30)
            {
                return "У игрока уже полное здоровье.";
            }
            player.Heal(5);
            return $"Костёр восстановил 5 здоровья. Здоровье: {player.Health}.";
        }
    }

    public class Chest : GameObject
    {
        public bool IsOpen { get; private set; }
        public override char MapSymbol => IsOpen ? 'c' : 'C';

        public override string Interact(Player player)
        {
            if (IsOpen)
            {
                return "Сундук уже открыт.";
            }
            IsOpen = true;
            return "Сундук открыт.";
        }
    }
}