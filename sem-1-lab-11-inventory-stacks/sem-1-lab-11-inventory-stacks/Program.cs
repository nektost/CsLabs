using System;
using System.Collections.Generic;
using System.IO;
using sem_1_lab_11_inventory_stacks;

namespace sem_1_lab_11_inventory_stacks
{
    class Program
    {
        static void Main(string[] args)
        {
            List<ItemStack> stacks = new List<ItemStack>();

            if (File.Exists("stacks.txt"))
            {
                foreach (string line in File.ReadAllLines("stacks.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    stacks.Add(new ItemStack(parts[0], int.Parse(parts[1])));
                }
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Создать стопку");
                Console.WriteLine("2 - Объединить стопки");
                Console.WriteLine("3 - Разделить стопку");
                Console.WriteLine("4 - Сравнить стопки");
                Console.WriteLine("5 - Показать все стопки");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Название предмета: ");
                            string name = Console.ReadLine();
                            Console.Write("Количество: ");
                            int count = int.Parse(Console.ReadLine());
                            stacks.Add(new ItemStack(name, count));
                            break;
                        case "2":
                            if (stacks.Count < 2) { Console.WriteLine("Мало стопок"); break; }
                            Console.Write("Индекс первой стопки: ");
                            int i1 = int.Parse(Console.ReadLine());
                            Console.Write("Индекс второй стопки: ");
                            int i2 = int.Parse(Console.ReadLine());
                            ItemStack result = stacks[i1] + stacks[i2];
                            stacks.RemoveAt(Math.Max(i1, i2));
                            stacks.RemoveAt(Math.Min(i1, i2));
                            stacks.Add(result);
                            Console.WriteLine("Получилось: " + result);
                            break;
                        case "3":
                            if (stacks.Count == 0) { Console.WriteLine("Нет стопок"); break; }
                            Console.Write("Индекс стопки: ");
                            int idx = int.Parse(Console.ReadLine());
                            Console.Write("На сколько частей разделить: ");
                            int parts = int.Parse(Console.ReadLine());
                            List<ItemStack> splitResult = stacks[idx].Split(parts);
                            stacks.RemoveAt(idx);
                            stacks.AddRange(splitResult);
                            Console.WriteLine("Стопка разделена");
                            break;
                        case "4":
                            if (stacks.Count < 2) { Console.WriteLine("Мало стопок"); break; }
                            Console.Write("Индекс первой стопки: ");
                            int c1 = int.Parse(Console.ReadLine());
                            Console.Write("Индекс второй стопки: ");
                            int c2 = int.Parse(Console.ReadLine());
                            if (stacks[c1] == stacks[c2])
                            {
                                Console.WriteLine("Стопки одинаковые");
                            }
                            else
                            {
                                Console.WriteLine("Стопки разные");
                            }
                            break;
                        case "5":
                            for (int i = 0; i < stacks.Count; i++)
                            {
                                Console.WriteLine($"{i}: {stacks[i]}");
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