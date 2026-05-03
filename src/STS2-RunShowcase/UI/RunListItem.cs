using System;
using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    public class RunListItem : MonoBehaviour
    {
        [Header("Run Info")]
        public Text CharacterText;
        public Text FloorText;
        public Text ScoreText;
        public Text DurationText;
        public Text DateText;
        public Text VictoryText;
        public Button SelectButton;

        private RunData _runData;
        private string _filePath;

        public event Action<RunData> OnSelected;

        public void Setup(RunData runData, string filePath)
        {
            _runData = runData;
            _filePath = filePath;

            CharacterText.text = runData.CharacterName;
            FloorText.text = $"Floor {runData.FloorReached}";
            ScoreText.text = $"Score: {runData.Score}";
            DurationText.text = $"Duration: {runData.Duration:hh\\:mm\\:ss}";
            DateText.text = runData.EndTime.ToString("yyyy-MM-dd HH:mm");

            VictoryText.text = runData.IsVictory ? "Victory" : "Defeat";
            VictoryText.color = runData.IsVictory ? Color.green : Color.red;

            SelectButton.onClick.AddListener(OnSelectClicked);
        }

        private void OnSelectClicked()
        {
            OnSelected?.Invoke(_runData);
        }

        private void OnDestroy()
        {
            SelectButton.onClick.RemoveListener(OnSelectClicked);
        }
    }
}
