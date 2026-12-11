using System;
using sem_1_lab_10_game_server;

namespace sem_1_lab_10_game_server
{
    class Program
    {
        static void Main(string[] args)
        {
            GameServer server = new GameServer();

            if (System.IO.File.Exists("players.csv"))
            {
                server = GameServer.Load("players.csv");
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Подключить игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока");
                Console.WriteLine("5 - Изменить характеристики");
                Console.WriteLine("6 - Показать информацию");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Логин: ");
                            string login = Console.ReadLine();
                            Console.Write("Уровень: ");
                            int level = int.Parse(Console.ReadLine());
                            Console.Write("Здоровье: ");
                            int health = int.Parse(Console.ReadLine());
                            server.AddPlayer(new Player(login, level, health, true));
                            break;
                        case "2":
                            Console.Write("Логин: ");
                            string loginRemove = Console.ReadLine();
                            server.RemovePlayer(loginRemove);
                            break;
                        case "3":
                            foreach (Player p in server.GetAllPlayers())
                            {
                                Console.WriteLine($"{p.Login} | Уровень: {p.Level} | HP: {p.Health} | Онлайн: {p.IsOnline}");
                            }
                            break;
                        case "4":
                            Console.Write("Логин: ");
                            string loginFind = Console.ReadLine();
                            Player found = server.FindByLogin(loginFind);
                            if (found != null)
                            {
                                Console.WriteLine("Найден: " + found.Login);
                            }
                            else
                            {
                                Console.WriteLine("Игрок не найден");
                            }
                            break;
                        case "5":
                            Console.Write("Логин: ");
                            string loginEdit = Console.ReadLine();
                            Player edit = server.FindByLogin(loginEdit);
                            if (edit == null)
                            {
                                Console.WriteLine("Игрок не найден");
                                break;
                            }
                            Console.Write("Новый уровень: ");
                            edit.Level = int.Parse(Console.ReadLine());
                            Console.Write("Новое здоровье: ");
                            edit.Health = int.Parse(Console.ReadLine());
                            break;
                        case "6":
                            Console.Write("Логин: ");
                            string loginInfo = Console.ReadLine();
                            Player info = server.FindByLogin(loginInfo);
                            if (info != null)
                            {
                                Console.WriteLine($"Логин: {info.Login}");
                                Console.WriteLine($"Уровень: {info.Level}");
                                Console.WriteLine($"Здоровье: {info.Health}");
                                Console.WriteLine($"Онлайн: {info.IsOnline}");
                            }
                            else
                            {
                                Console.WriteLine("Игрок не найден");
                            }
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