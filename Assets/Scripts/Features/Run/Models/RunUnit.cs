using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ラン中のプレイヤーユニットの強さ（最大HPとメモリー上限）。ユニット強化で上がり、戦闘の開始時に使う。
    /// 戦闘ごとに満タンから始まるので、上限だけを持つ。RunState の一部で、保存と再開は RunStateRepository がまとめて行う。
    /// </summary>
    public sealed class RunUnit
    {
        public int MaxHp { get; private set; }
        public int MaxMemory { get; private set; }

        // マップがこのランの初期値を配り終えたか
        public bool IsInitialized { get; private set; }

        public void Initialize(int maxHp, int maxMemory)
        {
            MaxHp = maxHp;
            MaxMemory = maxMemory;
            IsInitialized = true;
        }

        public void Set(int maxHp, int maxMemory)
        {
            MaxHp = maxHp;
            MaxMemory = maxMemory;
        }

        // 戦闘は毎回満タンから始める
        public UnitStatusModel CreateStatus() => new UnitStatusModel(MaxHp, MaxMemory);

        public void Clear()
        {
            MaxHp = 0;
            MaxMemory = 0;
            IsInitialized = false;
        }
    }
}
