using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using STS2_RunShowcase.Data;
using UnityEngine;

namespace STS2_RunShowcase.Core
{
    public class RunDataCollector
    {
        private static RunData _currentRun;
        private static bool _isCollecting;

        public static RunData CurrentRun => _currentRun;
        public static bool IsCollecting => _isCollecting;

        public static void StartCollecting(string characterName, string seed)
        {
            _currentRun = new RunData
            {
                RunId = Guid.NewGuid().ToString(),
                CharacterName = characterName,
                Seed = seed,
                StartTime = DateTime.Now
            };
            _isCollecting = true;
            Plugin.Log.LogInfo($"Started collecting run data for {characterName} with seed {seed}");
        }

        public static void StopCollecting(bool isVictory, int floorReached, int score)
        {
            if (_currentRun == null) return;

            _currentRun.EndTime = DateTime.Now;
            _currentRun.IsVictory = isVictory;
            _currentRun.FloorReached = floorReached;
            _currentRun.Score = score;
            _isCollecting = false;

            Plugin.Log.LogInfo($"Stopped collecting run data. Victory: {isVictory}, Floor: {floorReached}");
        }

        public static void AddRouteNode(RouteNode node)
        {
            if (_currentRun == null || !_isCollecting) return;
            _currentRun.Route.Add(node);
        }

        public static void AddCard(CardInfo card, bool isUsed = false)
        {
            if (_currentRun == null || !_isCollecting) return;

            if (isUsed)
            {
                var existingCard = _currentRun.UsedCards.FirstOrDefault(c => c.CardId == card.CardId);
                if (existingCard != null)
                {
                    existingCard.TimesPlayed++;
                }
                else
                {
                    card.TimesPlayed = 1;
                    _currentRun.UsedCards.Add(card);
                }
            }
            else
            {
                if (!_currentRun.DeckCards.Any(c => c.CardId == card.CardId))
                {
                    _currentRun.DeckCards.Add(card);
                }
            }
        }

        public static void AddRelic(RelicInfo relic)
        {
            if (_currentRun == null || !_isCollecting) return;
            if (!_currentRun.Relics.Any(r => r.RelicId == relic.RelicId))
            {
                _currentRun.Relics.Add(relic);
            }
        }

        public static void AddPotion(PotionInfo potion)
        {
            if (_currentRun == null || !_isCollecting) return;
            var existingPotion = _currentRun.Potions.FirstOrDefault(p => p.PotionId == potion.PotionId);
            if (existingPotion != null)
            {
                existingPotion.TimesUsed++;
            }
            else
            {
                potion.TimesUsed = 1;
                _currentRun.Potions.Add(potion);
            }
        }

        public static void UpdateStatistics(string statName, int value)
        {
            if (_currentRun == null || !_isCollecting) return;

            switch (statName)
            {
                case "DamageDealt":
                    _currentRun.Statistics.TotalDamageDealt += value;
                    if (value > _currentRun.Statistics.MaxDamageInOneTurn)
                        _currentRun.Statistics.MaxDamageInOneTurn = value;
                    break;
                case "DamageTaken":
                    _currentRun.Statistics.TotalDamageTaken += value;
                    break;
                case "CardsPlayed":
                    _currentRun.Statistics.TotalCardsPlayed += value;
                    break;
                case "GoldEarned":
                    _currentRun.Statistics.TotalGoldEarned += value;
                    break;
                case "GoldSpent":
                    _currentRun.Statistics.TotalGoldSpent += value;
                    break;
                case "EnemyKilled":
                    _currentRun.Statistics.EnemiesKilled += value;
                    break;
                case "EliteKilled":
                    _currentRun.Statistics.ElitesKilled += value;
                    break;
                case "BossKilled":
                    _currentRun.Statistics.BossesKilled += value;
                    break;
                case "BlockGained":
                    if (value > _currentRun.Statistics.MaxBlockInOneTurn)
                        _currentRun.Statistics.MaxBlockInOneTurn = value;
                    break;
            }
        }

        public static void SetCustomTitle(string title)
        {
            if (_currentRun == null) return;
            _currentRun.CustomTitle = title;
        }

        public static void SetBackgroundImage(string imagePath)
        {
            if (_currentRun == null) return;
            _currentRun.BackgroundImagePath = imagePath;
        }

        public static RunData GetCurrentRunData()
        {
            return _currentRun;
        }

        public static void ClearCurrentRun()
        {
            _currentRun = null;
            _isCollecting = false;
        }
    }
}
