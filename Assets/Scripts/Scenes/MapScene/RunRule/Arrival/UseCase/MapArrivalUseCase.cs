using ToriStudio.MemoryRogue.Common.Logging;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップに入ったときの反映（ファーストビルドと初期値、戦闘の結果）と節目の保存。何をするかは MapArrivalModel が決める。
    /// 画面はこの後の値で作るので、MapSceneEntry は何より先にこれを呼ぶ。
    /// </summary>
    public sealed class MapArrivalUseCase
    {
        private readonly MapArrivalModel _arrivalModel;
        private readonly MapRunUseCase _runUseCase;

        public MapArrivalUseCase(MapArrivalModel arrivalModel, MapRunUseCase runUseCase)
        {
            _arrivalModel = arrivalModel;
            _runUseCase = runUseCase;
        }

        public void Arrive()
        {
            if (_arrivalModel.TutorialEntry == MapTutorialEntry.AfterPracticeBattle)
            {
                GameLog.Info("--- チュートリアルを終えた ---");
            }

            var firstBuild = _arrivalModel.CanOpenFirstBuild ? _runUseCase.InitializeDeckIfNeeded() : new CardData[0];
            _runUseCase.InitializeTokensAndUnitIfNeeded();
            var outcome = _runUseCase.ApplyBattleResult(_arrivalModel.BattleResult);
            _arrivalModel.SetResult(firstBuild, outcome);

            if (_arrivalModel.NeedsSave)
            {
                _runUseCase.SaveIfAllowed();
            }
        }

        // チュートリアルを見ないことにしたとき。開けたカードを返す
        public CardData[] StartFirstBuild()
        {
            var firstBuild = _runUseCase.InitializeDeckIfNeeded();
            if (firstBuild.Length > 0)
            {
                _runUseCase.SaveIfAllowed();
            }
            return firstBuild;
        }
    }
}
