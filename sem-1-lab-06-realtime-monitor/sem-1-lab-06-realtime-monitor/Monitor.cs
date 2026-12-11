using System;
using System.Text;

public static class Monitor
{
    public static string RenderGraph(int[] values)
    {
        const int width = 20;
        var sb = new StringBuilder(width);
        int start = Math.Max(0, values.Length - width);
        int missing = width - Math.Min(values.Length, width);

        for (int i = 0; i < missing; i++) sb.Append('.');
        for (int i = start; i < values.Length; i++)
            sb.Append(values[i] >= 50 ? '#' : '.');

        return sb.ToString();
    }
}