using HarmonyLib;
using STS2_RunShowcase.Data;
using System;
using UnityEngine;

namespace STS2_RunShowcase.Core
{
    /// <summary>
    /// 游戏事件补丁，用于收集战绩数据
    /// </summary>
    public static class GamePatches
    {
        // 游戏开始补丁
        [HarmonyPatch(typeof(Game), "StartNewRun")]
        public static class GameStartPatch
        {
            public static void Postfix(string characterName, string seed)
            {
                RunDataCollector.StartCollecting(characterName, seed);
            }
        }

        // 游戏结束补丁
        [HarmonyPatch(typeof(Game), "EndRun")]
        public static class GameEndPatch
        {
            public static void Postfix(bool isVictory, int floorReached, int score)
            {
                RunDataCollector.StopCollecting(isVictory, floorReached, score);
            }
        }

        // 卡牌使用补丁
        [HarmonyPatch(typeof(Card), "Play")]
        public static class CardPlayPatch
        {
            public static void Postfix(Card __instance)
            {
                var cardInfo = new CardInfo
                {
                    CardId = __instance.CardId,
                    CardName = __instance.CardName,
                    Cost = __instance.Cost,
                    Type = __instance.CardType.ToString(),
                    Rarity = __instance.Rarity.ToString(),
                    Description = __instance.Description,
                    UpgradeCount = __instance.UpgradeCount
                };

                RunDataCollector.AddCard(cardInfo, true);
                RunDataCollector.UpdateStatistics("CardsPlayed", 1);
            }
        }

        // 卡牌获得补丁
        [HarmonyPatch(typeof(Card), "Obtain")]
        public static class CardObtainPatch
        {
            public static void Postfix(Card __instance)
            {
                var cardInfo = new CardInfo
                {
                    CardId = __instance.CardId,
                    CardName = __instance.CardName,
                    Cost = __instance.Cost,
                    Type = __instance.CardType.ToString(),
                    Rarity = __instance.Rarity.ToString(),
                    Description = __instance.Description,
                    UpgradeCount = __instance.UpgradeCount
                };

                RunDataCollector.AddCard(cardInfo, false);
            }
        }

        // 遗物获得补丁
        [HarmonyPatch(typeof(Relic), "Obtain")]
        public static class RelicObtainPatch
        {
            public static void Postfix(Relic __instance)
            {
                var relicInfo = new RelicInfo
                {
                    RelicId = __instance.RelicId,
                    RelicName = __instance.RelicName,
                    Description = __instance.Description
                };

                RunDataCollector.AddRelic(relicInfo);
            }
        }

        // 药水使用补丁
        [HarmonyPatch(typeof(Potion), "Use")]
        public static class PotionUsePatch
        {
            public static void Postfix(Potion __instance)
            {
                var potionInfo = new PotionInfo
                {
                    PotionId = __instance.PotionId,
                    PotionName = __instance.PotionName
                };

                RunDataCollector.AddPotion(potionInfo);
            }
        }

        // 伤害造成补丁
        [HarmonyPatch(typeof(CombatManager), "DealDamage")]
        public static class DamageDealtPatch
        {
            public static void Postfix(int damage)
            {
                RunDataCollector.UpdateStatistics("DamageDealt", damage);
            }
        }

        // 伤害接受补丁
        [HarmonyPatch(typeof(CombatManager), "TakeDamage")]
        public static class DamageTakenPatch
        {
            public static void Postfix(int damage)
            {
                RunDataCollector.UpdateStatistics("DamageTaken", damage);
            }
        }

        // 金币变化补丁
        [HarmonyPatch(typeof(Player), "AddGold")]
        public static class GoldChangePatch
        {
            public static void Postfix(int amount)
            {
                if (amount > 0)
                    RunDataCollector.UpdateStatistics("GoldEarned", amount);
                else
                    RunDataCollector.UpdateStatistics("GoldSpent", -amount);
            }
        }

        // 击杀敌人补丁
        [HarmonyPatch(typeof(Enemy), "Die")]
        public static class EnemyDiePatch
        {
            public static void Postfix(Enemy __instance)
            {
                if (__instance.IsElite)
                    RunDataCollector.UpdateStatistics("EliteKilled", 1);
                else if (__instance.IsBoss)
                    RunDataCollector.UpdateStatistics("BossKilled", 1);
                else
                    RunDataCollector.UpdateStatistics("EnemyKilled", 1);
            }
        }

        // 路线节点访问补丁
        [HarmonyPatch(typeof(MapManager), "VisitNode")]
        public static class MapNodeVisitPatch
        {
            public static void Postfix(MapNode node)
            {
                var routeNode = new RouteNode
                {
                    Floor = node.Floor,
                    Type = ConvertNodeType(node.NodeType),
                    Name = node.NodeName,
                    IsVisited = true,
                    Position = node.Position
                };

                RunDataCollector.AddRouteNode(routeNode);
            }
        }

        // 格挡获得补丁
        [HarmonyPatch(typeof(Player), "GainBlock")]
        public static class BlockGainPatch
        {
            public static void Postfix(int block)
            {
                RunDataCollector.UpdateStatistics("BlockGained", block);
            }
        }

        // 回合结束补丁
        [HarmonyPatch(typeof(CombatManager), "EndTurn")]
        public static class TurnEndPatch
        {
            public static void Postfix()
            {
                if (RunDataCollector.CurrentRun != null)
                {
                    RunDataCollector.CurrentRun.Statistics.TurnsPlayed++;
                }
            }
        }

        // 休息点访问补丁
        [HarmonyPatch(typeof(RestSite), "Visit")]
        public static class RestSiteVisitPatch
        {
            public static void Postfix()
            {
                if (RunDataCollector.CurrentRun != null)
                {
                    RunDataCollector.CurrentRun.Statistics.RestSiteVisits++;
                }
            }
        }

        // 商店访问补丁
        [HarmonyPatch(typeof(Shop), "Visit")]
        public static class ShopVisitPatch
        {
            public static void Postfix()
            {
                if (RunDataCollector.CurrentRun != null)
                {
                    RunDataCollector.CurrentRun.Statistics.ShopVisits++;
                }
            }
        }

        // 事件访问补丁
        [HarmonyPatch(typeof(EventManager), "TriggerEvent")]
        public static class EventTriggerPatch
        {
            public static void Postfix()
            {
                if (RunDataCollector.CurrentRun != null)
                {
                    RunDataCollector.CurrentRun.Statistics.EventsEncountered++;
                }
            }
        }

        private static NodeType ConvertNodeType(object gameNodeType)
        {
            // 根据游戏实际的NodeType枚举进行转换
            // 这里需要根据游戏实际代码进行调整
            return NodeType.Monster;
        }
    }
}
