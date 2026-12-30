using UnityEngine;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 画面の単位（シーンやウインドウ）のルートに付ける。Activate すると開いた順の番号を持ち、配下の Renderer / Canvas / SortingGroup を
    /// その番号のランタイムレイヤーへ書き換える。Deactivate すると配下はテンプレートへ戻る。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScreenSheet : MonoBehaviour, IScreenSheetEntry
    {
        [SerializeField] private ScreenSheetOptions _options = new ScreenSheetOptions();

        private bool _isDestroying;
        private SortingLayerTargets _targets;
        public ScreenSheetOptions Options  => _options;
        bool IScreenSheetEntry.IsDestroyed => this == null;

        // 一番上のシートとして登録する（もう登録されていれば一番上へ移す）
        public void Activate()
        {
            _targets = SortingLayerRewriteHelper.Collect(transform);
            ScreenSheetFacade.Instance.Register(this);
        }

        // システムのシート（常に一番上）として登録する。ScreenSheetFacade が起動時に呼ぶ
        internal void ActivateAsSystem()
        {
            _targets = SortingLayerRewriteHelper.Collect(transform);
            ScreenSheetFacade.Instance.RegisterSystem(this);
        }

        // 登録を解除する。解除されると配下はテンプレートへ戻る
        public void Deactivate()
        {
            ScreenSheetFacade.Instance.Unregister(this);
        }

        // あとから配下に生成した target とその配下を書き換える対象に加え、今の番号のランタイムレイヤーへ書き換える。
        // 開く前なら、開いたときに取り直すので何もしない
        internal void ApplyTo(GameObject target)
        {
            if (target == null || _targets == null) return;
            var added = SortingLayerRewriteHelper.Collect(target.transform);
            _targets.AddRange(added);
            int index = ScreenSheetFacade.Instance.IndexOf(this);
            if (index != ScreenSheetConstant.NoIndex)
            {
                Rewrite(added, index);
            }
        }

        void IScreenSheetEntry.OnIndexChanged(int index)
        {
            if (_isDestroying || _targets == null) return;
            _targets.RemoveDestroyed();
            Rewrite(_targets, index);
        }

        private void Rewrite(SortingLayerTargets targets, int sheetIndex)
        {
            var facade = ScreenSheetFacade.Instance;
            SortingLayerRewriteHelper.Rewrite(targets, sheetIndex, facade.MapLayerId, facade.BindCanvas);
        }

        private void OnDestroy()
        {
            _isDestroying = true;
            Deactivate();
        }
    }
}
