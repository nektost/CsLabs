using System;

namespace sem_1_lab_09_rpg_character
{
    public class Character
    {
        private string name;
        private string charClass;
        private int level;
        private int experience;
        private int health;
        private int maxHealth;
        private int gold;
        private int strength;
        private int defense;

        public string Name
        {
            get { return name; }
        }

        public string Class
        {
            get { return charClass; }
        }

        public int Level
        {
            get { return level; }
        }

        public int Experience
        {
            get { return experience; }
        }

        public int Health
        {
            get { return health; }
        }

        public int MaxHealth
        {
            get { return maxHealth; }
        }

        public int Gold
        {
            get { return gold; }
        }

        public int Strength
        {
            get { return strength; }
        }

        public int Defense
        {
            get { return defense; }
        }

        public Character(string name, string charClass, int maxHealth, int level, int experience, int gold, int strength, int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя не может быть пустым");
            }
            if (maxHealth <= 0)
            {
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля");
            }

            this.name = name;
            this.charClass = charClass;
            this.maxHealth = maxHealth;
            this.health = maxHealth;
            this.level = level < 1 ? 1 : level;
            this.experience = experience < 0 ? 0 : experience;
            this.gold = gold < 0 ? 0 : gold;
            this.strength = strength;
            this.defense = defense;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }

            health -= damage;
            if (health < 0)
            {
                health = 0;
            }
        }

        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество лечения не может быть отрицательным");
            }

            health += amount;
            if (health > maxHealth)
            {
                health = maxHealth;
            }
        }

        public void GainExperience(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Опыт не может быть отрицательным");
            }

            experience += amount;
        }

        public void LevelUp()
        {
            level++;
            experience = 0;
        }

        public void GainGold(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Золото не может быть отрицательным");
            }

            gold += amount;
        }

        public void SpendGold(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество золота не может быть отрицательным");
            }
            if (amount > gold)
            {
                throw new InvalidOperationException("Недостаточно золота");
            }

            gold -= amount;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Класс: {charClass}");
            Console.WriteLine($"Уровень: {level}");
            Console.WriteLine($"Опыт: {experience}");
            Console.WriteLine($"Здоровье: {health}/{maxHealth}");
            Console.WriteLine($"Золото: {gold}");
            Console.WriteLine($"Сила: {strength}");
            Console.WriteLine($"Защита: {defense}");
        }
    }
}