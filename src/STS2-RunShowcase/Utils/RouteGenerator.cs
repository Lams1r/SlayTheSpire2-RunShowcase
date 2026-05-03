using System;
using System.Collections.Generic;
using STS2_RunShowcase.Data;
using UnityEngine;

namespace STS2_RunShowcase.Utils
{
    public class RouteGenerator
    {
        private System.Random _random;
        private int _seed;

        public RouteGenerator(string seed)
        {
            _seed = seed.GetHashCode();
            _random = new System.Random(_seed);
        }

        public List<RouteNode> GenerateRoute(int totalFloors = 50)
        {
            List<RouteNode> route = new List<RouteNode>();

            for (int floor = 0; floor < totalFloors; floor++)
            {
                RouteNode node = GenerateNode(floor, totalFloors);
                route.Add(node);
            }

            // 设置连接关系
            for (int i = 0; i < route.Count - 1; i++)
            {
                route[i].ConnectedNodes.Add(i + 1);
            }

            return route;
        }

        private RouteNode GenerateNode(int floor, int totalFloors)
        {
            NodeType nodeType;
            string nodeName;

            // 第一层固定为怪物
            if (floor == 0)
            {
                nodeType = NodeType.Monster;
                nodeName = "Monster Battle";
            }
            // 最后一层固定为Boss
            else if (floor == totalFloors - 1)
            {
                nodeType = NodeType.Boss;
                nodeName = "Final Boss";
            }
            // 每10层一个Boss
            else if ((floor + 1) % 10 == 0)
            {
                nodeType = NodeType.Boss;
                nodeName = $"Boss Floor {floor + 1}";
            }
            // 其他层随机生成
            else
            {
                nodeType = GetRandomNodeType(floor);
                nodeName = GetNodeName(nodeType, floor);
            }

            return new RouteNode
            {
                Floor = floor,
                Type = nodeType,
                Name = nodeName,
                IsVisited = false,
                Position = GetNodePosition(floor, nodeType)
            };
        }

        private NodeType GetRandomNodeType(int floor)
        {
            int roll = _random.Next(100);

            // 根据层数调整概率
            if (floor < 10)
            {
                // 前期：更多怪物和事件
                if (roll < 50) return NodeType.Monster;
                if (roll < 70) return NodeType.Event;
                if (roll < 85) return NodeType.Elite;
                if (roll < 95) return NodeType.Rest;
                return NodeType.Shop;
            }
            else if (floor < 20)
            {
                // 中期：平衡分布
                if (roll < 35) return NodeType.Monster;
                if (roll < 55) return NodeType.Elite;
                if (roll < 70) return NodeType.Event;
                if (roll < 85) return NodeType.Rest;
                if (roll < 95) return NodeType.Shop;
                return NodeType.Treasure;
            }
            else
            {
                // 后期：更多精英和商店
                if (roll < 25) return NodeType.Monster;
                if (roll < 50) return NodeType.Elite;
                if (roll < 65) return NodeType.Rest;
                if (roll < 80) return NodeType.Shop;
                if (roll < 90) return NodeType.Event;
                return NodeType.Treasure;
            }
        }

        private string GetNodeName(NodeType nodeType, int floor)
        {
            switch (nodeType)
            {
                case NodeType.Monster:
                    string[] monsters = { "Goblin", "Slime", "Cultist", "Jaw Worm", "Louse" };
                    return monsters[_random.Next(monsters.Length)];

                case NodeType.Elite:
                    string[] elites = { "Gremlin Nob", "Lagavulin", "Sentry", "Book of Stabbing", "Gremlin Leader" };
                    return elites[_random.Next(elites.Length)];

                case NodeType.Rest:
                    return "Rest Site";

                case NodeType.Shop:
                    return "Merchant";

                case NodeType.Event:
                    string[] events = { "Mysterious Sphere", "Living Wall", "Bonfire Spirits", "Fountain", "Golden Idol" };
                    return events[_random.Next(events.Length)];

                case NodeType.Treasure:
                    return "Treasure Chest";

                case NodeType.Boss:
                    string[] bosses = { "The Guardian", "Hexaghost", "Slime Boss", "Automaton", "Champ" };
                    return bosses[_random.Next(bosses.Length)];

                default:
                    return "Unknown";
            }
        }

        private Vector2 GetNodePosition(int floor, NodeType nodeType)
        {
            // 根据节点类型生成不同的位置
            float x = 0;

            switch (nodeType)
            {
                case NodeType.Monster:
                    x = _random.Next(-2, 3);
                    break;
                case NodeType.Elite:
                    x = _random.Next(-3, 4);
                    break;
                case NodeType.Rest:
                    x = _random.Next(-1, 2);
                    break;
                case NodeType.Shop:
                    x = _random.Next(-2, 3);
                    break;
                case NodeType.Event:
                    x = _random.Next(-3, 4);
                    break;
                case NodeType.Treasure:
                    x = _random.Next(-2, 3);
                    break;
                case NodeType.Boss:
                    x = 0;
                    break;
            }

            return new Vector2(x, floor);
        }

        public static List<RouteNode> MarkVisitedRoute(List<RouteNode> generatedRoute, List<RouteNode> actualRoute)
        {
            List<RouteNode> markedRoute = new List<RouteNode>();

            foreach (var node in generatedRoute)
            {
                RouteNode markedNode = new RouteNode
                {
                    Floor = node.Floor,
                    Type = node.Type,
                    Name = node.Name,
                    Position = node.Position,
                    ConnectedNodes = node.ConnectedNodes,
                    IsVisited = false
                };

                // 检查是否在实际路线中
                foreach (var actualNode in actualRoute)
                {
                    if (actualNode.Floor == node.Floor &&
                        actualNode.Position.x == node.Position.x)
                    {
                        markedNode.IsVisited = true;
                        break;
                    }
                }

                markedRoute.Add(markedNode);
            }

            return markedRoute;
        }
    }
}
