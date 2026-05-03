using System;
using System.Collections;
using System.IO;
using STS2_RunShowcase.Core;
using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    public class ShowcaseMenu : MonoBehaviour
    {
        [Header("Main Panel")]
        public GameObject MainMenuPanel;
        public Button ShowHistoryButton;
        public Button CloseButton;

        [Header("History Panel")]
        public GameObject HistoryPanel;
        public Transform RunListContainer;
        public GameObject RunListItemPrefab;
        public Button BackButton;

        [Header("Detail Panel")]
        public GameObject DetailPanel;
        public RunShowcaseGenerator ShowcaseGenerator;
        public Button SaveButton;
        public Button CustomizeButton;

        [Header("Customize Panel")]
        public GameObject CustomizePanel;
        public InputField TitleInput;
        public Button ConfirmTitleButton;
        public Button SelectBackgroundButton;
        public Button BackToDetailButton;

        [Header("Background Selection")]
        public GameObject BackgroundSelectionPanel;
        public Transform BackgroundListContainer;
        public GameObject BackgroundItemPrefab;
        public Button ConfirmBackgroundButton;
        public Button CancelBackgroundButton;

        private RunData _selectedRun;
        private string _selectedBackgroundPath;

        private void Start()
        {
            // 绑定按钮事件
            ShowHistoryButton.onClick.AddListener(ShowHistory);
            CloseButton.onClick.AddListener(CloseMenu);
            BackButton.onClick.AddListener(BackToMain);
            SaveButton.onClick.AddListener(SaveShowcase);
            CustomizeButton.onClick.AddListener(ShowCustomize);
            ConfirmTitleButton.onClick.AddListener(ConfirmTitle);
            SelectBackgroundButton.onClick.AddListener(ShowBackgroundSelection);
            BackToDetailButton.onClick.AddListener(BackToDetail);
            ConfirmBackgroundButton.onClick.AddListener(ConfirmBackground);
            CancelBackgroundButton.onClick.AddListener(CancelBackgroundSelection);

            // 初始隐藏所有面板
            HideAllPanels();
        }

        public void ShowMenu()
        {
            MainMenuPanel.SetActive(true);
        }

        private void HideAllPanels()
        {
            MainMenuPanel.SetActive(false);
            HistoryPanel.SetActive(false);
            DetailPanel.SetActive(false);
            CustomizePanel.SetActive(false);
            BackgroundSelectionPanel.SetActive(false);
        }

        private void ShowHistory()
        {
            HideAllPanels();
            HistoryPanel.SetActive(true);
            LoadRunHistory();
        }

        private void LoadRunHistory()
        {
            // 清空现有列表
            foreach (Transform child in RunListContainer)
            {
                Destroy(child.gameObject);
            }

            // 加载保存的战绩
            string saveDir = Path.Combine(
                Application.dataPath,
                ConfigManager.SaveDirectory.Value);

            if (!Directory.Exists(saveDir)) return;

            string[] runFiles = Directory.GetFiles(saveDir, "*.json");
            foreach (string file in runFiles)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    RunData runData = JsonUtility.FromJson<RunData>(json);
                    CreateRunListItem(runData, file);
                }
                catch (Exception ex)
                {
                    Plugin.Log.LogError($"Failed to load run file {file}: {ex.Message}");
                }
            }
        }

        private void CreateRunListItem(RunData runData, string filePath)
        {
            GameObject item = Instantiate(RunListItemPrefab, RunListContainer);
            RunListItem listItem = item.GetComponent<RunListItem>();

            if (listItem != null)
            {
                listItem.Setup(runData, filePath);
                listItem.OnSelected += OnRunSelected;
            }
        }

        private void OnRunSelected(RunData runData)
        {
            _selectedRun = runData;
            HideAllPanels();
            DetailPanel.SetActive(true);
            ShowcaseGenerator.Initialize(runData);
        }

        private void SaveShowcase()
        {
            if (_selectedRun == null) return;

            string fileName = $"RunShowcase_{_selectedRun.CharacterName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            string savePath = Path.Combine(
                Application.dataPath,
                ConfigManager.SaveDirectory.Value,
                fileName);

            StartCoroutine(ShowcaseGenerator.CaptureShowcase(savePath));
        }

        private void ShowCustomize()
        {
            HideAllPanels();
            CustomizePanel.SetActive(true);

            if (_selectedRun != null)
            {
                TitleInput.text = _selectedRun.CustomTitle ?? "";
            }
        }

        private void ConfirmTitle()
        {
            if (_selectedRun == null) return;

            string newTitle = TitleInput.text.Trim();
            if (!string.IsNullOrEmpty(newTitle))
            {
                _selectedRun.CustomTitle = newTitle;
                ShowcaseGenerator.SetCustomTitle(newTitle);
            }

            BackToDetail();
        }

        private void ShowBackgroundSelection()
        {
            HideAllPanels();
            BackgroundSelectionPanel.SetActive(true);
            LoadBackgroundOptions();
        }

        private void LoadBackgroundOptions()
        {
            // 清空现有列表
            foreach (Transform child in BackgroundListContainer)
            {
                Destroy(child.gameObject);
            }

            // 添加卡牌背景选项
            if (_selectedRun != null)
            {
                foreach (var card in _selectedRun.DeckCards)
                {
                    GameObject item = Instantiate(BackgroundItemPrefab, BackgroundListContainer);
                    BackgroundItem bgItem = item.GetComponent<BackgroundItem>();

                    if (bgItem != null)
                    {
                        bgItem.Setup(card.CardName, card.CardSprite, OnBackgroundSelected);
                    }
                }
            }

            // 添加默认背景选项
            AddDefaultBackgroundOptions();
        }

        private void AddDefaultBackgroundOptions()
        {
            // 添加角色背景
            // 这里需要根据游戏实际的角色图片加载方式来实现
            string[] characterBackgrounds = new string[]
            {
                "Ironclad",
                "Silent",
                "Defect",
                "Watcher"
            };

            foreach (string character in characterBackgrounds)
            {
                GameObject item = Instantiate(BackgroundItemPrefab, BackgroundListContainer);
                BackgroundItem bgItem = item.GetComponent<BackgroundItem>();

                if (bgItem != null)
                {
                    bgItem.Setup(character, null, OnBackgroundSelected);
                }
            }
        }

        private void OnBackgroundSelected(string backgroundPath)
        {
            _selectedBackgroundPath = backgroundPath;
        }

        private void ConfirmBackground()
        {
            if (_selectedRun != null && !string.IsNullOrEmpty(_selectedBackgroundPath))
            {
                _selectedRun.BackgroundImagePath = _selectedBackgroundPath;
                ShowcaseGenerator.SetBackgroundFromCard(_selectedBackgroundPath);
            }

            BackToDetail();
        }

        private void CancelBackgroundSelection()
        {
            _selectedBackgroundPath = null;
            BackToDetail();
        }

        private void BackToMain()
        {
            HideAllPanels();
            MainMenuPanel.SetActive(true);
        }

        private void BackToDetail()
        {
            HideAllPanels();
            DetailPanel.SetActive(true);
        }

        private void CloseMenu()
        {
            HideAllPanels();
            // 关闭菜单的逻辑
        }
    }
}
