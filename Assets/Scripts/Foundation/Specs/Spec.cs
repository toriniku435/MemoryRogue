using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Foundation.Specs
{
    /// <summary>
    /// アセットに保存する「型の ID と値」。どの型を作るかは ID で引き（SpecRegistry）、値は int とアセット参照の並びで持つ。
    /// 型名を保存しないので、クラスの改名や namespace の移動でデータが壊れない。値の並び方は型のコンストラクタが決める
    /// </summary>
    [Serializable]
    public sealed class Spec
    {
        [SerializeField] private string _id;
        [SerializeField] private int[] _values;
        [SerializeField] private Object[] _assets;

        public string Id => _id;
        public int[] Values => _values ?? Array.Empty<int>();
        public Object[] Assets => _assets ?? Array.Empty<Object>();
        public bool IsEmpty => string.IsNullOrEmpty(_id);

        public Spec(string id, int[] values = null, Object[] assets = null)
        {
            _id = id;
            _values = values ?? Array.Empty<int>();
            _assets = assets ?? Array.Empty<Object>();
        }
    }
}
