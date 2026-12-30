namespace ToriStudio.SoundPlayback
{
    /// <summary>
    /// 効果音を鳴らす口。効果音しか鳴らさない側（View や Presenter）は SoundPlaybackFacade ではなくこれを受け取る。
    /// id はバックエンドに渡す名前そのまま。空や null は何もしない
    /// </summary>
    public interface ISePlayer
    {
        void PlaySe(string id);

        // 鳴っている途中の効果音を止める（長く溜める音を、演出を飛ばしたときに切るため）
        void StopSe(string id);
    }
}
