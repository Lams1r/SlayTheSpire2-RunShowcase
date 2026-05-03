using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using STS2_RunShowcase.Core;

namespace STS2_RunShowcase.UI
{
    /// <summary>
    /// 百科大全历史记录页面的补丁
    /// 在历史记录页面添加"生成战绩图"按钮
    /// </summary>
    public static class HistoryEntryPatch
    {
        private static GameObject _showcaseButton;
        private static bool _buttonCreated = false;

        /// <summary>
        /// 钩住百科大全页面的打开事件
        /// </summary>
        [HarmonyPatch(typeof(CodexManager), "OpenHistoryTab")]
        public static class CodexHistoryTabPatch
        {
            public static void Postfix()
            {
                if (!_buttonCreated)
                {
                    AddShowcaseButton();
                }
                else if (_showcaseButton != null)
                {
                    _showcaseButton.SetActive(true);
                }
            }
        }

        /// <summary>
        /// 钩住百科大全页面的关闭事件
        /// </summary>
        [HarmonyPatch(typeof(CodexManager), "Close")]
        public static class CodexClosePatch
        {
            public static void Postfix()
            {
                if (_showcaseButton != null)
                {
                    _showcaseButton.SetActive(false);
                }
            }
        }

        /// <summary>
        /// 添加战绩图生成按钮
        /// </summary>
        private static void AddShowcaseButton()
        {
            try
            {
                // 查找历史记录页面的内容区域
                GameObject historyPanel = FindHistoryPanel();
                if (historyPanel == null)
                {
                    Plugin.Log.LogWarning("History panel not found");
                    return;
                }

                // 创建按钮
                _showcaseButton = CreateShowcaseButton(historyPanel.transform);
                _buttonCreated = true;

                Plugin.Log.LogInfo("Showcase button added to history panel");
            }
            catch (System.Exception ex)
            {
                Plugin.Log.LogError($"Failed to add showcase button: {ex.Message}");
            }
        }

        /// <summary>
        /// 查找历史记录面板
        /// </summary>
        private static GameObject FindHistoryPanel()
        {
            // 查找百科大全中的历史记录标签页
            // 这里需要根据游戏实际的UI结构调整
            GameObject codexUI = GameObject.Find("CodexUI");
            if (codexUI == null) return null;

            Transform historyTab = codexUI.transform.Find("HistoryTab");
            if (historyTab == null) return null;

            return historyTab.gameObject;
        }

        /// <summary>
        /// 创建战绩图生成按钮
        /// </summary>
        private static GameObject CreateShowcaseButton(Transform parent)
        {
            // 创建按钮容器
            GameObject buttonObj = new GameObject("ShowcaseButton");
            buttonObj.transform.SetParent(parent, false);

            // 添加RectTransform
            RectTransform rectTransform = buttonObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(1, 1);
            rectTransform.anchorMax = new Vector2(1, 1);
            rectTransform.pivot = new Vector2(1, 1);
            rectTransform.anchoredPosition = new Vector2(-10, -10);
            rectTransform.sizeDelta = new Vector2(200, 40);

            // 添加图片组件
            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.6f, 0.9f, 0.9f);

            // 添加按钮组件
            Button button = buttonObj.AddComponent<Button>();
            button.targetGraphic = buttonImage;

            // 添加按钮点击事件
            button.onClick.AddListener(OnShowcaseButtonClicked);

            // 创建按钮文本
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);

            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text buttonText = textObj.AddComponent<Text>();
            buttonText.text = "生成战绩图";
            buttonText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            buttonText.fontSize = 16;
            buttonText.color = Color.white;
            buttonText.alignment = TextAnchor.MiddleCenter;

            // 添加悬停效果
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.6f, 0.9f, 0.9f);
            colors.highlightedColor = new Color(0.3f, 0.7f, 1f, 0.9f);
            colors.pressedColor = new Color(0.1f, 0.5f, 0.8f, 0.9f);
            button.colors = colors;

            return buttonObj;
        }

        /// <summary>
        /// 按钮点击事件处理
        /// </summary>
        private static void OnShowcaseButtonClicked()
        {
            Plugin.Log.LogInfo("Showcase button clicked");

            // 打开战绩展示菜单
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowMultiRunShowcaseMenu();
            }
            else
            {
                Plugin.Log.LogError("UIManager instance not found");
            }
        }
    }
}
