using System;
using System.Collections.Generic;
using System.IO;
using STS2_RunShowcase.Core;
using STS2_RunShowcase.Data;
using STS2_RunShowcase.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    /// <summary>
    /// 多人战绩展示菜单
    /// </summary>
    public class MultiRunShowcaseMenu : MonoBehaviour
    {
        [Header("Main Panel")]
        public GameObject MainMenuPanel;
        public Button CreateShowcaseButton;
        public Button LoadShowcaseButton;
        public Button CloseButton;

        [Header("Run Selection Panel")]
        public GameObject RunSelectionPanel;
        public Transform RunListContainer;
        public GameObject RunListItemPrefab;
        public Button ConfirmSelectionButton;
        public Button BackButton;
        public Text SelectedCountText;

        [Header("Customize Panel")]
        public GameObject CustomizePanel;
        public InputField TitleInput;
        public Dropdown LayoutDropdown;
        public Toggle ShowComparisonToggle;
        public Toggle ShowRouteMapToggle;
        public Toggle ShowCardListToggle;
        public Button SelectBackgroundButton;
        public Button GenerateButton;
        public Button BackToSelectionButton;

        [Header("Background Selection")]
        public GameObject BackgroundSelectionPanel;
        public Transform BackgroundListContainer;
        public GameObject BackgroundItemPrefab;
        public Button ConfirmBackgroundButton;
        public Button CancelBackgroundButton;

        [Header("Preview Panel")]
        public GameObject PreviewPanel;
        public RunShowcaseGenerator ShowcaseGenerator;
        public Button SaveButton;
        public Button EditButton;
        public Button BackToCustomizeButton;

        private List<RunData> _allRuns = new List<RunData>();
        private List<RunData> _selectedRuns = new List<RunData>();
        private MultiRunShowcase _currentShowcase;
        private string _selectedBackgroundPath;

        private void Start()
        {
            // 绑定按钮事件
            CreateShowcaseButton.onClick.AddListener(ShowRunSelection);
            LoadShowcaseButton.onClick.AddListener(LoadExistingShowcase);
            CloseButton.onClick.AddListener(CloseMenu);
            ConfirmSelectionButton.onClick.AddListener(ConfirmRunSelection);
            BackButton.onClick.AddListener(BackToMain);
            SelectBackgroundButton.onClick.AddListener(ShowBackgroundSelection);
            GenerateButton.onClick.AddListener(GenerateShowcase);
            BackToSelectionButton.onClick.AddListener(BackToSelection);
            ConfirmBackgroundButton.onClick.AddListener(ConfirmBackground);
            CancelBackgroundButton.onClick.AddListener(CancelBackgroundSelection);
            SaveButton.onClick.AddListener(SaveShowcase);
            EditButton.onClick.AddListener(EditShowcase);
            BackToCustomizeButton.onClick.AddListener(BackToCustomize);

            // 设置布局选项
            SetupLayoutDropdown();

            // 初始隐藏所有面板
            HideAllPanels();
        }

        public void ShowMenu()
        {
            MainMenuPanel.SetActive(true);
            LoadRunHistory();
        }

        private void HideAllPanels()
        {
            MainMenuPanel.SetActive(false);
            RunSelectionPanel.SetActive(false);
            CustomizePanel.SetActive(false);
            BackgroundSelectionPanel.SetActive(false);
            PreviewPanel.SetActive(false);
        }

        private void SetupLayoutDropdown()
        {
            if (LayoutDropdown != null)
            {
                LayoutDropdown.ClearOptions();
                List<string> options = new List<string>
                {
                    "网格布局",
                    "垂直排列",
                    "水平排列",
                    "对比布局"
                };
                LayoutDropdown.AddOptions(options);
            }
        }

        private void LoadRunHistory()
        {
            _allRuns = RunHistoryManager.LoadAllRuns();
            Plugin.Log.LogInfo($"Loaded {_allRuns.Count} runs from history");
        }

        private void ShowRunSelection()
        {
            HideAllPanels();
            RunSelectionPanel.SetActive(true);
            PopulateRunList();
        }

        private void PopulateRunList()
        {
            // 清空现有列表
            foreach (Transform child in RunListContainer)
            {
                Destroy(child.gameObject);
            }

            // 添加战绩项
            foreach (var run in _allRuns)
            {
                GameObject item = Instantiate(RunListItemPrefab, RunListContainer);
                MultiRunListItem listItem = item.GetComponent<MultiRunListItem>();

                if (listItem != null)
                {
                    listItem.Setup(run, OnRunSelected);
                }
            }

            UpdateSelectedCount();
        }

        private void OnRunSelected(RunData runData, bool isSelected)
        {
            if (isSelected)
            {
                if (!_selectedRuns.Contains(runData))
                {
                    _selectedRuns.Add(runData);
                }
            }
            else
            {
                _selectedRuns.Remove(runData);
            }

            UpdateSelectedCount();
        }

        private void UpdateSelectedCount()
        {
            if (SelectedCountText != null)
            {
                SelectedCountText.text = $"已选择: {_selectedRuns.Count} 局";
            }

            // 启用/禁用确认按钮
            if (ConfirmSelectionButton != null)
            {
                ConfirmSelectionButton.interactable = _selectedRuns.Count > 0;
            }
        }

        private void ConfirmRunSelection()
        {
            if (_selectedRuns.Count == 0) return;

            HideAllPanels();
            CustomizePanel.SetActive(true);
            SetupCustomizePanel();
        }

        private void SetupCustomizePanel()
        {
            // 设置默认标题
            if (TitleInput != null)
            {
                TitleInput.text = $"多人战绩展示 - {_selectedRuns.Count}局";
            }

            // 设置布局选项
            if (LayoutDropdown != null)
            {
                LayoutDropdown.value = 0;
            }

            // 设置默认选项
            if (ShowComparisonToggle != null)
            {
                ShowComparisonToggle.isOn = true;
            }

            if (ShowRouteMapToggle != null)
            {
                ShowRouteMapToggle.isOn = true;
            }

            if (ShowCardListToggle != null)
            {
                ShowCardListToggle.isOn = true;
            }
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

            // 添加角色背景选项
            AddCharacterBackgrounds();

            // 添加卡牌背景选项
            AddCardBackgrounds();

            // 添加默认背景
            AddDefaultBackgrounds();
        }

        private void AddCharacterBackgrounds()
        {
            string[] characters = { "Ironclad", "Silent", "Defect", "Watcher" };

            foreach (string character in characters)
            {
                GameObject item = Instantiate(BackgroundItemPrefab, BackgroundListContainer);
                BackgroundItem bgItem = item.GetComponent<BackgroundItem>();

                if (bgItem != null)
                {
                    bgItem.Setup(character, null, OnBackgroundSelected);
                }
            }
        }

        private void AddCardBackgrounds()
        {
            // 从所有选中的运行中收集卡牌
            HashSet<string> processedCards = new HashSet<string>();

            foreach (var run in _selectedRuns)
            {
                foreach (var card in run.DeckCards)
                {
                    if (!processedCards.Contains(card.CardId))
                    {
                        processedCards.Add(card.CardId);

                        GameObject item = Instantiate(BackgroundItemPrefab, BackgroundListContainer);
                        BackgroundItem bgItem = item.GetComponent<BackgroundItem>();

                        if (bgItem != null)
                        {
                            bgItem.Setup(card.CardName, card.CardSprite, OnBackgroundSelected);
                        }
                    }
                }
            }
        }

        private void AddDefaultBackgrounds()
        {
            // 添加默认背景选项
            string[] defaultBackgrounds = { "默认背景1", "默认背景2", "默认背景3" };

            foreach (string bg in defaultBackgrounds)
            {
                GameObject item = Instantiate(BackgroundItemPrefab, BackgroundListContainer);
                BackgroundItem bgItem = item.GetComponent<BackgroundItem>();

                if (bgItem != null)
                {
                    bgItem.Setup(bg, null, OnBackgroundSelected);
                }
            }
        }

        private void OnBackgroundSelected(string backgroundPath)
        {
            _selectedBackgroundPath = backgroundPath;
        }

        private void ConfirmBackground()
        {
            BackToCustomize();
        }

        private void CancelBackgroundSelection()
        {
            _selectedBackgroundPath = null;
            BackToCustomize();
        }

        private void GenerateShowcase()
        {
            // 创建多人战绩展示数据
            _currentShowcase = new MultiRunShowcase
            {
                ShowcaseId = Guid.NewGuid().ToString(),
                CustomTitle = TitleInput?.text ?? "多人战绩展示",
                BackgroundImagePath = _selectedBackgroundPath,
                CreatedTime = DateTime.Now,
                Runs = new List<RunData>(_selectedRuns),
                Layout = (ShowcaseLayout)(LayoutDropdown?.value ?? 0),
                ShowComparison = ShowComparisonToggle?.isOn ?? true,
                ShowRouteMap = ShowRouteMapToggle?.isOn ?? true,
                ShowCardList = ShowCardListToggle?.isOn ?? true
            };

            // 显示预览
            HideAllPanels();
            PreviewPanel.SetActive(true);

            if (ShowcaseGenerator != null)
            {
                ShowcaseGenerator.InitializeMultiRun(_currentShowcase);
            }
        }

        private void SaveShowcase()
        {
            if (_currentShowcase == null) return;

            try
            {
                // 保存展示数据
                string fileName = $"MultiRunShowcase_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                string savePath = Path.Combine(
                    Application.dataPath,
                    ConfigManager.SaveDirectory.Value,
                    "Showcases",
                    fileName);

                string json = JsonUtility.ToJson(_currentShowcase, true);
                File.WriteAllText(savePath, json);

                // 保存图片
                string imagePath = Path.ChangeExtension(savePath, ".png");
                StartCoroutine(ShowcaseGenerator.CaptureShowcase(imagePath));

                Plugin.Log.LogInfo($"Showcase saved to: {savePath}");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to save showcase: {ex.Message}");
            }
        }

        private void EditShowcase()
        {
            BackToCustomize();
        }

        private void LoadExistingShowcase()
        {
            // 加载已保存的展示
            string showcaseDir = Path.Combine(
                Application.dataPath,
                ConfigManager.SaveDirectory.Value,
                "Showcases");

            if (!Directory.Exists(showcaseDir))
            {
                Plugin.Log.LogWarning("No showcases found");
                return;
            }

            string[] files = Directory.GetFiles(showcaseDir, "*.json");
            if (files.Length == 0)
            {
                Plugin.Log.LogWarning("No showcases found");
                return;
            }

            // 加载最新的展示
            string latestFile = files[files.Length - 1];
            string json = File.ReadAllText(latestFile);
            _currentShowcase = JsonUtility.FromJson<MultiRunShowcase>(json);

            // 显示预览
            HideAllPanels();
            PreviewPanel.SetActive(true);

            if (ShowcaseGenerator != null)
            {
                ShowcaseGenerator.InitializeMultiRun(_currentShowcase);
            }
        }

        private void BackToMain()
        {
            HideAllPanels();
            MainMenuPanel.SetActive(true);
        }

        private void BackToSelection()
        {
            HideAllPanels();
            RunSelectionPanel.SetActive(true);
        }

        private void BackToCustomize()
        {
            HideAllPanels();
            CustomizePanel.SetActive(true);
        }

        private void CloseMenu()
        {
            HideAllPanels();
            gameObject.SetActive(false);
        }
    }
}
