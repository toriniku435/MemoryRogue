using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.SoundPlayback.UnityAudio
{
    /// <summary>
    /// どの効果音・BGM の ID にどの音を使うか。既定のローダー（SoundLibraryClipLoader）がここから引く。
    /// ID を文字列で持つのは、enum の数値で持つと途中に値を足したときに割り当てがずれるため。
    /// </summary>
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "Audio/SoundLibrary")]
    public sealed class SoundLibrary : ScriptableObject
    {
        /// <summary>
        /// 効果音1つの割り当て（名前、音、音量、ピッチの揺らぎ、重ねる音）。
        /// </summary>
        [Serializable]
        public sealed class SeEntry
        {
            public string Id;
            public AudioClip Clip;
            [Range(0f, 1f)] public float Volume = 1f;
            // 同じ音の連打が単調にならないよう、鳴らすたびに高さを少し揺らす幅（重ねる音にも同じ値を掛ける）
            [Range(0f, 0.2f)] public float PitchJitter;
            // 重ねて鳴らす2つ目の音（空なら Clip だけ）。Delay2 秒遅らせて鳴らせる
            public AudioClip Clip2;
            [Range(0f, 1f)] public float Volume2 = 1f;
            [Range(0f, 2f)] public float Delay2;
        }

        /// <summary>
        /// BGM 1つの割り当て（名前、音、音量）。
        /// </summary>
        [Serializable]
        public sealed class BgmEntry
        {
            public string Id;
            public AudioClip Clip;
            [Range(0f, 1f)] public float Volume = 1f;
        }

        // 全体の混ぜ具合。各行の音量とプレイヤーの設定の音量がこれに掛かる
        [SerializeField][Range(0f, 1f)] private float _seVolume = 0.8f;
        [SerializeField][Range(0f, 1f)] private float _bgmVolume = 0.45f;
        [SerializeField] private SeEntry[] _se;
        [SerializeField] private BgmEntry[] _bgm;

        // 鳴らすたびに名前を探さないよう、最初の検索で作る。Inspector で変えたら作り直す
        private Dictionary<string, SeEntry> _seLookup;
        private Dictionary<string, BgmEntry> _bgmLookup;

        public float SeVolume => _seVolume;
        public float BgmVolume => _bgmVolume;
        public IReadOnlyList<SeEntry> SeEntries => _se ?? Array.Empty<SeEntry>();
        public IReadOnlyList<BgmEntry> BgmEntries => _bgm ?? Array.Empty<BgmEntry>();

        public SeEntry FindSe(string id)
        {
            _seLookup ??= BuildLookup(_se, e => e.Id, e => e.Clip);
            return id != null && _seLookup.TryGetValue(id, out var entry) ? entry : null;
        }

        public BgmEntry FindBgm(string id)
        {
            _bgmLookup ??= BuildLookup(_bgm, e => e.Id, e => e.Clip);
            return id != null && _bgmLookup.TryGetValue(id, out var entry) ? entry : null;
        }

        // 名前の無い行と音の無い行は飛ばす。同じ名前が二つあれば先の行を使う
        private Dictionary<string, TEntry> BuildLookup<TEntry>(
            TEntry[] entries,
            Func<TEntry, string> getId,
            Func<TEntry, AudioClip> getClip)
            where TEntry : class
        {
            var lookup = new Dictionary<string, TEntry>();
            if (entries == null) return lookup;
            foreach (var entry in entries)
            {
                if (entry == null || getClip.Invoke(entry) == null) continue;
                var id = getId.Invoke(entry);
                if (string.IsNullOrEmpty(id) || lookup.ContainsKey(id)) continue;
                lookup.Add(id, entry);
            }
            return lookup;
        }

        private void OnEnable() => ClearLookup();

        private void OnValidate() => ClearLookup();

        private void ClearLookup()
        {
            _seLookup = null;
            _bgmLookup = null;
        }
    }
}
