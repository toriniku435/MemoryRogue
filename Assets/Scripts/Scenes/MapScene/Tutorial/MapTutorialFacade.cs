using System;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップのチュートリアル（Tutorial）の窓口。見るかの確認、マップの説明、見直すボタン、今いる部屋の目印を組み立て、
    /// 外（Entry）が始めることだけを中継する。見ないことにしたら Connections の OnSkipped で知らせ、ファーストビルドへ進めるのは外。
    /// 状態（MapTutorialModel）は作るときに作り（RunRule が聞く）、流れはほかのモジュールとのやりとりを Connect で受け取ってから作る。
    /// </summary>
    public sealed class MapTutorialFacade : IDisposable
    {
        private readonly MapTutorialContext _context;
        private readonly MapTutorialModel _model;

        private MapTutorialConnections _connections;
        private MapTutorialUseCase _useCase;
        private TutorialPromptPresenter _prompt;
        private MapTutorialButtonPresenter _button;
        private IDisposable _roomAnchor;

        // その間は保存もファーストビルドもしない
        public bool IsInMapWalkthrough => _model.IsInMapWalkthrough;

        public MapTutorialFacade(MapTutorialContext context)
        {
            _context = context;
            _model = new MapTutorialModel(context.Data);
        }

        public void Connect(MapTutorialConnections connections)
        {
            _connections = connections;
            _useCase = new MapTutorialUseCase(_context, connections, _model);
            _prompt = new TutorialPromptPresenter(connections.ShowConfirm, _useCase);
            _button = new MapTutorialButtonPresenter(_context.Views, _useCase);
            // ユースケースはこの窓口と同じだけ生きるので、外さない
            _useCase.OnSkipped += connections.OnSkipped;
        }

        // 今いる部屋を指すので、経路を作った後に呼ぶ
        public void Initialize()
        {
            _prompt.Initialize();
            _context.Views.TutorialButton.gameObject.SetActive(_connections.HasStory);
            if (_connections.HasStory)
            {
                _button.Initialize();
            }
            _roomAnchor = _context.TutorialFacade.RegisterAnchorResolver(
                "MapRoom",
                _ => _connections.CurrentRoom.Invoke());
        }

        public void Dispose()
        {
            _roomAnchor?.Dispose();
            _button?.Dispose();
            _prompt?.Dispose();
            _useCase?.Dispose();
            _model.Dispose();
        }

        public void PlayMapSequence() => _useCase.PlayMapSequence();

        public void AskOrSkip() => _useCase.AskOrSkip();
    }
}
