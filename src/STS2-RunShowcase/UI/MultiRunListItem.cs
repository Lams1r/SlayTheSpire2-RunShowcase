using System;
using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    /// <summary>
    /// 多人战绩选择列表项
    /// </summary>
    public class MultiRunListItem : MonoBehaviour
    {
        [Header("Run Info")]
        public Text CharacterText;
        public Text FloorText;
        public Text ScoreText;
        public Text DurationText;
        public Text DateText;
        public Text VictoryText;
        public Text SeedText;

        [Header("Selection")]
        public Toggle SelectionToggle;
        public Image BackgroundImage;

        [Header("Colors")]
        public Color SelectedColor = new Color(0.2f, 0.6f, 0.9f, 0.3f);
        public Color NormalColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);

        private RunData _runData;
        private Action<RunData, bool> _onSelectionChanged;

        public void Setup(RunData runData, Action<RunData, bool> onSelectionChanged)
        {
            _runData = runData;
            _onSelectionChanged = onSelectionChanged;

            // 设置显示信息
            CharacterText.text = runData.CharacterName;
            FloorText.text = $"层数: {runData.FloorReached}";
            ScoreText.text = $"分数: {runData.Score}";
            DurationText.text = $"时长: {runData.Duration:hh\\:mm\\:ss}";
            DateText.text = runData.EndTime.ToString("yyyy-MM-dd HH:mm");
            SeedText.text = $"种子: {runData.Seed}";

            // 设置胜负状态
            VictoryText.text = runData.IsVictory ? "胜利" : "失败";
            VictoryText.color = runData.IsVictory ? Color.green : Color.red;

            // 设置Toggle事件
            if (SelectionToggle != null)
            {
                SelectionToggle.isOn = false;
                SelectionToggle.onValueChanged.AddListener(OnToggleChanged);
            }

            // 设置背景颜色
            if (BackgroundImage != null)
            {
                BackgroundImage.color = NormalColor;
            }
        }

        private void OnToggleChanged(bool isOn)
        {
            // 更新背景颜色
            if (BackgroundImage != null)
            {
                BackgroundImage.color = isOn ? SelectedColor : NormalColor;
            }

            // 触发选择回调
            _onSelectionChanged?.Invoke(_runData, isOn);
        }

        private void OnDestroy()
        {
            if (SelectionToggle != null)
            {
                SelectionToggle.onValueChanged.RemoveListener(OnToggleChanged);
            }
        }
    }
}
