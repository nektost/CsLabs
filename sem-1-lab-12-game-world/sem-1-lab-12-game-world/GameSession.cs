using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

namespace sem_1_lab_12_game_world
{
    public static class LogExtensions
    {
        public static void AppendGameEvent(this StringBuilder sb, int step, int x, int y, string result)
        {
            sb.AppendLine($"Ход {step} | ({x}, {y}) | {result}");
        }
    }

    public class GameSession : IReplaySession
    {
        private World world;
        private List<(int x, int y)> targets = new List<(int, int)>();
        private int currentStep = 0;
        private StringBuilder log = new StringBuilder();
        private bool isFinished = false;

        public GameSession(string worldPath, string scriptPath)
        {
            world = World.Load(worldPath);

            foreach (string line in File.ReadAllLines(scriptPath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                targets.Add((int.Parse(parts[0]), int.Parse(parts[1])));
            }
        }

        public ReplayFrame GetFrame()
        {
            ReplayCell? lastTarget = null;
            if (currentStep > 0)
            {
                var target = targets[currentStep - 1];
                lastTarget = new ReplayCell(target.x, target.y);
            }

            return new ReplayFrame(
                world.GetMapRows(),
                world.Player.Health,
                currentStep,
                targets.Count,
                lastTarget,
                log.ToString()
            );
        }

        public void Step()
        {
            if (isFinished) return;

            var target = targets[currentStep];
            GameObject obj = world.FindAt(target.x, target.y);
            string result;

            if (obj != null)
            {
                result = obj.Interact(world.Player);
            }
            else
            {
                result = "Объект для взаимодействия отсутствует.";
            }

            currentStep++;
            log.AppendGameEvent(currentStep, target.x, target.y, result);

            if (currentStep == targets.Count)
            {
                isFinished = true;
                log.AppendLine($"Итоговое здоровье: {world.Player.Health}.");
                File.WriteAllText("game.log", log.ToString());
            }
        }
    }
}