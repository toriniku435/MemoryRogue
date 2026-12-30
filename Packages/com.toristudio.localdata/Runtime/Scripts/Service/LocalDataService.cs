using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.LocalData
{
    /// <summary>
    /// リポジトリを型で持ち、まとめて読む。型か保存名が重なったものは登録しない（ログに出す）。
    /// 起動の前には何も読めないので、登録していない型を引くと例外にする。
    /// </summary>
    internal sealed class LocalDataService
    {
        private readonly Dictionary<Type, LocalDataRepositoryBase> _repositories = new Dictionary<Type, LocalDataRepositoryBase>();

        public void RegisterAndLoad(LocalDataRepositoryBase[] repositories)
        {
            _repositories.Clear();
            var keys = new HashSet<string>();
            foreach (var repository in repositories)
            {
                if (repository == null) continue;
                var type = repository.GetType();
                if (!keys.Add(repository.Key) || _repositories.ContainsKey(type))
                {
                    Debug.LogError($"LocalDataFacade: {type.Name}（{repository.Key}）は型か保存名が重なっているので登録しません");
                    continue;
                }
                _repositories.Add(type, repository);
            }
            foreach (var repository in _repositories.Values)
            {
                repository.Load();
            }
        }

        public T Get<T>() where T : LocalDataRepositoryBase
        {
            if (_repositories.TryGetValue(typeof(T), out var repository)) return (T)repository;
            throw new InvalidOperationException($"{typeof(T).Name} は LocalDataFacade に登録されていません（起動前か、Initialize に渡していない）");
        }

        public void Clear()
        {
            _repositories.Clear();
        }
    }
}
