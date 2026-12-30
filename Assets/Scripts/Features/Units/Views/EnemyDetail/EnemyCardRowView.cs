using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵詳細ウインドウの、敵が使うカード1行（絵・名前・効果の説明）。
    /// </summary>
    public sealed class EnemyCardRowView : ManagedComponentBase
    {
        [SerializeField] private Image _illustration;
        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _descriptionText;

        protected override void OnInitialize()
        {
        }

        public void Bind(EnemyDetailCardInfo info)
        {
            _illustration.sprite = info.Illustration;
            _illustration.enabled = info.Illustration != null;
            _nameText.SetText(info.Name);
            _descriptionText.SetText(info.Description);
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
}
