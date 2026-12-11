using System;
using System.Text;

internal class Program
{
    private const int HistorySize = 20;
    private static readonly int[] _cpuHistory = new int[HistorySize];
    private static int _count = 0;

    private static void Main()
    {
        var monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;

        Console.WriteLine("Мониторинг запущен. Для выхода нажмите Enter.");
        monitor.Start();
        Console.ReadLine();
        monitor.Stop();
        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        if (_count < HistorySize)
        {
            _cpuHistory[_count] = (int)Math.Round(cpu);
            _count++;
        }
        else
        {
            for (int i = 1; i < HistorySize; i++)
                _cpuHistory[i - 1] = _cpuHistory[i];
            _cpuHistory[HistorySize - 1] = (int)Math.Round(cpu);
        }

        Console.Clear();
        Console.WriteLine($"Текущие значения: CPU: {cpu}%   RAM: {ram}%   Temp: {temperature} °C\n");

        Console.WriteLine("График загрузки CPU (последние 20 секунд):\n");
        PrintGraph(_cpuHistory);
    }

    private static void PrintGraph(int[] values)
    {
        const int maxHeight = 10; 
        const int width = 20;     

        int start = Math.Max(0, values.Length - width);
        int count = values.Length - start;

        for (int row = maxHeight; row >= 1; row--)
        {
            int threshold = row * 10; 

            Console.Write(threshold.ToString().PadLeft(3) + " |");

            for (int i = 0; i < width - count; i++)
            {
                Console.Write(" .");
            }

            for (int i = start; i < values.Length; i++)
            {
                if (values[i] >= threshold)
                    Console.Write(" #"); 
                else
                    Console.Write(" .");
            }
            Console.WriteLine();
        }

        Console.Write("    +");
        for (int i = 0; i < width; i++)
        {
            Console.Write("--");
        }
        Console.WriteLine();
    }
}