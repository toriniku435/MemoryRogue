using System;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 割合と、試行回数から見た本当の割合がありそうな範囲（95%、Wilson の区間。0% や 100% でも幅が 0 にならない）。
    /// </summary>
    public readonly struct WilsonInterval
    {
        private const double Z = 1.96;

        public float Rate { get; }
        public float Low { get; }
        public float High { get; }

        public WilsonInterval(int successCount, int count)
        {
            Rate = Low = High = 0f;
            if (count == 0) return;

            double n = count;
            double p = successCount / n;
            double center = p + Z * Z / (2 * n);
            double spread = Z * Math.Sqrt(p * (1 - p) / n + Z * Z / (4 * n * n));
            double scale = 1 + Z * Z / n;
            Rate = (float)p;
            Low = (float)Math.Max(0, (center - spread) / scale);
            High = (float)Math.Min(1, (center + spread) / scale);
        }
    }
}
