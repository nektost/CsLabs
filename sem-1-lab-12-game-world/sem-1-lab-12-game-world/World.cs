using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_12_game_world
{
    public class World
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public Player Player { get; private set; }

        private GameObject[,] objects;
        private char[,] walls; // Для хранения стен и пустых клеток

        public static World Load(string path)
        {
            World world = new World();
            string[] lines = File.ReadAllLines(path);

            string[] size = lines[0].Split('|');
            world.Width = int.Parse(size[0]);
            world.Height = int.Parse(size[1]);

            world.objects = new GameObject[world.Height, world.Width];
            world.walls = new char[world.Height, world.Width];
            world.Player = new Player();

            for (int y = 0; y < world.Height; y++)
            {
                string row = lines[y + 1];
                for (int x = 0; x < world.Width; x++)
                {
                    char c = row[x];
                    if (c == 'M')
                    {
                        world.objects[y, x] = new Monster { X = x, Y = y };
                    }
                    else if (c == 'F')
                    {
                        world.objects[y, x] = new Campfire { X = x, Y = y };
                    }
                    else if (c == 'C')
                    {
                        world.objects[y, x] = new Chest { X = x, Y = y };
                    }
                    else if (c == '#' || c == '.' || c == 'P')
                    {
                        world.walls[y, x] = c;
                    }
                }
            }
            return world;
        }

        public GameObject FindAt(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                return null;
            }
            return objects[y, x];
        }

        public List<string> GetMapRows()
        {
            List<string> rows = new List<string>();
            for (int y = 0; y < Height; y++)
            {
                string row = "";
                for (int x = 0; x < Width; x++)
                {
                    if (objects[y, x] != null)
                    {
                        row += objects[y, x].MapSymbol;
                    }
                    else
                    {
                        row += walls[y, x];
                    }
                }
                rows.Add(row);
            }
            return rows;
        }
    }
}