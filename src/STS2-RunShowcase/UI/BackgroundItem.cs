using System;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    public class BackgroundItem : MonoBehaviour
    {
        [Header("Background Info")]
        public Text NameText;
        public Image PreviewImage;
        public Button SelectButton;

        private string _backgroundPath;
        private Action<string> _onSelected;

        public void Setup(string name, Sprite preview, Action<string> onSelected)
        {
            NameText.text = name;
            _onSelected = onSelected;

            if (preview != null && PreviewImage != null)
            {
                PreviewImage.sprite = preview;
            }

            SelectButton.onClick.AddListener(OnSelectClicked);
        }

        private void OnSelectClicked()
        {
            _onSelected?.Invoke(_backgroundPath);
        }

        private void OnDestroy()
        {
            SelectButton.onClick.RemoveListener(OnSelectClicked);
        }
    }
}
