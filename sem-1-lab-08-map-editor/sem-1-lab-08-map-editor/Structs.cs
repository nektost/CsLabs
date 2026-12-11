using System;

namespace sem_1_lab_08_map_editor
{
    public struct Position
    {
        public int X;
        public int Y;

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public struct Cell
    {
        public char Type;

        public Cell(char type)
        {
            Type = type;
        }
    }

    public struct Player
    {
        public Position Position;
        public bool IsPlaced;
    }
}