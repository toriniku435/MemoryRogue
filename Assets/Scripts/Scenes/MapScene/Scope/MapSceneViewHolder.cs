using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.MapScene.Route;
using ToriStudio.MemoryRogue.MapScene.Tutorial;
using ToriStudio.MemoryRogue.MapScene.Windows;

namespace ToriStudio.MemoryRogue.MapScene.Scope
{
    /// <summary>
    /// マップのシーンに置いた View。モジュールごとのまとまり（RouteViews など）で持ち、スコープがまとまりごとに渡す。
    /// </summary>
    [Serializable]
    public sealed class MapSceneViewHolder : ViewHolderBase
    {
        [SerializeField] private RouteViews _route;
        [SerializeField] private MapWindowViews _windows;
        [SerializeField] private MapTutorialViews _tutorial;

        public RouteViews RouteViews => _route;
        public MapWindowViews WindowViews => _windows;
        public MapTutorialViews TutorialViews => _tutorial;
    }
}
