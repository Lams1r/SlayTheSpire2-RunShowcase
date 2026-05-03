using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using STS2_RunShowcase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace STS2_RunShowcase.UI
{
    public class RunShowcaseGenerator : MonoBehaviour
    {
        [Header("UI References")]
        public Canvas ShowcaseCanvas;
        public Image BackgroundImage;
        public Text TitleText;
        public Text CharacterText;
        public Text SeedText;
        public Text FloorText;
        public Text ScoreText;
        public Text DurationText;
        public Text VictoryText;

        [Header("Stats Panel")]
        public Text DamageDealtText;
        public Text DamageTakenText;
        public Text CardsPlayedText;
        public Text GoldEarnedText;
        public Text TurnsPlayedText;

        [Header("Card Display")]
        public Transform CardContainer;
        public GameObject CardPrefab;

        [Header("Route Map")]
        public Transform RouteContainer;
        public GameObject NodePrefab;
        public GameObject ConnectionPrefab;

        [Header("Multi-Run Display")]
        public Transform MultiRunContainer;
        public GameObject RunPanelPrefab;
        public Transform ComparisonContainer;
        public GameObject ComparisonItemPrefab;

        private RunData _runData;
        private MultiRunShowcase _multiRunData;
        private Texture2D _backgroundTexture;
        private bool _isMultiRunMode = false;

        public void Initialize(RunData runData)
        {
            _runData = runData;
            _isMultiRunMode = false;
            SetupUI();
        }

        public void InitializeMultiRun(MultiRunShowcase multiRunData)
        {
            _multiRunData = multiRunData;
            _isMultiRunMode = true;
            SetupMultiRunUI();
        }

        private void SetupUI()
        {
            if (_runData == null) return;

            // 设置基本信息
            TitleText.text = _runData.CustomTitle ?? $"Run {_runData.RunId.Substring(0, 8)}";
            CharacterText.text = $"Character: {_runData.CharacterName}";
            SeedText.text = $"Seed: {_runData.Seed}";
            FloorText.text = $"Floor: {_runData.FloorReached}";
            ScoreText.text = $"Score: {_runData.Score}";
            DurationText.text = $"Duration: {_runData.Duration:hh\\:mm\\:ss}";
            VictoryText.text = _runData.IsVictory ? "VICTORY" : "DEFEAT";
            VictoryText.color = _runData.IsVictory ? Color.green : Color.red;

            // 设置统计数据
            DamageDealtText.text = $"Damage Dealt: {_runData.Statistics.TotalDamageDealt}";
            DamageTakenText.text = $"Damage Taken: {_runData.Statistics.TotalDamageTaken}";
            CardsPlayedText.text = $"Cards Played: {_runData.Statistics.TotalCardsPlayed}";
            GoldEarnedText.text = $"Gold Earned: {_runData.Statistics.TotalGoldEarned}";
            TurnsPlayedText.text = $"Turns: {_runData.Statistics.TurnsPlayed}";

            // 设置背景图
            if (!string.IsNullOrEmpty(_runData.BackgroundImagePath))
            {
                LoadBackgroundImage(_runData.BackgroundImagePath);
            }

            // 显示卡牌
            if (ConfigManager.ShowCardList.Value)
            {
                DisplayCards();
            }

            // 显示路线图
            if (ConfigManager.ShowRouteMap.Value)
            {
                DisplayRouteMap();
            }
        }

        private void SetupMultiRunUI()
        {
            if (_multiRunData == null) return;

            // 设置标题
            TitleText.text = _multiRunData.CustomTitle ?? "多人战绩展示";

            // 设置背景图
            if (!string.IsNullOrEmpty(_multiRunData.BackgroundImagePath))
            {
                LoadBackgroundImage(_multiRunData.BackgroundImagePath);
            }

            // 清空现有显示
            ClearAllContainers();

            // 根据布局模式显示
            switch (_multiRunData.Layout)
            {
                case ShowcaseLayout.Grid:
                    DisplayGridLayout();
                    break;
                case ShowcaseLayout.Vertical:
                    DisplayVerticalLayout();
                    break;
                case ShowcaseLayout.Horizontal:
                    DisplayHorizontalLayout();
                    break;
                case ShowcaseLayout.Comparison:
                    DisplayComparisonLayout();
                    break;
            }

            // 显示对比统计
            if (_multiRunData.ShowComparison)
            {
                DisplayComparison();
            }
        }

        private void ClearAllContainers()
        {
            if (MultiRunContainer != null)
            {
                foreach (Transform child in MultiRunContainer)
                {
                    Destroy(child.gameObject);
                }
            }

            if (ComparisonContainer != null)
            {
                foreach (Transform child in ComparisonContainer)
                {
                    Destroy(child.gameObject);
                }
            }

            if (CardContainer != null)
            {
                foreach (Transform child in CardContainer)
                {
                    Destroy(child.gameObject);
                }
            }

            if (RouteContainer != null)
            {
                foreach (Transform child in RouteContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        private void DisplayGridLayout()
        {
            if (MultiRunContainer == null || RunPanelPrefab == null) return;

            int columns = Mathf.CeilToInt(Mathf.Sqrt(_multiRunData.Runs.Count));
            int rows = Mathf.CeilToInt((float)_multiRunData.Runs.Count / columns);

            for (int i = 0; i < _multiRunData.Runs.Count; i++)
            {
                var run = _multiRunData.Runs[i];
                GameObject panelObj = Instantiate(RunPanelPrefab, MultiRunContainer);

                RectTransform rectTransform = panelObj.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    float width = 1f / columns;
                    float height = 1f / rows;
                    int col = i % columns;
                    int row = i / columns;

                    rectTransform.anchorMin = new Vector2(col * width, 1 - (row + 1) * height);
                    rectTransform.anchorMax = new Vector2((col + 1) * width, 1 - row * height);
                    rectTransform.offsetMin = Vector2.zero;
                    rectTransform.offsetMax = Vector2.zero;
                }

                RunPanelDisplay panelDisplay = panelObj.GetComponent<RunPanelDisplay>();
                if (panelDisplay != null)
                {
                    panelDisplay.Setup(run);
                }
            }
        }

        private void DisplayVerticalLayout()
        {
            if (MultiRunContainer == null || RunPanelPrefab == null) return;

            for (int i = 0; i < _multiRunData.Runs.Count; i++)
            {
                var run = _multiRunData.Runs[i];
                GameObject panelObj = Instantiate(RunPanelPrefab, MultiRunContainer);

                RectTransform rectTransform = panelObj.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    float height = 1f / _multiRunData.Runs.Count;
                    rectTransform.anchorMin = new Vector2(0, 1 - (i + 1) * height);
                    rectTransform.anchorMax = new Vector2(1, 1 - i * height);
                    rectTransform.offsetMin = new Vector2(5, 5);
                    rectTransform.offsetMax = new Vector2(-5, -5);
                }

                RunPanelDisplay panelDisplay = panelObj.GetComponent<RunPanelDisplay>();
                if (panelDisplay != null)
                {
                    panelDisplay.Setup(run);
                }
            }
        }

        private void DisplayHorizontalLayout()
        {
            if (MultiRunContainer == null || RunPanelPrefab == null) return;

            for (int i = 0; i < _multiRunData.Runs.Count; i++)
            {
                var run = _multiRunData.Runs[i];
                GameObject panelObj = Instantiate(RunPanelPrefab, MultiRunContainer);

                RectTransform rectTransform = panelObj.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    float width = 1f / _multiRunData.Runs.Count;
                    rectTransform.anchorMin = new Vector2(i * width, 0);
                    rectTransform.anchorMax = new Vector2((i + 1) * width, 1);
                    rectTransform.offsetMin = new Vector2(5, 5);
                    rectTransform.offsetMax = new Vector2(-5, -5);
                }

                RunPanelDisplay panelDisplay = panelObj.GetComponent<RunPanelDisplay>();
                if (panelDisplay != null)
                {
                    panelDisplay.Setup(run);
                }
            }
        }

        private void DisplayComparisonLayout()
        {
            // 对比布局：左侧显示所有运行，右侧显示对比图表
            if (MultiRunContainer == null || RunPanelPrefab == null) return;

            // 左侧：运行列表
            for (int i = 0; i < _multiRunData.Runs.Count; i++)
            {
                var run = _multiRunData.Runs[i];
                GameObject panelObj = Instantiate(RunPanelPrefab, MultiRunContainer);

                RectTransform rectTransform = panelObj.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    float height = 1f / _multiRunData.Runs.Count;
                    rectTransform.anchorMin = new Vector2(0, 1 - (i + 1) * height);
                    rectTransform.anchorMax = new Vector2(0.6f, 1 - i * height);
                    rectTransform.offsetMin = new Vector2(5, 5);
                    rectTransform.offsetMax = new Vector2(-5, -5);
                }

                RunPanelDisplay panelDisplay = panelObj.GetComponent<RunPanelDisplay>();
                if (panelDisplay != null)
                {
                    panelDisplay.Setup(run);
                }
            }

            // 右侧：对比区域
            if (ComparisonContainer != null)
            {
                RectTransform compRect = ComparisonContainer.GetComponent<RectTransform>();
                if (compRect != null)
                {
                    compRect.anchorMin = new Vector2(0.6f, 0);
                    compRect.anchorMax = new Vector2(1, 1);
                    compRect.offsetMin = new Vector2(5, 5);
                    compRect.offsetMax = new Vector2(-5, -5);
                }
            }
        }

        private void DisplayComparison()
        {
            if (ComparisonContainer == null || ComparisonItemPrefab == null) return;

            // 计算统计数据
            var stats = CalculateComparisonStats();

            // 显示对比项
            foreach (var stat in stats)
            {
                GameObject itemObj = Instantiate(ComparisonItemPrefab, ComparisonContainer);
                ComparisonItemDisplay itemDisplay = itemObj.GetComponent<ComparisonItemDisplay>();

                if (itemDisplay != null)
                {
                    itemDisplay.Setup(stat.Key, stat.Value);
                }
            }
        }

        private Dictionary<string, float> CalculateComparisonStats()
        {
            var stats = new Dictionary<string, float>();

            if (_multiRunData.Runs.Count == 0) return stats;

            // 计算平均值
            float avgFloor = 0;
            float avgScore = 0;
            float avgDamage = 0;
            float avgCards = 0;
            float victoryRate = 0;

            foreach (var run in _multiRunData.Runs)
            {
                avgFloor += run.FloorReached;
                avgScore += run.Score;
                avgDamage += run.Statistics.TotalDamageDealt;
                avgCards += run.Statistics.TotalCardsPlayed;
                if (run.IsVictory) victoryRate++;
            }

            int count = _multiRunData.Runs.Count;
            stats["平均层数"] = avgFloor / count;
            stats["平均分数"] = avgScore / count;
            stats["平均伤害"] = avgDamage / count;
            stats["平均卡牌数"] = avgCards / count;
            stats["胜率"] = (victoryRate / count) * 100;

            return stats;
        }

        private void LoadBackgroundImage(string imagePath)
        {
            try
            {
                if (File.Exists(imagePath))
                {
                    byte[] imageBytes = File.ReadAllBytes(imagePath);
                    _backgroundTexture = new Texture2D(2, 2);
                    _backgroundTexture.LoadImage(imageBytes);

                    Sprite bgSprite = Sprite.Create(
                        _backgroundTexture,
                        new Rect(0, 0, _backgroundTexture.width, _backgroundTexture.height),
                        new Vector2(0.5f, 0.5f));

                    BackgroundImage.sprite = bgSprite;
                    BackgroundImage.color = new Color(1, 1, 1, 0.7f); // 半透明背景
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to load background image: {ex.Message}");
            }
        }

        private void DisplayCards()
        {
            // 清空现有卡牌显示
            foreach (Transform child in CardContainer)
            {
                Destroy(child.gameObject);
            }

            // 显示使用过的卡牌
            foreach (var card in _runData.UsedCards)
            {
                GameObject cardObj = Instantiate(CardPrefab, CardContainer);
                CardDisplay cardDisplay = cardObj.GetComponent<CardDisplay>();

                if (cardDisplay != null)
                {
                    cardDisplay.Setup(card);
                }
            }
        }

        private void DisplayRouteMap()
        {
            // 清空现有路线显示
            foreach (Transform child in RouteContainer)
            {
                Destroy(child.gameObject);
            }

            if (_runData.Route.Count == 0) return;

            // 计算路线图布局
            float nodeSpacing = 100f;
            float startY = -200f;

            // 创建节点
            for (int i = 0; i < _runData.Route.Count; i++)
            {
                var node = _runData.Route[i];
                GameObject nodeObj = Instantiate(NodePrefab, RouteContainer);
                RectTransform nodeRect = nodeObj.GetComponent<RectTransform>();

                // 设置节点位置
                float xPos = node.Position.x * nodeSpacing;
                float yPos = startY + (node.Floor * nodeSpacing);
                nodeRect.anchoredPosition = new Vector2(xPos, yPos);

                // 设置节点外观
                RouteNodeDisplay nodeDisplay = nodeObj.GetComponent<RouteNodeDisplay>();
                if (nodeDisplay != null)
                {
                    nodeDisplay.Setup(node);
                }
            }

            // 创建连接线
            for (int i = 0; i < _runData.Route.Count - 1; i++)
            {
                var currentNode = _runData.Route[i];
                var nextNode = _runData.Route[i + 1];

                DrawConnection(currentNode.Position, nextNode.Position, nodeSpacing, startY);
            }
        }

        private void DrawConnection(Vector2 from, Vector2 to, float spacing, float startY)
        {
            GameObject connectionObj = Instantiate(ConnectionPrefab, RouteContainer);
            RectTransform connRect = connectionObj.GetComponent<RectTransform>();

            Vector2 fromPos = new Vector2(from.x * spacing, startY + (from.y * spacing));
            Vector2 toPos = new Vector2(to.x * spacing, startY + (to.y * spacing));

            // 设置连接线位置和旋转
            connRect.anchoredPosition = (fromPos + toPos) / 2;
            connRect.sizeDelta = new Vector2(Vector2.Distance(fromPos, toPos), 4f);

            float angle = Mathf.Atan2(toPos.y - fromPos.y, toPos.x - fromPos.x) * Mathf.Rad2Deg;
            connRect.rotation = Quaternion.Euler(0, 0, angle);
        }

        public IEnumerator CaptureShowcase(string outputPath)
        {
            yield return new WaitForEndOfFrame();

            // 确保输出目录存在
            string directory = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 截取屏幕
            int width = ShowcaseCanvas.pixelRect.width;
            int height = ShowcaseCanvas.pixelRect.height;

            Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
            screenshot.ReadPixels(ShowcaseCanvas.pixelRect, 0, 0);
            screenshot.Apply();

            // 编码为PNG
            byte[] bytes = screenshot.EncodeToPNG();
            File.WriteAllBytes(outputPath, bytes);

            // 清理
            Destroy(screenshot);

            Plugin.Log.LogInfo($"Showcase saved to: {outputPath}");
        }

        public void SetCustomTitle(string title)
        {
            if (TitleText != null)
            {
                TitleText.text = title;
            }
            RunDataCollector.SetCustomTitle(title);
        }

        public void SetBackgroundFromCard(string cardId)
        {
            // 从卡牌获取图片作为背景
            // 这里需要根据游戏实际的卡牌图片加载方式来实现
            Plugin.Log.LogInfo($"Setting background from card: {cardId}");
        }

        private void OnDestroy()
        {
            if (_backgroundTexture != null)
            {
                Destroy(_backgroundTexture);
            }
        }
    }
}
