using System;
using System.IO;
using sem_1_lab_09_rpg_character;

namespace sem_1_lab_09_rpg_character
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = "character.txt";
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл character.txt не найден");
                return;
            }

            string line = File.ReadAllText(path).Trim();
            string[] parts = line.Split('|');

            string name = parts[0];
            string charClass = parts[1];
            int maxHealth = int.Parse(parts[2]);
            int level = int.Parse(parts[3]);
            int experience = int.Parse(parts[4]);
            int gold = int.Parse(parts[5]);
            int strength = int.Parse(parts[6]);
            int defense = int.Parse(parts[7]);

            Character player = new Character(name, charClass, maxHealth, level, experience, gold, strength, defense);

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Показать информацию о персонаже");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            player.ShowInfo();
                            break;
                        case "2":
                            Console.Write("Введите количество полученного урона: ");
                            int dmg = int.Parse(Console.ReadLine());
                            player.TakeDamage(dmg);
                            break;
                        case "3":
                            Console.Write("Введите количество восстановленного здоровья: ");
                            int heal = int.Parse(Console.ReadLine());
                            player.Heal(heal);
                            break;
                        case "4":
                            Console.Write("Введите количество полученного опыта: ");
                            int exp = int.Parse(Console.ReadLine());
                            player.GainExperience(exp);
                            break;
                        case "5":
                            Console.Write("Введите количество полученного золота: ");
                            int g = int.Parse(Console.ReadLine());
                            player.GainGold(g);
                            break;
                        case "6":
                            Console.Write("Введите количество потраченного золота: ");
                            int sp = int.Parse(Console.ReadLine());
                            player.SpendGold(sp);
                            break;
                        case "7":
                            player.LevelUp();
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Неверный выбор");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }
    }
}