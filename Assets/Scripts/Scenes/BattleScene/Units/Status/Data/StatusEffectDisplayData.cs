namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 状態効果1件の表示内容（名前と説明）。Presenter が文字列を解決して View に渡す。
    /// </summary>
    public sealed class StatusEffectDisplayData
    {
        public string Name { get; }
        public string Description { get; }

        public StatusEffectDisplayData(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
