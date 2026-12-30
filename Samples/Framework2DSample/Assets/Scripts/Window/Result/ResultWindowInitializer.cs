using UnityEngine;
using ToriStudio.WindowHosting;

namespace Framework2DSample
{
    /// <summary>
    /// 結果のウインドウの組み立て（ResultWindow.prefab の根）。Presenter を作るだけで、初期化と最初に隠すことは基底がする
    /// </summary>
    public sealed class ResultWindowInitializer : WindowInitializerBase<ResultWindowInitData, ResultWindowPresenter>
    {
        [SerializeField] private ResultWindowView _view;

        protected override ResultWindowPresenter Initialize(ResultWindowInitData data)
        {
            return new ResultWindowPresenter(_view, data);
        }
    }
}
