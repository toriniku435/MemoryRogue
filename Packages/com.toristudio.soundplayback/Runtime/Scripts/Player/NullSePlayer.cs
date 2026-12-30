namespace ToriStudio.SoundPlayback
{
    /// <summary>
    /// 何も鳴らさない ISePlayer。注入されていないもの（テストで作ったもの、注入の経路の外で作ったもの）の既定
    /// </summary>
    public sealed class NullSePlayer : ISePlayer
    {
        public static readonly NullSePlayer Instance = new NullSePlayer();

        private NullSePlayer()
        {
        }

        public void PlaySe(string id)
        {
        }

        public void StopSe(string id)
        {
        }
    }
}
