using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace ToriStudio.MemoryRogue.Foundation.Interaction
{
    /// <summary>
    /// 画面の操作をまとめて止める。Lock で受け取ったものを Dispose するまで止まり、何か所から止めても、全部が放したときに戻る。
    /// 止めるのは EventSystem を通る操作（クリック・タップ・ホバー・ドラッグ）。背面のシートだけを止めるのは ScreenSheet の仕事。
    /// </summary>
    public sealed class InputLock
    {
        // 止めている間は EventSystem.current から外れるので、止めたものを覚えておく
        private readonly List<EventSystem> _stopped = new List<EventSystem>();

        private int _count;

        public bool IsLocked => _count > 0;

        public IDisposable Lock()
        {
            _count++;
            if (_count == 1)
            {
                Stop();
                SceneManager.sceneLoaded += HandleSceneLoaded;
            }
            return new Holder(this);
        }

        private void Release()
        {
            _count--;
            if (_count > 0) return;

            SceneManager.sceneLoaded -= HandleSceneLoaded;
            foreach (var eventSystem in _stopped)
            {
                // シーンごと無くなっていることがある
                if (eventSystem != null)
                {
                    eventSystem.enabled = true;
                }
            }
            _stopped.Clear();
        }

        private void Stop()
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return;

            _stopped.Add(eventSystem);
            eventSystem.enabled = false;
        }

        // EventSystem はシーンごとにあるので、止めたままシーンが替わったら、新しい方も止める
        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Stop();
        }

        /// <summary>止めている1か所分。二度放しても、数えるのは1回だけ。</summary>
        private sealed class Holder : IDisposable
        {
            private InputLock _owner;

            public Holder(InputLock owner)
            {
                _owner = owner;
            }

            public void Dispose()
            {
                _owner?.Release();
                _owner = null;
            }
        }
    }
}
