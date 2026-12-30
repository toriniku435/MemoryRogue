using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>
    /// Project Settings > Screen Sheet。層の編集は「適用」で確定する（打っている途中の名前で SortingLayer を作り直さないため）。
    /// シートの数は入力を確定したとき、ポストプロセスの既定は変えたときにすぐ反映する。
    /// </summary>
    internal static class ScreenSheetSettingsProvider
    {
        internal const string Path = "Project/Screen Sheet";

        /// <summary>
        /// 設定ページで編集中の、テンプレートのレイヤー1行。
        /// </summary>
        private sealed class Row
        {
            public string Name;
            public int Id;
        }

        private static ScreenSheetSettings _settings;
        private static SerializedObject _serialized;
        private static List<Row> _rows;
        private static ReorderableList _list;

        [SettingsProvider]
        private static SettingsProvider Create()
        {
            return new SettingsProvider(Path, SettingsScope.Project)
            {
                label = "Screen Sheet",
                activateHandler = (_, __) => Load(),
                guiHandler = _ => OnGUI(),
                keywords = new[] { "ScreenSheet", "Sorting Layer", "Sheet" },
            };
        }

        private static void Load()
        {
            _settings = ScreenSheetSettingsStore.Get();
            _serialized = _settings != null ? new SerializedObject(_settings) : null;
            _rows = _settings != null
                ? _settings.SheetLayers.Select((id, i) => new Row { Id = id, Name = i < _settings.SheetLayerNames.Length ? _settings.SheetLayerNames[i] : "" }).ToList()
                : new List<Row>();
            _list = new ReorderableList(_rows, typeof(Row), true, true, true, true)
            {
                drawHeaderCallback = rect => EditorGUI.LabelField(rect, "層（奥から手前の順）"),
                drawElementCallback = (rect, index, _, __) =>
                {
                    rect.height = EditorGUIUtility.singleLineHeight;
                    rect.y += 1;
                    _rows[index].Name = EditorGUI.TextField(rect, _rows[index].Name);
                },
                onAddCallback = list => _rows.Add(new Row { Name = "", Id = 0 }),
            };
        }

        private static void OnGUI()
        {
            if (_settings == null || _list == null)
            {
                Load();
            }
            if (_settings == null)
            {
                EditorGUILayout.HelpBox("ScreenSheetSettings が登録されていません", MessageType.Warning);
                if (GUILayout.Button("既定の設定を作って登録"))
                {
                    ScreenSheetSortingLayerAutoSync.Run();
                    Load();
                }
                return;
            }

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ObjectField("設定アセット", _settings, typeof(ScreenSheetSettings), false);
            }
            EditorGUILayout.Space();

            DrawLayers();
            EditorGUILayout.Space();
            DrawSheetCount();
            EditorGUILayout.Space();
            DrawPostProcess();
            EditorGUILayout.Space();
            DrawStatus();
        }

        private static void DrawLayers()
        {
            EditorGUILayout.LabelField("層", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "アセットで使う SortingLayer です。名前を変えても、付けたアセットは ID で繋がったままです。消した層を付けたアセットは参照先を失います。",
                MessageType.None);
            _list.DoLayoutList();

            string error = Validate();
            bool dirty = IsLayersDirty();
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(!dirty))
                {
                    if (GUILayout.Button("元に戻す", GUILayout.Width(100)))
                    {
                        Load();
                    }
                }
                using (new EditorGUI.DisabledScope(!dirty || error != null))
                {
                    if (GUILayout.Button("適用", GUILayout.Width(100)))
                    {
                        ApplyLayers();
                    }
                }
            }
        }

        private static string Validate()
        {
            if (_rows.Count == 0) return "層が1つもありません";
            foreach (var row in _rows)
            {
                if (string.IsNullOrWhiteSpace(row.Name)) return "名前が空の層があります";
                if (row.Name == ScreenSheetSortingLayerPlanner.DefaultLayerName) return "Default は層にできません";
                if (SortingLayerNameHelper.IsRuntimeName(row.Name)) return "Runtime_ で始まる名前はランタイムレイヤー用です";
            }
            var duplicate = _rows.GroupBy(r => r.Name).FirstOrDefault(g => g.Count() > 1);
            return duplicate != null ? $"{duplicate.Key} が重複しています" : null;
        }

        private static bool IsLayersDirty()
        {
            return !_rows.Select(r => r.Id).SequenceEqual(_settings.SheetLayers)
                || !_rows.Select(r => r.Name).SequenceEqual(_settings.SheetLayerNames);
        }

        private static void ApplyLayers()
        {
            var removed = _settings.SheetLayers.Select((id, i) => (id, name: _settings.SheetLayerNames[i]))
                .Where(layer => _rows.All(r => r.Id != layer.id)).Select(layer => layer.name).ToList();
            if (removed.Count > 0 && !EditorUtility.DisplayDialog(
                "Screen Sheet",
                $"層 {string.Join(", ", removed)} を消します。この層を付けたアセットは参照先を失います。",
                "消す",
                "キャンセル"))
            {
                return;
            }

            foreach (var row in _rows.Where(r => r.Id == 0))
            {
                row.Id = (int)ScreenSheetSortingLayerSync.NewTemplateId(_rows.Select(r => (uint)r.Id));
            }
            ScreenSheetSettingsStore.SetLayers(
                _settings,
                _rows.Select(r => r.Name.Trim()).ToArray(),
                _rows.Select(r => r.Id).ToArray());
            ScreenSheetSortingLayerAutoSync.Run();
            Load();
        }

        private static void DrawSheetCount()
        {
            EditorGUILayout.LabelField("シート", EditorStyles.boldLabel);
            int count = EditorGUILayout.DelayedIntField(
                new GUIContent("同時に持てるシートの数", "ランタイムレイヤーは 層の数 × この数 だけ作られる"),
                _settings.MaxSheetCount);
            if (count != _settings.MaxSheetCount && count >= 1)
            {
                ScreenSheetSettingsStore.SetMaxSheetCount(_settings, count);
                ScreenSheetSortingLayerAutoSync.Run();
            }
        }

        private static void DrawPostProcess()
        {
            _serialized.Update();
            EditorGUILayout.PropertyField(_serialized.FindProperty("_defaultVolumeProfile"));
            EditorGUILayout.PropertyField(_serialized.FindProperty("_defaultPostProcessUntilLayer"));
            EditorGUILayout.PropertyField(_serialized.FindProperty("_warmupProfile"));
            if (_serialized.ApplyModifiedProperties())
            {
                AssetDatabase.SaveAssetIfDirty(_settings);
            }
        }

        private static void DrawStatus()
        {
            EditorGUILayout.LabelField("Sorting Layer", EditorStyles.boldLabel);
            var changes = ScreenSheetSortingLayerSync.Inspect(_settings);
            if (changes.Any)
            {
                EditorGUILayout.HelpBox("Tags and Layers が設定と違います（エディタがすぐに設定どおりに戻します）", MessageType.Warning);
                if (GUILayout.Button("今すぐ設定どおりにする"))
                {
                    ScreenSheetSortingLayerAutoSync.Run();
                }
            }
            else
            {
                EditorGUILayout.HelpBox(
                    $"設定どおりです（層 {_settings.SheetLayers.Length}、ランタイムレイヤー {_settings.Layout.RuntimeCount}）。Tags and Layers で直接変えたものは戻されます。",
                    MessageType.Info);
            }
            if (GUILayout.Button("Tags and Layers を開く"))
            {
                SettingsService.OpenProjectSettings("Project/Tags and Layers");
            }
        }
    }
}
