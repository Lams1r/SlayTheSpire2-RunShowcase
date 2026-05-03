using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    /// <summary>
    /// 对比项显示
    /// </summary>
    public class ComparisonItemDisplay : MonoBehaviour
    {
        [Header("UI References")]
        public Text LabelText;
        public Text ValueText;
        public Image BarImage;
        public Image BackgroundImage;

        [Header("Colors")]
        public Color BarColor = new Color(0.2f, 0.6f, 0.9f);
        public Color BackgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

        private float _maxValue = 100f;

        public void Setup(string label, float value)
        {
            if (LabelText != null)
            {
                LabelText.text = label;
            }

            if (ValueText != null)
            {
                // 根据值的大小格式化显示
                if (value >= 1000)
                {
                    ValueText.text = $"{value:F0}";
                }
                else if (value >= 100)
                {
                    ValueText.text = $"{value:F0}";
                }
                else
                {
                    ValueText.text = $"{value:F1}";
                }
            }

            // 设置进度条
            if (BarImage != null)
            {
                float fillAmount = Mathf.Clamp01(value / _maxValue);
                BarImage.fillAmount = fillAmount;
                BarImage.color = BarColor;
            }

            // 设置背景
            if (BackgroundImage != null)
            {
                BackgroundImage.color = BackgroundColor;
            }
        }

        public void SetMaxValue(float maxValue)
        {
            _maxValue = maxValue;
        }

        public void SetColors(Color barColor, Color bgColor)
        {
            BarColor = barColor;
            BackgroundColor = bgColor;

            if (BarImage != null)
            {
                BarImage.color = barColor;
            }

            if (BackgroundImage != null)
            {
                BackgroundImage.color = bgColor;
            }
        }
    }
}
