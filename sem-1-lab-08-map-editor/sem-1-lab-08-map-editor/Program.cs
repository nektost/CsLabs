using System;

namespace sem_1_lab_08_map_editor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Map map = Map.Load("map.txt");
            Map snapshot = null;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Показать карту");
                Console.WriteLine("2 - Изменить клетку");
                Console.WriteLine("3 - Переместить игрока");
                Console.WriteLine("4 - Создать снимок карты");
                Console.WriteLine("5 - Восстановить снимок");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");
                string cmd = Console.ReadLine();

                if (cmd == "0") break;

                if (cmd == "1")
                {
                    map.Show();
                }
                else if (cmd == "2")
                {
                    Console.Write("Введите координату X: ");
                    int x = int.Parse(Console.ReadLine());
                    Console.Write("Введите координату Y: ");
                    int y = int.Parse(Console.ReadLine());

                    Console.WriteLine("Выберите новый тип клетки:");
                    Console.WriteLine("1 - Земля");
                    Console.WriteLine("2 - Стена");
                    Console.WriteLine("3 - Вода");
                    Console.WriteLine("4 - Лава");
                    Console.Write("> ");
                    string t = Console.ReadLine();

                    char symbol = '.';
                    if (t == "2") symbol = '#';
                    else if (t == "3") symbol = 'W';
                    else if (t == "4") symbol = '^';

                    map.ChangeCell(x, y, symbol);
                }
                else if (cmd == "3")
                {
                    Console.WriteLine("Введите новые координаты игрока:");
                    Console.Write("X: ");
                    int x = int.Parse(Console.ReadLine());
                    Console.Write("Y: ");
                    int y = int.Parse(Console.ReadLine());
                    map.MovePlayer(new Position(x, y));
                }
                else if (cmd == "4")
                {
                    snapshot = map.CreateSnapshot();
                    Console.WriteLine("Снимок создан.");
                }
                else if (cmd == "5")
                {
                    if (snapshot == null)
                    {
                        Console.WriteLine("Снимка нет.");
                    }
                    else
                    {
                        map.Restore(snapshot);
                        Console.WriteLine("Снимок восстановлен.");
                    }
                }
            }
        }
    }
}