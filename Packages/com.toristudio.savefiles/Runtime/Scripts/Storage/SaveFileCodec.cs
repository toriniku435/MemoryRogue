using System;
using System.IO;
using UnityEngine;

namespace ToriStudio.SaveFiles
{
    /// <summary>
    /// SaveCipher で暗号化して書き、復号して読む（SaveFilesFacade の中で使う）。
    /// 失敗は例外にせず、ログに出す。
    /// </summary>
    internal sealed class SaveFileCodec
    {
        private readonly SaveFileStorage _storage;
        private readonly SaveCipher _cipher;

        public SaveFileCodec(SaveFileStorage storage, SaveCipher cipher)
        {
            _storage = storage;
            _cipher = cipher;
        }

        public void Write(string fileName, string json)
        {
            try
            {
                _storage.WriteBytesAtomic(fileName, _cipher.Encrypt(json));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogError($"セーブに失敗しました（{fileName}）: {e.Message}");
            }
        }

        // 書き換えられた・壊れたファイルは読まない（エラーをログに出す）
        public bool TryReadJson(string fileName, out string json)
        {
            json = null;
            if (!_storage.TryReadBytes(fileName, out var data)) return false;
            if (_cipher.TryDecrypt(data, out json)) return true;
            Debug.LogError($"セーブデータ {fileName} が書き換えられているか壊れているため、読み込みません");
            return false;
        }
    }
}
