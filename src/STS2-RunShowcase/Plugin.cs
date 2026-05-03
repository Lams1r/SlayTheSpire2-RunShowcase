using Godot;
using System;

namespace STS2_RunShowcase
{
    /// <summary>
    /// STS2-RunShowcase Mod 入口点
    /// 杀戮尖塔2 Mod 主类
    /// </summary>
    public class Plugin : Node
    {
        public static Plugin Instance { get; private set; }
        public static string ModName => "STS2-RunShowcase";
        public static string ModVersion => "1.0.0";

        private RunShowcaseMod _mod;

        public override void _Ready()
        {
            Instance = this;
            GD.Print($"{ModName} v{ModVersion} is loading...");

            try
            {
                // 初始化配置
                ConfigManager.Init();

                // 初始化Mod
                _mod = new RunShowcaseMod();
                _mod.Initialize();

                GD.Print($"{ModName} loaded successfully!");
            }
            catch (Exception ex)
            {
                GD.PrintErr($"{ModName} failed to load: {ex.Message}");
                GD.PrintErr(ex.StackTrace);
            }
        }

        public override void _Process(float delta)
        {
            _mod?.Update(delta);
        }

        public override void _ExitTree()
        {
            _mod?.Cleanup();
            Instance = null;
            GD.Print($"{ModName} unloaded.");
        }

        public static void LogInfo(string message)
        {
            GD.Print($"[{ModName}] {message}");
        }

        public static void LogWarning(string message)
        {
            GD.PrintWarp($"[{ModName}] WARNING: {message}");
        }

        public static void LogError(string message)
        {
            GD.PrintErr($"[{ModName}] ERROR: {message}");
        }
    }
}
