using System;
using UnityEngine;

namespace ToriStudio.LocalData
{
    /// <summary>
    /// リポジトリの既定の読み書き（JsonUtility）。壊れた中身は例外にせず、警告を出して読めなかった扱いにする。
    /// </summary>
    public static class LocalDataJson
    {
        public static bool TryFromJson<T>(string text, string name, out T data) where T : class
        {
            try
            {
                data = JsonUtility.FromJson<T>(text);
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning($"保存データが読めません（{name}、壊れている）: {e.Message}");
                data = null;
            }
            return data != null;
        }
    }
}
