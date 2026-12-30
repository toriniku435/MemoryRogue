namespace ToriStudio.SoundPlayback
{
    /// <summary>
    /// 実際に音を鳴らす仕組み（AudioSource、CRI ADX など）。切り口は「この ID を鳴らす」で、ID は文字列。
    /// 重ね音・高さの揺らぎ・連打の間引き・BGM のクロスフェードはバックエンドの仕事で、ここには出さない。
    /// </summary>
    public interface ISoundBackend
    {
        void PlaySe(string id);

        // その効果音を鳴らしている音をすべて止める（遅れて鳴る予定のものも）
        void StopSe(string id);

        // BGM を切り替える。null で止める。同じ曲への切り替えは SoundPlaybackFacade が呼ばない
        void PlayBgm(string id);

        // 分類ごとの音量（0〜1、プレイヤーの設定）。変わったときだけ呼ばれる
        void SetVolume(SoundCategory category, float volume);
    }
}
