using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ToriStudio.ScreenSheets.Tests.PlayMode
{
    /// <summary>
    /// 背面の入力の遮断は、EventSystem が当たりを SortingLayer の値で並べるという uGUI の実装に頼っている。
    /// その規則が変わると黙って効かなくなるので、実際に EventSystem.RaycastAll を通して確かめる。
    /// PlayMode なのは、Canvas の配置に1フレーム要るため。アプリの起動には頼らず、カメラ・ScreenSheetInputBlocker・ScreenSheetFacade を自分で作る。
    /// </summary>
    public sealed class ScreenSheetInputBlockerPlayModeTests
    {
        private readonly List<GameObject> _created = new List<GameObject>();

        private readonly List<ScreenSheet> _sheets = new List<ScreenSheet>();

        private Camera _camera;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            var facadeObject = new GameObject(
                "ScreenSheetFacade",
                typeof(Camera),
                typeof(ScreenSheetInputBlocker),
                typeof(ScreenSheetFacade));
            _created.Add(facadeObject);
            _camera = facadeObject.GetComponent<Camera>();
            var facade = facadeObject.GetComponent<ScreenSheetFacade>();
            typeof(ScreenSheetFacade)
                .GetField("_systemSheets", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(facade, new ScreenSheet[0]);
            facade.Initialize();
            if (EventSystem.current == null)
            {
                _created.Add(new GameObject("EventSystem", typeof(EventSystem)));
            }
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            // 破棄でシートは外れる（ScreenSheet.OnDestroy）
            foreach (var go in _created)
            {
                Object.Destroy(go);
            }
            _created.Clear();
            _sheets.Clear();
            yield return null;
        }

        [UnityTest]
        public IEnumerator ABlockingSheet_HidesTheSheetBelow()
        {
            var below = CreateSheet("Below", out var belowImage, withImage: true);
            var above = CreateSheet("Above", out _, withImage: false);
            below.Activate();
            above.Activate();
            yield return null;

            var top = TopHit();
            Assert.IsInstanceOf<ScreenSheetInputBlocker>(top.module, "下のシートの当たりが、入力を止める当たりより上に来ています");
            Assert.IsTrue(Hits().Exists(hit => hit.gameObject == belowImage), "下のシートの当たりが無い（テストの前提が崩れている）");
        }

        [UnityTest]
        public IEnumerator TheBlockingSheetItself_StaysAboveTheLid()
        {
            var below = CreateSheet("Below", out _, withImage: true);
            var above = CreateSheet("Above", out var aboveImage, withImage: true);
            below.Activate();
            above.Activate();
            yield return null;

            Assert.AreEqual(aboveImage, TopHit().gameObject, "入力を止めているシート自身の当たりが、入力を止める当たりより下に来ています");
        }

        [UnityTest]
        public IEnumerator ClosingTheBlockingSheet_RemovesTheLid()
        {
            var below = CreateSheet("Below", out var belowImage, withImage: true);
            var above = CreateSheet("Above", out _, withImage: false);
            below.Activate();
            above.Activate();
            yield return null;
            above.Deactivate();
            yield return null;

            Assert.AreEqual(belowImage, TopHit().gameObject, "入力を止める当たりが残っています");
        }

        private ScreenSheet CreateSheet(string name, out GameObject image, bool withImage)
        {
            var root = new GameObject(name);
            _created.Add(root);
            var sheet = root.AddComponent<ScreenSheet>();
            _sheets.Add(sheet);

            var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            // カメラを先に繋ぐ（Overlay の間は SortingLayer を入れても無視される）
            ScreenSheetFacade.Instance.BindCanvas(canvas);
            canvas.sortingLayerName = "Front";

            image = null;
            if (!withImage) return sheet;
            image = new GameObject("Image", typeof(RectTransform), typeof(Image));
            image.transform.SetParent(canvasObject.transform, false);
            var rect = (RectTransform)image.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return sheet;
        }

        private List<RaycastResult> Hits()
        {
            var pointer = new PointerEventData(EventSystem.current) { position = _camera.pixelRect.center };
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, results);
            return results;
        }

        private RaycastResult TopHit()
        {
            var hits = Hits();
            Assert.IsNotEmpty(hits, "何にも当たっていません");
            return hits[0];
        }
    }
}
