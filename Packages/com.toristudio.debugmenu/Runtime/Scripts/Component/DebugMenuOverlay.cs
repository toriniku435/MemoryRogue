#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.InputSystem;

namespace ToriStudio.DebugMenu
{
    /// <summary>
    /// デバッグパネルの入力と描画（ゲームの UI に混ぜないよう IMGUI）。0707 のキー入力か、隅のタップで表示を切り替える。
    /// 隅のタップは Input System のポインターから直接読むので、そこにあるゲームのボタンも押される。
    /// </summary>
    internal sealed class DebugMenuOverlay : MonoBehaviour
    {
        private const string ToggleSequence = "0707";

        private const float ReferenceHeight = 1080f;
        private const float PanelWidth = 420f;
        private const float RowSpacing = 8f;

        private const float CornerSizeRatio = 0.1f;
        private const float CornerSequenceDuration = 2f;

        private static readonly Key[] DigitKeys =
        {
            Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
            Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9,
        };

        private static readonly Key[] NumpadKeys =
        {
            Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
            Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9,
        };

        private readonly DebugCommandSequence _sequence = new DebugCommandSequence(ToggleSequence);
        private readonly DebugCommandSequence _cornerSequence = new DebugCommandSequence(
            ToggleSequence,
            CornerSequenceDuration);
        private DebugMenuService _service;
        private bool _isVisible;
        private GUIStyle _buttonStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _fieldStyle;

        public static DebugMenuOverlay Create(Transform parent, DebugMenuService service)
        {
            var go = new GameObject(nameof(DebugMenuOverlay));
            go.transform.SetParent(parent, false);
            var overlay = go.AddComponent<DebugMenuOverlay>();
            overlay._service = service;
            return overlay;
        }

        private void Update()
        {
            ReadCornerTap();
            ReadDigitKeys();
        }

        private void ReadCornerTap()
        {
            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            var position = pointer.position.ReadValue();
            char corner = DebugScreenCorner.Of(position.x, position.y, Screen.width, Screen.height, CornerSizeRatio);
            if (_cornerSequence.Input(corner, Time.unscaledTime))
            {
                Toggle();
            }
        }

        private void ReadDigitKeys()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (_isVisible && GUIUtility.keyboardControl != 0) return;

            for (int i = 0; i < DigitKeys.Length; i++)
            {
                if (!keyboard[DigitKeys[i]].wasPressedThisFrame && !keyboard[NumpadKeys[i]].wasPressedThisFrame) continue;
                if (_sequence.Input((char)('0' + i)))
                {
                    Toggle();
                }
            }
        }

        private void Toggle()
        {
            _isVisible = !_isVisible;
            // 隠すときは入力欄から抜けておく（抜けないまま隠すと、次に開くまで 0707 が数えられない）
            if (!_isVisible)
            {
                GUIUtility.keyboardControl = 0;
            }
        }

        private void OnGUI()
        {
            if (!_isVisible || _service == null) return;

            float scale = Screen.height / ReferenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            EnsureStyles();

            var entries = _service.Snapshot();
            float height = 60f + Mathf.Max(1, entries.Length) * (DebugMenuEntry.RowHeight + RowSpacing);
            var panel = new Rect(24f, 140f, PanelWidth, height);

            // パネルの外をクリックしたら入力欄から抜ける（抜けないと 0707 で隠せなくなる）
            if (Event.current.type == EventType.MouseDown && !panel.Contains(Event.current.mousePosition))
            {
                GUIUtility.keyboardControl = 0;
            }

            GUILayout.BeginArea(panel, GUI.skin.box);
            GUILayout.Label("DEBUG  (0707 / TL TR TL TR)", _labelStyle);

            if (entries.Length == 0)
            {
                GUILayout.Label("no commands in this scene", _labelStyle);
            }

            foreach (var entry in entries)
            {
                if (entry.Draw(_buttonStyle, _fieldStyle))
                {
                    GUIUtility.keyboardControl = 0;
                }
            }

            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (_buttonStyle != null) return;
            _buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
            _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 20 };
            _fieldStyle = new GUIStyle(GUI.skin.textField) { fontSize = 26, alignment = TextAnchor.MiddleRight };
        }
    }
}
#endif
