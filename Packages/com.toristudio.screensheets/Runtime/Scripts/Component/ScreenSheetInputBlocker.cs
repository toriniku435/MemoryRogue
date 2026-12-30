using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 背面のシートの入力を止める Raycaster。blockBehindInput のシートが開いている間、そのシートの最初のランタイムレイヤーで画面全体の当たりを返す。
    /// EventSystem は当たりを SortingLayer 順に並べて一番上だけに送るので、下のシートが選ばれなくなる（uGUI の実装頼み。PlayMode テストが確かめる）。
    /// </summary>
    internal sealed class ScreenSheetInputBlocker : BaseRaycaster
    {
        private Camera _camera;
        private Func<int> _getFloorLayer;

        public override Camera eventCamera => _camera;

        // getFloorLayer: 画面全体の当たりを置く SortingLayer の ID。止めていなければ 0
        internal void Initialize(Camera camera, Func<int> getFloorLayer)
        {
            _camera = camera;
            _getFloorLayer = getFloorLayer;
        }

        public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
        {
            if (_getFloorLayer == null) return;
            int floorLayer = _getFloorLayer.Invoke();
            if (floorLayer == 0) return;

            resultAppendList.Add(new RaycastResult
            {
                gameObject = gameObject,
                module = this,
                distance = 0f,
                index = resultAppendList.Count,
                sortingLayer = floorLayer,
                sortingOrder = int.MinValue,
                screenPosition = eventData.position,
            });
        }
    }
}
