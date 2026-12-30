using UnityEngine;
using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 共通設定（層のテンプレートレイヤー、同時に持てるシートの数、ポストプロセスの既定）。編集は Project Settings > Screen Sheet だけで、SortingLayer はすべてここから作られる。
    /// アセットはプロジェクトに置き、エディタは設定オブジェクト（ConfigKey）、ビルドは Preloaded Assets で見つける。
    /// </summary>
    internal sealed class ScreenSheetSettings : ScriptableObject
    {
        internal const string ConfigKey = "ToriStudio.ScreenSheets.Settings";

#if !UNITY_EDITOR
        private static ScreenSheetSettings _current;
#endif

        [Tooltip("シートの層（テンプレートレイヤーの ID）。奥から手前の順。アセットで使ってよいのはこのレイヤーだけ")]
        [SerializeField][SortingLayerId] private int[] _sheetLayers = new int[0];

        // 層の名前（_sheetLayers と同じ並び）。Tags and Layers から層が消されても、同じ ID と名前で作り直すため
        [SerializeField] private string[] _sheetLayerNames = new string[0];

        [Tooltip("同時に番号を持てるシートの数。ランタイムレイヤーは 層の数 × この数 だけ要る")]
        [SerializeField][Min(1)] private int _maxSheetCount = 15;

        [Header("ポストプロセス（共通）")]
        [Tooltip("シートが上書きしなければ使うプロファイル")]
        [SerializeField] private VolumeProfile _defaultVolumeProfile;

        [Tooltip("シートが上書きしなければ、シートのどの層までをポストプロセスするか（上の層から選ぶ）")]
        [SerializeField][SortingLayerId] private int _defaultPostProcessUntilLayer;

        [Tooltip("起動時に一度だけ使うプロファイル。既定と、どの ScreenSheet が上書きする Volume Profile で使うエフェクトもすべて入れておく（ScreenSheetSetupTests が確かめる）")]
        [SerializeField] private VolumeProfile _warmupProfile;

        // 使う設定。エディタでは登録された設定オブジェクト、ビルドでは Preloaded Assets から読まれたもの
        internal static ScreenSheetSettings Current
        {
            get
            {
#if UNITY_EDITOR
                // テストなどで作った別のインスタンスを拾わないよう、エディタでは登録されたものだけを見る
                UnityEditor.EditorBuildSettings.TryGetConfigObject(ConfigKey, out ScreenSheetSettings settings);
                return settings;
#else
                return _current;
#endif
            }
        }

        internal int[] SheetLayers => _sheetLayers;

        internal string[] SheetLayerNames => _sheetLayerNames;

        internal int MaxSheetCount => _maxSheetCount;

        internal SheetLayout Layout => new SheetLayout(_sheetLayers.Length, _maxSheetCount);

        internal VolumeProfile DefaultVolumeProfile => _defaultVolumeProfile;

        // 既定でポストプロセスをかける最後の層（テンプレートレイヤーの ID）
        internal int DefaultPostProcessUntilLayer => _defaultPostProcessUntilLayer;

        internal VolumeProfile WarmupProfile => _warmupProfile;

#if !UNITY_EDITOR
        private void OnEnable()
        {
            if (_current == null)
            {
                _current = this;
            }
        }
#endif
    }
}
