using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    /// <summary>
    /// 单局运行面板显示
    /// </summary>
    public class RunPanelDisplay : MonoBehaviour
    {
        [Header("Run Info")]
        public Text TitleText;
        public Text CharacterText;
        public Text SeedText;
        public Text FloorText;
        public Text ScoreText;
        public Text DurationText;
        public Text VictoryText;

        [Header("Stats")]
        public Text DamageText;
        public Text CardsText;
        public Text GoldText;

        [Header("Visual")]
        public Image BackgroundImage;
        public Image VictoryIcon;

        [Header("Colors")]
        public Color VictoryColor = new Color(0.2f, 0.8f, 0.2f, 0.3f);
        public Color DefeatColor = new Color(0.8f, 0.2f, 0.2f, 0.3f);

        public void Setup(RunData runData)
        {
            if (runData == null) return;

            // 设置基本信息
            TitleText.text = runData.CustomTitle ?? $"Run {runData.RunId.Substring(0, 8)}";
            CharacterText.text = runData.CharacterName;
            SeedText.text = $"种子: {runData.Seed}";
            FloorText.text = $"层数: {runData.FloorReached}";
            ScoreText.text = $"分数: {runData.Score}";
            DurationText.text = $"时长: {runData.Duration:hh\\:mm\\:ss}";

            // 设置胜负状态
            VictoryText.text = runData.IsVictory ? "胜利" : "失败";
            VictoryText.color = runData.IsVictory ? Color.green : Color.red;

            // 设置背景颜色
            if (BackgroundImage != null)
            {
                BackgroundImage.color = runData.IsVictory ? VictoryColor : DefeatColor;
            }

            // 设置胜负图标
            if (VictoryIcon != null)
            {
                VictoryIcon.color = runData.IsVictory ? Color.green : Color.red;
            }

            // 设置统计数据
            if (DamageText != null)
            {
                DamageText.text = $"伤害: {runData.Statistics.TotalDamageDealt}";
            }

            if (CardsText != null)
            {
                CardsText.text = $"卡牌: {runData.Statistics.TotalCardsPlayed}";
            }

            if (GoldText != null)
            {
                GoldText.text = $"金币: {runData.Statistics.TotalGoldEarned}";
            }

            // 加载背景图
            if (!string.IsNullOrEmpty(runData.BackgroundImagePath))
            {
                LoadBackground(runData.BackgroundImagePath);
            }
        }

        private void LoadBackground(string imagePath)
        {
            try
            {
                if (System.IO.File.Exists(imagePath))
                {
                    byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
                    Texture2D texture = new Texture2D(2, 2);
                    texture.LoadImage(imageBytes);

                    Sprite sprite = Sprite.Create(
                        texture,
                        new Rect(0, 0, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f));

                    if (BackgroundImage != null)
                    {
                        BackgroundImage.sprite = sprite;
                        BackgroundImage.color = new Color(1, 1, 1, 0.5f);
                    }
                }
            }
            catch (System.Exception ex)
            {
                Plugin.Log.LogError($"Failed to load background: {ex.Message}");
            }
        }
    }
}
