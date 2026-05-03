using UnityEngine;

namespace STS2_RunShowcase.UI
{
    public class ThemeManager : MonoBehaviour
    {
        public static ThemeManager Instance { get; private set; }

        [Header("Color Scheme")]
        public Color PrimaryColor = new Color(0.2f, 0.6f, 0.9f);
        public Color SecondaryColor = new Color(0.9f, 0.6f, 0.2f);
        public Color BackgroundColor = new Color(0.1f, 0.1f, 0.15f, 0.95f);
        public Color TextColor = Color.white;
        public Color AccentColor = new Color(0.9f, 0.3f, 0.3f);

        [Header("Victory/Defeat Colors")]
        public Color VictoryColor = new Color(0.2f, 0.8f, 0.2f);
        public Color DefeatColor = new Color(0.8f, 0.2f, 0.2f);

        [Header("Node Colors")]
        public Color MonsterNodeColor = new Color(0.8f, 0.2f, 0.2f);
        public Color EliteNodeColor = new Color(0.9f, 0.6f, 0.1f);
        public Color RestNodeColor = new Color(0.2f, 0.8f, 0.2f);
        public Color ShopNodeColor = new Color(0.9f, 0.9f, 0.1f);
        public Color EventNodeColor = new Color(0.6f, 0.2f, 0.8f);
        public Color TreasureNodeColor = new Color(0.9f, 0.7f, 0.1f);
        public Color BossNodeColor = new Color(0.5f, 0.0f, 0.0f);

        [Header("Card Type Colors")]
        public Color AttackCardColor = new Color(0.8f, 0.2f, 0.2f);
        public Color SkillCardColor = new Color(0.2f, 0.6f, 0.2f);
        public Color PowerCardColor = new Color(0.2f, 0.2f, 0.8f);
        public Color StatusCardColor = new Color(0.5f, 0.5f, 0.5f);
        public Color CurseCardColor = new Color(0.4f, 0.0f, 0.4f);

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public Color GetNodeTypeColor(Data.NodeType nodeType)
        {
            switch (nodeType)
            {
                case Data.NodeType.Monster:
                    return MonsterNodeColor;
                case Data.NodeType.Elite:
                    return EliteNodeColor;
                case Data.NodeType.Rest:
                    return RestNodeColor;
                case Data.NodeType.Shop:
                    return ShopNodeColor;
                case Data.NodeType.Event:
                    return EventNodeColor;
                case Data.NodeType.Treasure:
                    return TreasureNodeColor;
                case Data.NodeType.Boss:
                    return BossNodeColor;
                default:
                    return Color.gray;
            }
        }

        public Color GetCardTypeColor(string cardType)
        {
            switch (cardType?.ToLower())
            {
                case "attack":
                    return AttackCardColor;
                case "skill":
                    return SkillCardColor;
                case "power":
                    return PowerCardColor;
                case "status":
                    return StatusCardColor;
                case "curse":
                    return CurseCardColor;
                default:
                    return Color.gray;
            }
        }

        public void ApplyTheme(string themeName)
        {
            switch (themeName.ToLower())
            {
                case "dark":
                    ApplyDarkTheme();
                    break;
                case "light":
                    ApplyLightTheme();
                    break;
                case "neon":
                    ApplyNeonTheme();
                    break;
                case "classic":
                    ApplyClassicTheme();
                    break;
                default:
                    ApplyDarkTheme();
                    break;
            }
        }

        private void ApplyDarkTheme()
        {
            PrimaryColor = new Color(0.2f, 0.6f, 0.9f);
            SecondaryColor = new Color(0.9f, 0.6f, 0.2f);
            BackgroundColor = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            TextColor = Color.white;
            AccentColor = new Color(0.9f, 0.3f, 0.3f);
        }

        private void ApplyLightTheme()
        {
            PrimaryColor = new Color(0.1f, 0.4f, 0.7f);
            SecondaryColor = new Color(0.7f, 0.5f, 0.1f);
            BackgroundColor = new Color(0.95f, 0.95f, 0.95f, 0.95f);
            TextColor = Color.black;
            AccentColor = new Color(0.8f, 0.2f, 0.2f);
        }

        private void ApplyNeonTheme()
        {
            PrimaryColor = new Color(0.0f, 1.0f, 1.0f);
            SecondaryColor = new Color(1.0f, 0.0f, 1.0f);
            BackgroundColor = new Color(0.05f, 0.0f, 0.1f, 0.95f);
            TextColor = new Color(0.0f, 1.0f, 0.5f);
            AccentColor = new Color(1.0f, 1.0f, 0.0f);
        }

        private void ApplyClassicTheme()
        {
            PrimaryColor = new Color(0.6f, 0.4f, 0.2f);
            SecondaryColor = new Color(0.8f, 0.6f, 0.4f);
            BackgroundColor = new Color(0.2f, 0.15f, 0.1f, 0.95f);
            TextColor = new Color(0.9f, 0.85f, 0.7f);
            AccentColor = new Color(0.9f, 0.7f, 0.3f);
        }
    }
}
