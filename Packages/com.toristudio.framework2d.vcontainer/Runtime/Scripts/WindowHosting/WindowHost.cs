using UnityEngine;
using ToriStudio.WindowHosting;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// IWindowHost をウインドウのパッケージにつなぐ。根のスコープに登録する
    /// </summary>
    public sealed class WindowHost : IWindowHost
    {
        private readonly WindowHostingFacade _facade;

        public WindowHost(WindowHostingFacade facade)
        {
            _facade = facade;
        }

        public WindowHandler<TShowData> Create<TShowData>(
            WindowInitData<TShowData> data,
            Transform parent) where TShowData : WindowShowData
        {
            return _facade.Create(data, parent);
        }
    }
}
