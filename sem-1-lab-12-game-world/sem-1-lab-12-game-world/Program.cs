using System;
using GameReplay;

namespace sem_1_lab_12_game_world
{
    internal static class Program
    {
        private static void Main()
        {
            var session = new GameSession("world.txt", "interactions.txt");
            ReplayScreen.Run(session);
        }
    }
}