using System;
using System.IO;

namespace sem_1_lab_08_map_editor
{
    public class Map
    {
        public int Width;
        public int Height;
        public Cell[,] Cells;
        public Player Player;

        public Position PlayerPosition
        {
            get { return Player.Position; }
        }

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new Cell[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Cells[x, y] = new Cell('.');
                }
            }
            Player = new Player();
            Player.IsPlaced = false;
        }

        public static Map Load(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] size = lines[0].Split('|');
            int w = int.Parse(size[0]);
            int h = int.Parse(size[1]);

            Map map = new Map(w, h);

            for (int y = 0; y < h; y++)
            {
                string row = lines[y + 1];
                for (int x = 0; x < w; x++)
                {
                    char c = row[x];
                    if (c == 'P')
                    {
                        map.Cells[x, y] = new Cell('.');
                        map.Player.Position = new Position(x, y);
                        map.Player.IsPlaced = true;
                    }
                    else
                    {
                        map.Cells[x, y] = new Cell(c);
                    }
                }
            }
            return map;
        }

        public void ChangeCell(int x, int y, char type)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return;
            Cells[x, y].Type = type;
        }

        public void PlacePlayer(Position pos)
        {
            if (pos.X < 0 || pos.X >= Width || pos.Y < 0 || pos.Y >= Height) return;
            Player.Position = pos;
            Player.IsPlaced = true;
        }

        public void MovePlayer(Position pos)
        {
            PlacePlayer(pos);
        }

        public void Show()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Player.IsPlaced && Player.Position.X == x && Player.Position.Y == y)
                    {
                        Console.Write('P');
                    }
                    else
                    {
                        char t = Cells[x, y].Type;
                        if (t == 'W') Console.Write('~');
                        else Console.Write(t);
                    }
                }
                Console.WriteLine();
            }
        }

        public Map CreateSnapshot()
        {
            Map copy = new Map(Width, Height);
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    copy.Cells[x, y] = new Cell(Cells[x, y].Type);
                }
            }
            copy.Player.Position = new Position(Player.Position.X, Player.Position.Y);
            copy.Player.IsPlaced = Player.IsPlaced;
            return copy;
        }

        public void Restore(Map snapshot)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Cells[x, y] = new Cell(snapshot.Cells[x, y].Type);
                }
            }
            Player.Position = new Position(snapshot.Player.Position.X, snapshot.Player.Position.Y);
            Player.IsPlaced = snapshot.Player.IsPlaced;
        }
    }
}