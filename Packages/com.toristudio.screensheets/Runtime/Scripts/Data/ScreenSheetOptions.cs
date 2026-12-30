using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// シートごとの設定。レジストリや描画計画は IScreenSheetEntry.Options 越しにこれだけを読むので、設定を足すときはここだけを変える。
    /// </summary>
    [Serializable]
    public sealed class ScreenSheetOptions
    {
        [Header("背面")]
        [Tooltip("背面をすべて覆うシートで ON にする。下のシートを描かない")]
        [SerializeField] private bool _skipBehind;

        [Tooltip("背面をぼかす（ぼかすシートのうち一番上のものだけが作用する）")]
        [SerializeField] private bool _blurBehind;

        [Tooltip("有効な間、下のシートの入力を止める（ScreenSheetInputBlocker の画面全体の当たりが、このシートのすぐ下に入る）")]
        [SerializeField] private bool _blockBehindInput = true;

        [Header("ポストプロセス")]
        [Tooltip("このシートでポストプロセスを使う（使うシートのうち一番上のものの設定が効く）。層とプロファイルは ScreenSheetFacade の既定を使い、必要なら上書きする")]
        [SerializeField] private bool _postProcess;

        [Tooltip("どの層までをポストプロセスするかを、ScreenSheetFacade の既定から上書きする")]
        [SerializeField] private bool _overridePostProcessUntil;

        [Tooltip("このシートのどの層までをポストプロセスするか（ScreenSheetSettings の層から選ぶ。それより下のシートはすべてかかる）。層でなければ最後の層まで")]
        [SerializeField][SortingLayerId] private int _postProcessUntilLayer;

        [Tooltip("Volume Profile を、ScreenSheetFacade の既定から上書きする")]
        [SerializeField] private bool _overrideVolumeProfile;

        [SerializeField] private VolumeProfile _volumeProfile;

        internal bool SkipBehind => _skipBehind;
        public bool BlurBehind => _blurBehind;
        internal bool BlockBehindInput => _blockBehindInput;
        internal bool PostProcess => _postProcess;

        internal bool OverridesPostProcessUntil => _overridePostProcessUntil;
        internal bool OverridesVolumeProfile => _overrideVolumeProfile;
        internal int PostProcessUntilLayer => _postProcessUntilLayer;
        internal VolumeProfile VolumeProfileOr(VolumeProfile defaultProfile) => _overrideVolumeProfile ? _volumeProfile : defaultProfile;
    }
}
