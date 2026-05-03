using Godot;
using System;
using System.IO;

namespace STS2_RunShowcase
{
    /// <summary>
    /// 配置管理器 - 使用INI格式配置文件
    /// </summary>
    public static class ConfigManager
    {
        private static string _configPath;
        private static Config _config;

        // 配置项
        public static bool EnableMod { get; set; } = true;
        public static bool AutoSaveRunHistory { get; set; } = false;
        public static string SaveDirectory { get; set; } = "RunShowcase";
        public static int ImageQuality { get; set; } = 95;
        public static bool ShowCardList { get; set; } = true;
        public static bool ShowRouteMap { get; set; } = true;
        public static bool ShowRunStats { get; set; } = true;

        public static void Init()
        {
            _configPath = Path.Combine(
                OS.GetExecutablePath().GetBaseDir(),
                "mods",
                "STS2-RunShowcase",
                "config.ini");

            LoadConfig();
        }

        private static void LoadConfig()
        {
            try
            {
                if (!File.Exists(_configPath))
                {
                    Plugin.LogInfo("Config file not found, creating default config...");
                    SaveConfig();
                    return;
                }

                _config = new ConfigFile();
                Error err = _config.Load(_configPath);

                if (err != Error.Ok)
                {
                    Plugin.LogError($"Failed to load config: {err}");
                    return;
                }

                // 读取配置
                EnableMod = _config.GetValue("general", "enabled", true).AsBool();
                AutoSaveRunHistory = _config.GetValue("general", "auto_save", false).AsBool();
                SaveDirectory = _config.GetValue("paths", "save_directory", "RunShowcase").AsString();
                ImageQuality = _config.GetValue("image", "quality", 95).AsInt32();
                ShowCardList = _config.GetValue("display", "show_card_list", true).AsBool();
                ShowRouteMap = _config.GetValue("display", "show_route_map", true).AsBool();
                ShowRunStats = _config.GetValue("display", "show_stats", true).AsBool();

                Plugin.LogInfo("Config loaded successfully.");
            }
            catch (Exception ex)
            {
                Plugin.LogError($"Failed to load config: {ex.Message}");
            }
        }

        public static void SaveConfig()
        {
            try
            {
                if (_config == null)
                {
                    _config = new ConfigFile();
                }

                // 保存配置
                _config.SetValue("general", "enabled", EnableMod);
                _config.SetValue("general", "auto_save", AutoSaveRunHistory);
                _config.SetValue("paths", "save_directory", SaveDirectory);
                _config.SetValue("image", "quality", ImageQuality);
                _config.SetValue("display", "show_card_list", ShowCardList);
                _config.SetValue("display", "show_route_map", ShowRouteMap);
                _config.SetValue("display", "show_stats", ShowRunStats);

                // 确保目录存在
                string dir = Path.GetDirectoryName(_configPath);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                _config.Save(_configPath);
                Plugin.LogInfo("Config saved successfully.");
            }
            catch (Exception ex)
            {
                Plugin.LogError($"Failed to save config: {ex.Message}");
            }
        }

        public static void Set(string section, string key, Variant value)
        {
            if (_config == null)
            {
                _config = new ConfigFile();
            }

            _config.SetValue(section, key, value);
            SaveConfig();
        }

        public static Variant Get(string section, string key, Variant defaultValue = default)
        {
            if (_config == null)
            {
                return defaultValue;
            }

            return _config.GetValue(section, key, defaultValue);
        }
    }
}
