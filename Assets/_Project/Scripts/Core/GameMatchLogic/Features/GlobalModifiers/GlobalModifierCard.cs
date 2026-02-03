using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TS._Project.Scripts.Core.Factory;

namespace TS._Project.Scripts.Core.GameMatchLogic.GlobalModifiers
{
    public class GlobalModifierCard : RecyclableObject
    {
        [SerializeField] private Image image;
        [SerializeField] private Image bacgroundImage;
        [SerializeField] private TextMeshProUGUI details;
        [SerializeField] private Button button;

        public Action<GlobalModifierCardData> OnCardSelected;
        private GlobalModifierCardData _cardData;

        internal void Configure(GlobalModifierCardData card)
        {
            gameObject.name = card.cardName;
            image.sprite = card.image;
            bacgroundImage.sprite = card.backgroundImage;
            details.text = card.details;
            _cardData = card;
        }

        internal override void Init()
        {
            isRecycled = false;
            button.onClick.AddListener(() => OnCardSelected(_cardData));
        }

        internal override void Release()
        {
            isRecycled = true;
        }

        public virtual void DoRecycle()
        {
            Recycle(); //Can play an animations before set active false.
        }

        internal override void InjectDependencies()
        {

        }
    }
}
