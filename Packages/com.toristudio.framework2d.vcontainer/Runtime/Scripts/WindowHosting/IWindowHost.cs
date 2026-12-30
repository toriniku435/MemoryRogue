using UnityEngine;
using ToriStudio.WindowHosting;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// ウインドウを作る。シーンの UseCase / Presenter / Service はこれだけを知り、ウインドウのパッケージ（WindowHostingFacade）を直接は呼ばない。
    /// 作ったハンドラの片付けと揃うのを待つのは作った側（ふつうは WindowServiceBase）
    /// </summary>
    public interface IWindowHost
    {
        WindowHandler<TShowData> Create<TShowData>(
            WindowInitData<TShowData> data,
            Transform parent) where TShowData : WindowShowData;
    }
}
