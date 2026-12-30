using R3;
using UnityEngine.EventSystems;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// Canvas のいちばん奥に敷く画面いっぱいの透明な板で、何も無い所のクリックを流す。
    /// ほかの UI に当たらなかったクリックだけがここに届く。それで何をするかは受け取る側が決める。
    /// </summary>
    public sealed class BattleCancelAreaView : ManagedComponentBase, IPointerClickHandler
    {
        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        protected override void OnInitialize()
        {
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _clicked.OnNext(Unit.Default);
        }
    }
}
