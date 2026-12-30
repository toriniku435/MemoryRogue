using System;
using UnityEngine;

namespace ToriStudio.SaveFiles
{
    /// <summary>
    /// セーブファイルの読み書きの窓口。1つのフォルダに、暗号化したファイルと平文のファイルを名前で読み書きする。
    /// 中身の形は知らない。書き込みの失敗は例外にせずログに出し、壊れた・書き換えられた暗号化ファイルは読まない。
    /// </summary>
    public sealed class SaveFilesFacade
    {
        private readonly SaveFileStorage _storage;
        private readonly SaveFileCodec _codec;

        public string Directory => _storage.Directory;

        public SaveFilesFacade(SaveFilesContext context)
        {
            _storage = new SaveFileStorage(context.Directory);
            _codec = new SaveFileCodec(_storage, context.Cipher);
        }

        public bool TryReadEncrypted(string fileName, out string text) => _codec.TryReadJson(fileName, out text);

        public void WriteEncrypted(string fileName, string text) => _codec.Write(fileName, text);

        // 読めなければ false（無い・読み取りに失敗した）
        public bool TryReadPlain(string fileName, out string text) => _storage.TryRead(fileName, out text);

        public void WritePlain(string fileName, string text)
        {
            try
            {
                _storage.WriteAtomic(fileName, text);
            }
            catch (Exception e)
            {
                Debug.LogError($"保存できませんでした（{fileName}）: {e.Message}");
            }
        }

        public void Delete(string fileName) => _storage.Delete(fileName);
    }
}
