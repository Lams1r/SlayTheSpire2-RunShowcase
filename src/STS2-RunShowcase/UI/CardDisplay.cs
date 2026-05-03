using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    public class CardDisplay : MonoBehaviour
    {
        [Header("Card Info")]
        public Text CardNameText;
        public Text CostText;
        public Text TypeText;
        public Text RarityText;
        public Text DescriptionText;
        public Text TimesPlayedText;
        public Image CardImage;
        public Image CardFrame;

        [Header("Colors")]
        public Color AttackColor = new Color(0.8f, 0.2f, 0.2f);
        public Color SkillColor = new Color(0.2f, 0.6f, 0.2f);
        public Color PowerColor = new Color(0.2f, 0.2f, 0.8f);
        public Color DefaultColor = new Color(0.5f, 0.5f, 0.5f);

        public void Setup(CardInfo card)
        {
            if (card == null) return;

            CardNameText.text = card.CardName;
            CostText.text = card.Cost.ToString();
            TypeText.text = card.Type;
            RarityText.text = card.Rarity;
            DescriptionText.text = card.Description;
            TimesPlayedText.text = $"Played: {card.TimesPlayed}";

            // 设置卡牌颜色
            Color frameColor = DefaultColor;
            switch (card.Type?.ToLower())
            {
                case "attack":
                    frameColor = AttackColor;
                    break;
                case "skill":
                    frameColor = SkillColor;
                    break;
                case "power":
                    frameColor = PowerColor;
                    break;
            }

            if (CardFrame != null)
            {
                CardFrame.color = frameColor;
            }

            // 如果有卡牌图片
            if (card.CardSprite != null && CardImage != null)
            {
                CardImage.sprite = card.CardSprite;
            }
        }
    }
}
