using System;
using System.Collections.Generic;
using UnityEngine;

namespace STS2_RunShowcase.Data
{
    [Serializable]
    public class RunData
    {
        public string RunId { get; set; }
        public string CharacterName { get; set; }
        public string Seed { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration => EndTime - StartTime;
        public bool IsVictory { get; set; }
        public int FloorReached { get; set; }
        public int Score { get; set; }
        public string CustomTitle { get; set; }
        public string BackgroundImagePath { get; set; }

        // 路线数据
        public List<RouteNode> Route { get; set; } = new List<RouteNode>();

        // 卡牌数据
        public List<CardInfo> DeckCards { get; set; } = new List<CardInfo>();
        public List<CardInfo> UsedCards { get; set; } = new List<CardInfo>();

        // 统计数据
        public RunStatistics Statistics { get; set; } = new RunStatistics();

        // 遗物数据
        public List<RelicInfo> Relics { get; set; } = new List<RelicInfo>();

        // 药水数据
        public List<PotionInfo> Potions { get; set; } = new List<PotionInfo>();
    }

    [Serializable]
    public class RouteNode
    {
        public int Floor { get; set; }
        public NodeType Type { get; set; }
        public string Name { get; set; }
        public bool IsVisited { get; set; }
        public Vector2 Position { get; set; }
        public List<int> ConnectedNodes { get; set; } = new List<int>();
    }

    public enum NodeType
    {
        Monster,
        Elite,
        Rest,
        Shop,
        Event,
        Treasure,
        Boss,
        Unknown
    }

    [Serializable]
    public class CardInfo
    {
        public string CardId { get; set; }
        public string CardName { get; set; }
        public int Cost { get; set; }
        public string Type { get; set; }
        public string Rarity { get; set; }
        public string Description { get; set; }
        public int UpgradeCount { get; set; }
        public int TimesPlayed { get; set; }
        public Sprite CardSprite { get; set; }
    }

    [Serializable]
    public class RelicInfo
    {
        public string RelicId { get; set; }
        public string RelicName { get; set; }
        public string Description { get; set; }
        public int TimesTriggered { get; set; }
        public Sprite RelicSprite { get; set; }
    }

    [Serializable]
    public class PotionInfo
    {
        public string PotionId { get; set; }
        public string PotionName { get; set; }
        public int TimesUsed { get; set; }
    }

    [Serializable]
    public class RunStatistics
    {
        public int TotalDamageDealt { get; set; }
        public int TotalDamageTaken { get; set; }
        public int TotalCardsPlayed { get; set; }
        public int TotalGoldEarned { get; set; }
        public int TotalGoldSpent { get; set; }
        public int EnemiesKilled { get; set; }
        public int ElitesKilled { get; set; }
        public int BossesKilled { get; set; }
        public int RestSiteVisits { get; set; }
        public int ShopVisits { get; set; }
        public int EventsEncountered { get; set; }
        public int MaxDamageInOneTurn { get; set; }
        public int MaxBlockInOneTurn { get; set; }
        public int TurnsPlayed { get; set; }
    }

    /// <summary>
    /// 多人战绩展示数据
    /// </summary>
    [Serializable]
    public class MultiRunShowcase
    {
        public string ShowcaseId { get; set; }
        public string CustomTitle { get; set; }
        public string BackgroundImagePath { get; set; }
        public DateTime CreatedTime { get; set; }
        public List<RunData> Runs { get; set; } = new List<RunData>();

        // 展示设置
        public ShowcaseLayout Layout { get; set; } = ShowcaseLayout.Grid;
        public bool ShowComparison { get; set; } = true;
        public bool ShowRouteMap { get; set; } = true;
        public bool ShowCardList { get; set; } = true;
    }

    public enum ShowcaseLayout
    {
        Grid,           // 网格布局
        Vertical,       // 垂直排列
        Horizontal,     // 水平排列
        Comparison      // 对比布局
    }
}
