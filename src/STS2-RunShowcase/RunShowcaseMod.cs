using Godot;
using System;
using System.Collections.Generic;
using STS2_RunShowcase.Data;
using STS2_RunShowcase.UI;
using STS2_RunShowcase.Utils;

namespace STS2_RunShowcase
{
    /// <summary>
    /// RunShowcase Mod 主逻辑
    /// </summary>
    public class RunShowcaseMod
    {
        private UIManager _uiManager;
        private RunDataCollector _dataCollector;
        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized) return;

            Plugin.LogInfo("Initializing RunShowcase Mod...");

            // 初始化数据收集器
            _dataCollector = new RunDataCollector();

            // 初始化UI管理器
            _uiManager = new UIManager();
            _uiManager.Initialize();

            // 注册游戏事件
            RegisterGameEvents();

            _isInitialized = true;
            Plugin.LogInfo("RunShowcase Mod initialized successfully.");
        }

        private void RegisterGameEvents()
        {
            // 这里需要根据杀戮尖塔2的实际API来注册事件
            // 示例：
            // GameEvents.RunStarted += OnRunStarted;
            // GameEvents.RunEnded += OnRunEnded;
            // GameEvents.CardPlayed += OnCardPlayed;
            // GameEvents.NodeVisited += OnNodeVisited;

            Plugin.LogInfo("Game events registered.");
        }

        public void Update(float delta)
        {
            if (!_isInitialized) return;

            // 检测快捷键
            if (Input.IsActionJustPressed("showcase_menu"))
            {
                _uiManager?.ToggleMenu();
            }

            // 更新UI
            _uiManager?.Update(delta);
        }

        public void Cleanup()
        {
            Plugin.LogInfo("Cleaning up RunShowcase Mod...");

            // 注销游戏事件
            UnregisterGameEvents();

            // 清理UI
            _uiManager?.Cleanup();
            _uiManager = null;

            // 清理数据收集器
            _dataCollector = null;

            _isInitialized = false;
            Plugin.LogInfo("RunShowcase Mod cleaned up.");
        }

        private void UnregisterGameEvents()
        {
            // GameEvents.RunStarted -= OnRunStarted;
            // GameEvents.RunEnded -= OnRunEnded;
            // GameEvents.CardPlayed -= OnCardPlayed;
            // GameEvents.NodeVisited -= OnNodeVisited;
        }

        // 游戏事件处理方法
        private void OnRunStarted(string characterName, string seed)
        {
            _dataCollector?.StartCollecting(characterName, seed);
        }

        private void OnRunEnded(bool isVictory, int floorReached, int score)
        {
            _dataCollector?.StopCollecting(isVictory, floorReached, score);
        }

        private void OnCardPlayed(CardInfo card)
        {
            _dataCollector?.AddCard(card, true);
        }

        private void OnNodeVisited(RouteNode node)
        {
            _dataCollector?.AddRouteNode(node);
        }
    }
}
