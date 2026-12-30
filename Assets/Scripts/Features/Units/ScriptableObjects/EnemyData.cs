using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.GameData;
using ToriStudio.MemoryRogue.Foundation.MasterData;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Units
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/EnemyData")]
    [DataCategory("敵", 20)]
    /// <summary>
    /// 敵1種類のデータ（HP、行動回数、カード、Picker、最初からの状態効果、見た目）。名前と特徴は _id をキーにテーブルから引く。
    /// アセットの値の崩れ（空欄、min > max）は PickCards などで吸収し、呼ぶ側はそのまま使える。
    /// </summary>
    public class EnemyData : GameDataAsset, IMasterData
    {
        [SerializeField] private string _id;
        [SerializeField][Min(1)] private int _maxHp;

        // 未設定ならシーンに置いてある絵がそのまま使われる
        [SerializeField] private Sprite _portrait;

        // このアセットはマスターデータとして常駐するので、直接参照すると全部の敵のコマが常駐する。
        // だから直接は参照せず、使う画面が AssetLoader で読む。未設定なら _portrait の1枚絵のまま
        [SerializeField] private AssetReferenceT<UnitVisualDefinition> _visual;

        // 敵はスタミナを持たず、1ターンの行動回数で行動量を決める
        [SerializeField][Min(0)] private int _minActionCount;
        [SerializeField][Min(0)] private int _maxActionCount;

        [SerializeField] private CardData[] _cards;
        [SerializeField][SpecOf(typeof(IEnemyCardPicker))] private Spec _cardPickerSpec;

        [SerializeField][SpecOf(typeof(IStatusEffect))] private Spec[] _initialStatusEffects;

        [NonSerialized] private IEnemyCardPicker _cardPicker;

        public string Id => _id;
        public int MaxHp => _maxHp;
        public Sprite Portrait => _portrait;
        public AssetReferenceT<UnitVisualDefinition> Visual => _visual;
        public int MinActionCount => _minActionCount;
        public int MaxActionCount => _maxActionCount;
        public IReadOnlyList<CardData> Cards => _cards;

        // 毎回生成するので、戦闘中の値の変化がアセット側に残ることはない
        public IReadOnlyList<IStatusEffect> CreateInitialStatusEffects()
        {
            if (_initialStatusEffects == null)
            {
                return Array.Empty<IStatusEffect>();
            }

            var effects = new List<IStatusEffect>();
            foreach (var spec in _initialStatusEffects)
            {
                var effect = SpecRegistry.Create<IStatusEffect>(spec);
                if (effect != null)
                {
                    effects.Add(effect);
                }
            }

            return effects;
        }

        public override void AddAssetReferences(AssetReferenceList list)
        {
            list.Add(_visual);
        }

        // Picker が未設定でも呼び出し側がそのまま foreach できるよう、空を返す
        public IReadOnlyList<CardData> PickCards(EnemyPickContext context = default)
        {
            _cardPicker ??= SpecRegistry.Create<IEnemyCardPicker>(_cardPickerSpec);
            if (_cardPicker == null || _cards == null)
            {
                return Array.Empty<CardData>();
            }

            // Inspector で空欄のままの要素を Picker 側に持ち込ませない
            var candidates = new List<CardData>();
            foreach (var card in _cards)
            {
                if (card != null)
                {
                    candidates.Add(card);
                }
            }

            // min > max のまま保存されていても各 Picker が破綻しないよう、ここで整えてから渡す
            int min = Mathf.Min(_minActionCount, _maxActionCount);
            return _cardPicker.Pick(candidates, min, _maxActionCount, context) ?? Array.Empty<CardData>();
        }

        private void OnValidate()
        {
            _cardPicker = null;

            // Inspector 上で min > max にならないように寄せる
            if (_maxActionCount < _minActionCount)
            {
                _maxActionCount = _minActionCount;
            }
        }
    }
}
