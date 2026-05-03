using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    public class RouteNodeDisplay : MonoBehaviour
    {
        [Header("Node Info")]
        public Text FloorText;
        public Text NodeTypeText;
        public Text NodeNameText;
        public Image NodeIcon;
        public Image NodeBackground;

        [Header("Node Colors")]
        public Color MonsterColor = new Color(0.8f, 0.2f, 0.2f);
        public Color EliteColor = new Color(0.9f, 0.6f, 0.1f);
        public Color RestColor = new Color(0.2f, 0.8f, 0.2f);
        public Color ShopColor = new Color(0.9f, 0.9f, 0.1f);
        public Color EventColor = new Color(0.6f, 0.2f, 0.8f);
        public Color TreasureColor = new Color(0.9f, 0.7f, 0.1f);
        public Color BossColor = new Color(0.5f, 0.0f, 0.0f);
        public Color UnknownColor = new Color(0.5f, 0.5f, 0.5f);

        [Header("Icons")]
        public Sprite MonsterIcon;
        public Sprite EliteIcon;
        public Sprite RestIcon;
        public Sprite ShopIcon;
        public Sprite EventIcon;
        public Sprite TreasureIcon;
        public Sprite BossIcon;
        public Sprite UnknownIcon;

        public void Setup(RouteNode node)
        {
            if (node == null) return;

            FloorText.text = $"F{node.Floor}";
            NodeTypeText.text = node.Type.ToString();
            NodeNameText.text = node.Name;

            // 设置节点颜色和图标
            Color nodeColor = UnknownColor;
            Sprite icon = UnknownIcon;

            switch (node.Type)
            {
                case NodeType.Monster:
                    nodeColor = MonsterColor;
                    icon = MonsterIcon;
                    break;
                case NodeType.Elite:
                    nodeColor = EliteColor;
                    icon = EliteIcon;
                    break;
                case NodeType.Rest:
                    nodeColor = RestColor;
                    icon = RestIcon;
                    break;
                case NodeType.Shop:
                    nodeColor = ShopColor;
                    icon = ShopIcon;
                    break;
                case NodeType.Event:
                    nodeColor = EventColor;
                    icon = EventIcon;
                    break;
                case NodeType.Treasure:
                    nodeColor = TreasureColor;
                    icon = TreasureIcon;
                    break;
                case NodeType.Boss:
                    nodeColor = BossColor;
                    icon = BossIcon;
                    break;
            }

            if (NodeBackground != null)
            {
                NodeBackground.color = nodeColor;
            }

            if (NodeIcon != null && icon != null)
            {
                NodeIcon.sprite = icon;
            }

            // 高亮显示已访问的节点
            if (node.IsVisited)
            {
                NodeBackground.color = new Color(nodeColor.r, nodeColor.g, nodeColor.b, 1f);
            }
            else
            {
                NodeBackground.color = new Color(nodeColor.r, nodeColor.g, nodeColor.b, 0.5f);
            }
        }
    }
}
