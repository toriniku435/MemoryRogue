using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// ゲームの ScriptableObject を1か所で見て編集するウインドウ（Tools > Game Data）。左にカテゴリ、中にアセットの一覧、右に詳細。
    /// 詳細は InspectorElement で描くので、専用の Inspector や PropertyDrawer（SpecDrawer など）がそのまま使える。
    /// 型ごとの表示（説明文など）は GameDataPanelExtension を継いで Inspector の上に足す。
    /// 新規作成・削除とカタログへの追加もここから（GameDataAssetFactory / GameDataAssetRemover / GameDataCatalogHelper）。
    /// </summary>
    internal sealed class GameDataWindow : EditorWindow
    {
        private const float CategoryPaneWidth = 160f;
        private const float AssetPaneWidth = 240f;
        private const string DefaultLocale = "ja";

        // ドメインのリロードやウインドウを開き直しても、選んでいたものに戻す
        [SerializeField] private string _selectedCategory;
        [SerializeField] private string _selectedAssetGuid;
        [SerializeField] private string _locale = DefaultLocale;

        private List<GameDataCategory> _categories = new();
        // 差し替えたフィールドの折り畳みは、閉じたものだけ覚える（既定は開いている）
        private static readonly HashSet<string> CollapsedFields = new();

        private List<ScriptableObject> _assets = new();
        private List<ScriptableObject> _filteredAssets = new();
        private GameDataCategory _category;
        private List<GameDataPanelExtension> _extensions;

        private ListView _categoryList;
        private ListView _assetList;
        private ToolbarSearchField _searchField;
        private Label _detailTitle;
        private Label _detailPath;
        private VisualElement _detailHeader;
        private VisualElement _catalogRows;
        private DropdownField _localeField;
        private GameDataFontScaler _fontScaler;
        private ScrollView _detailScroll;

        [MenuItem("Tools/Game Data")]
        internal static void Open()
        {
            var window = GetWindow<GameDataWindow>();
            window.titleContent = new GUIContent("Game Data");
            window.minSize = new Vector2(720f, 360f);
        }

        private void CreateGUI()
        {
            var root = new TwoPaneSplitView(0, CategoryPaneWidth, TwoPaneSplitViewOrientation.Horizontal);
            rootVisualElement.Add(root);

            _categoryList = new ListView
            {
                fixedItemHeight = 24f,
                selectionType = SelectionType.Single,
                makeItem = MakeCategoryItem,
                bindItem = (element, index) => ((Label)element).text = _categories[index].Label,
            };
            _categoryList.selectionChanged += _ => SelectCategory(_categoryList.selectedIndex);
            // 一覧は縮んでよい。でないとスライダーがウインドウの下にはみ出す
            var categoryPane = new VisualElement();
            categoryPane.style.flexGrow = 1f;
            _categoryList.style.flexGrow = 1f;
            _categoryList.style.flexShrink = 1f;
            _categoryList.style.minHeight = 0f;
            categoryPane.Add(_categoryList);
            categoryPane.Add(CreateFontScaleSlider());
            root.Add(categoryPane);

            var assetSplit = new TwoPaneSplitView(0, AssetPaneWidth, TwoPaneSplitViewOrientation.Horizontal);
            root.Add(assetSplit);
            assetSplit.Add(CreateAssetPane());
            assetSplit.Add(CreateDetailPane());

            ReloadCategories();
        }

        private void OnProjectChange()
        {
            if (_categoryList == null) return;
            ReloadAssets();
        }

        private VisualElement CreateAssetPane()
        {
            var pane = new VisualElement();
            var toolbar = new Toolbar();
            _searchField = new ToolbarSearchField();
            _searchField.style.width = StyleKeyword.Auto;
            _searchField.style.flexGrow = 1f;
            _searchField.style.flexShrink = 1f;
            _searchField.RegisterValueChangedCallback(_ => ApplyFilter());
            toolbar.Add(_searchField);
            toolbar.Add(new ToolbarButton(OnCreateClicked) { text = "＋ 新規作成" });
            pane.Add(toolbar);

            _assetList = new ListView
            {
                fixedItemHeight = 22f,
                selectionType = SelectionType.Single,
                makeItem = MakeAssetItem,
                bindItem = BindAssetItem,
            };
            _assetList.style.flexGrow = 1f;
            _assetList.selectionChanged += _ => ShowAsset(_assetList.selectedItem as ScriptableObject);
            pane.Add(_assetList);
            return pane;
        }

        private VisualElement CreateDetailPane()
        {
            var pane = new VisualElement();
            _detailHeader = new VisualElement();
            _detailHeader.style.flexDirection = FlexDirection.Row;
            _detailHeader.style.alignItems = Align.Center;
            _detailHeader.style.paddingLeft = 6f;
            _detailHeader.style.paddingRight = 6f;
            _detailHeader.style.paddingTop = 4f;
            _detailHeader.style.paddingBottom = 4f;
            _detailHeader.style.borderBottomWidth = 1f;
            _detailHeader.style.borderBottomColor = new Color(0f, 0f, 0f, 0.3f);

            var titles = new VisualElement();
            titles.style.flexGrow = 1f;
            titles.style.flexShrink = 1f;
            titles.style.minWidth = 0f;
            titles.style.overflow = Overflow.Hidden;
            _detailTitle = new Label();
            _detailTitle.style.unityFontStyleAndWeight = FontStyle.Bold;
            _detailTitle.style.fontSize = 14f;
            _detailPath = new Label();
            _detailPath.style.opacity = 0.6f;
            _detailPath.style.textOverflow = TextOverflow.Ellipsis;
            _detailPath.style.whiteSpace = WhiteSpace.NoWrap;
            titles.Add(_detailTitle);
            titles.Add(_detailPath);
            _detailHeader.Add(titles);
            _localeField = CreateLocaleField();
            _detailHeader.Add(_localeField);
            _detailHeader.Add(new Button(PingSelected) { text = "Project で表示" });
            _detailHeader.Add(new Button(DeleteSelected) { text = "削除" });
            pane.Add(_detailHeader);

            _catalogRows = new VisualElement();
            pane.Add(_catalogRows);

            _detailScroll = new ScrollView(ScrollViewMode.Vertical);
            _detailScroll.style.flexGrow = 1f;
            _detailScroll.contentContainer.style.paddingLeft = 6f;
            _detailScroll.contentContainer.style.paddingRight = 6f;
            pane.Add(_detailScroll);
            return pane;
        }

        private VisualElement CreateFontScaleSlider()
        {
            _fontScaler = new GameDataFontScaler(rootVisualElement);
            var slider = new SliderInt(
                $"文字 {Mathf.RoundToInt(_fontScaler.Scale * 100)}%",
                Mathf.RoundToInt(GameDataFontScaler.Min * 10),
                Mathf.RoundToInt(GameDataFontScaler.Max * 10))
            {
                value = Mathf.RoundToInt(_fontScaler.Scale * 10),
            };
            slider.labelElement.style.minWidth = 64f;
            slider.style.marginLeft = 6f;
            slider.style.marginRight = 6f;
            slider.style.marginBottom = 4f;
            slider.style.flexShrink = 0f;
            slider.RegisterValueChangedCallback(change =>
            {
                _fontScaler.SetScale(change.newValue / 10f);
                slider.label = $"文字 {change.newValue * 10}%";
            });
            return slider;
        }

        private DropdownField CreateLocaleField()
        {
            List<string> codes = GameDataLocalizedText.LocaleCodes();
            if (!codes.Contains(_locale))
            {
                _locale = codes.Contains(DefaultLocale) ? DefaultLocale : codes.FirstOrDefault();
            }
            var field = new DropdownField(codes, _locale);
            field.style.width = 56f;
            field.tooltip = "説明文などを表示する言語";
            field.RegisterValueChangedCallback(change =>
            {
                _locale = change.newValue;
                ShowAsset(_assetList.selectedItem as ScriptableObject);
            });
            return field;
        }

        private VisualElement MakeCategoryItem()
        {
            var label = new Label();
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.paddingLeft = 8f;
            return label;
        }

        private VisualElement MakeAssetItem()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.paddingLeft = 6f;
            var name = new Label { name = "name" };
            name.style.flexGrow = 1f;
            var type = new Label { name = "type" };
            type.style.opacity = 0.5f;
            type.style.paddingRight = 6f;
            row.Add(name);
            row.Add(type);
            return row;
        }

        // 型が混ざるカテゴリ（バランス・カタログ）だけ、行に型の名前を添える
        private void BindAssetItem(VisualElement element, int index)
        {
            ScriptableObject asset = _filteredAssets[index];
            element.Q<Label>("name").text = GameDataCategory.DisplayNameOf(asset);
            var type = element.Q<Label>("type");
            type.text = _category != null && _category.Types.Count > 1 ? asset.GetType().Name : string.Empty;
            element.tooltip = AssetDatabase.GetAssetPath(asset);
        }

        private void ReloadCategories()
        {
            _categories = GameDataCategory.FindAll();
            _categoryList.itemsSource = _categories;
            _categoryList.Rebuild();

            int index = Math.Max(0, _categories.FindIndex(category => category.Label == _selectedCategory));
            if (_categories.Count == 0)
            {
                ShowAsset(null);
                return;
            }
            _categoryList.SetSelectionWithoutNotify(new[] { index });
            SelectCategory(index);
        }

        private void SelectCategory(int index)
        {
            if (index < 0 || index >= _categories.Count) return;
            GameDataCategory category = _categories[index];
            if (_category != category)
            {
                _searchField.SetValueWithoutNotify(string.Empty);
            }
            _category = category;
            _selectedCategory = category.Label;
            ReloadAssets();
        }

        private void ReloadAssets()
        {
            if (_category == null) return;
            _assets = _category.LoadAssets();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string query = _searchField.value?.Trim() ?? string.Empty;
            _filteredAssets = string.IsNullOrEmpty(query)
                ? _assets
                : _assets.Where(asset => GameDataCategory.DisplayNameOf(asset).IndexOf(
                    query,
                    StringComparison.OrdinalIgnoreCase) >= 0
                    || asset.GetType().Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            _assetList.itemsSource = _filteredAssets;
            _assetList.Rebuild();

            int index = _filteredAssets.FindIndex(asset => GuidOf(asset) == _selectedAssetGuid);
            if (index < 0 && _filteredAssets.Count > 0)
            {
                index = 0;
            }
            if (index < 0)
            {
                ShowAsset(null);
                return;
            }
            _assetList.SetSelectionWithoutNotify(new[] { index });
            _assetList.ScrollToItem(index);
            ShowAsset(_filteredAssets[index]);
        }

        private void ShowAsset(ScriptableObject asset)
        {
            _detailScroll.Clear();
            _catalogRows.Clear();
            _detailHeader.style.display = asset != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (asset == null) return;

            _selectedAssetGuid = GuidOf(asset);
            _detailTitle.text = $"{GameDataCategory.DisplayNameOf(asset)}  ({asset.GetType().Name})";
            _detailPath.text = AssetDatabase.GetAssetPath(asset);
            List<GameDataPanelExtension> extensions = AddExtensions(asset);
            var inspector = new InspectorElement(asset);
            _detailScroll.Add(inspector);
            ReplaceFields(inspector, asset, extensions);
            ShowCatalogRows(asset);
        }

        // 値が変わるたびに拡張の表示を作り直す（ダメージを変えると説明文の数字も変わる）
        private List<GameDataPanelExtension> AddExtensions(ScriptableObject asset)
        {
            _extensions ??= TypeCache.GetTypesDerivedFrom<GameDataPanelExtension>()
                .Where(type => !type.IsAbstract && !type.IsGenericTypeDefinition)
                .Select(type => (GameDataPanelExtension)Activator.CreateInstance(type))
                .ToList();
            var matched = _extensions.Where(extension => extension.TargetType.IsInstanceOfType(asset)).ToList();
            _localeField.style.display = matched.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (matched.Count == 0) return matched;

            var area = new VisualElement();
            void Rebuild()
            {
                area.Clear();
                foreach (var extension in matched)
                {
                    VisualElement panel = extension.Create(asset, _locale);
                    if (panel != null)
                    {
                        area.Add(panel);
                    }
                }
            }
            Rebuild();
            area.TrackSerializedObjectValue(new SerializedObject(asset), _ => Rebuild());

            // テキストを書き換えたら表示も作り直す。ただし中の文字欄に入っている間は、離れるまで待つ（隣の欄へ移ったときにフォーカスを奪わない）
            bool pending = false;
            bool IsTyping() => area.panel?.focusController.focusedElement is VisualElement focused
                && focused.GetFirstAncestorOfType<TextField>() is { } typing && area.Contains(typing);
            void RequestRebuild()
            {
                pending = true;
                area.schedule.Execute(() =>
                {
                    if (!pending || IsTyping()) return;
                    pending = false;
                    Rebuild();
                });
            }
            area.RegisterCallback<FocusOutEvent>(_ =>
            {
                if (pending)
                {
                    RequestRebuild();
                }
            });
            area.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                GameDataLocalizedText.Changed += RequestRebuild;
                Undo.undoRedoPerformed += RequestRebuild;
            });
            area.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                GameDataLocalizedText.Changed -= RequestRebuild;
                Undo.undoRedoPerformed -= RequestRebuild;
            });
            _detailScroll.Add(area);
            return matched;
        }

        // InspectorElement はフィールドを後から（バインドのときに）作り、作り直すこともあるので、見つかるまで・作り直されたら差し替え直す
        private void ReplaceFields(
            InspectorElement inspector,
            ScriptableObject asset,
            List<GameDataPanelExtension> extensions)
        {
            var targets = extensions.SelectMany(extension => extension.ReplacedProperties.Select(path => (extension, path))).ToList();
            if (targets.Count == 0) return;
            inspector.schedule.Execute(() =>
            {
                foreach (var (extension, path) in targets)
                {
                    PropertyField field = inspector.Query<PropertyField>().Where(candidate => candidate.bindingPath == path).First();
                    if (field == null || field.style.display == DisplayStyle.None) continue;
                    field.parent.Q(FieldFoldoutName(path))?.RemoveFromHierarchy();
                    field.style.display = DisplayStyle.None;
                    field.parent.Insert(field.parent.IndexOf(field) + 1, CreateFieldFoldout(extension, asset, path));
                }
            }).Every(200);
        }

        private VisualElement CreateFieldFoldout(GameDataPanelExtension extension, ScriptableObject asset, string path)
        {
            var serialized = new SerializedObject(asset);
            VisualElement container;
            Action<string> setTitle;
            if (extension.FoldsReplacedFields)
            {
                var foldout = new Foldout { value = !CollapsedFields.Contains(path) };
                // 中のトグルの ChangeEvent も上がってくるので、折り畳み自身のものだけを見る
                foldout.RegisterValueChangedCallback(change =>
                {
                    if (change.target != foldout) return;
                    if (change.newValue)
                    {
                        CollapsedFields.Remove(path);
                    }
                    else
                    {
                        CollapsedFields.Add(path);
                    }
                });
                container = foldout;
                setTitle = text => foldout.text = text;
            }
            else
            {
                container = new VisualElement();
                var title = new Label();
                title.style.unityFontStyleAndWeight = FontStyle.Bold;
                title.style.marginBottom = 2f;
                container.Add(title);
                setTitle = text => title.text = text;
            }
            container.name = FieldFoldoutName(path);
            container.style.marginTop = 2f;
            container.style.marginBottom = 4f;

            var content = new VisualElement();
            void Rebuild()
            {
                serialized.Update();
                SerializedProperty property = serialized.FindProperty(path);
                setTitle.Invoke(property.isArray ? $"{property.displayName}（{property.arraySize}）" : property.displayName);
                content.Clear();
                VisualElement editor = extension.CreateField(asset, path, _locale);
                if (editor != null)
                {
                    content.Add(editor);
                }
            }
            Rebuild();
            // 中の文字欄に入力している間は作り直さない（作り直すと入力中の欄が消えて、1文字ごとにフォーカスが外れる）
            container.TrackSerializedObjectValue(serialized, _ =>
            {
                if (container.panel?.focusController.focusedElement is VisualElement focused
                    && focused.GetFirstAncestorOfType<TextField>() is { } typing && content.Contains(typing)) return;
                Rebuild();
            });
            container.Add(content);
            return container;
        }

        private string FieldFoldoutName(string path)
        {
            return "game-data-field-" + path;
        }

        // 載せるべきカタログに載っていないときだけ、知らせて追加ボタンを出す
        private void ShowCatalogRows(ScriptableObject asset)
        {
            _catalogRows.Clear();
            foreach (var catalog in GameDataCatalogHelper.CatalogsFor(asset))
            {
                if (GameDataCatalogHelper.Contains(catalog, asset)) continue;
                var row = new HelpBox($"{catalog.name} に載っていません。載せないとセーブの再開や戦闘で見つかりません。", HelpBoxMessageType.Warning);
                row.Add(new Button(() =>
                {
                    GameDataCatalogHelper.Add(catalog, asset);
                    ShowCatalogRows(asset);
                }) { text = "追加" });
                _catalogRows.Add(row);
            }
        }

        // 作れる型が1つならすぐ作り、複数（バランス・単体起動データなど）なら型を選ばせる
        private void OnCreateClicked()
        {
            if (_category == null) return;
            List<Type> types = _category.CreatableTypes();
            if (types.Count == 1)
            {
                CreateAsset(types[0]);
                return;
            }
            var menu = new GenericMenu();
            foreach (Type type in types)
            {
                menu.AddItem(new GUIContent(type.Name), false, () => CreateAsset(type));
            }
            menu.ShowAsContext();
        }

        private void CreateAsset(Type type)
        {
            ScriptableObject asset = GameDataAssetFactory.Create(type, _assets);
            if (asset == null) return;
            _selectedAssetGuid = GuidOf(asset);
            _searchField.SetValueWithoutNotify(string.Empty);
            ReloadAssets();
        }

        private void PingSelected()
        {
            if (_assetList.selectedItem is not ScriptableObject asset) return;
            EditorGUIUtility.PingObject(asset);
            Selection.activeObject = asset;
        }

        // 消したら、一覧で1つ上のものを選び直す
        private void DeleteSelected()
        {
            if (_assetList.selectedItem is not ScriptableObject asset) return;
            int index = _filteredAssets.IndexOf(asset);
            if (!GameDataAssetRemover.ConfirmAndDelete(asset)) return;
            ScriptableObject next = _filteredAssets.Where(other => other != asset).ElementAtOrDefault(Math.Max(
                0,
                index - 1));
            _selectedAssetGuid = next != null ? GuidOf(next) : null;
            ReloadAssets();
        }

        private string GuidOf(ScriptableObject asset)
        {
            return AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));
        }
    }
}
