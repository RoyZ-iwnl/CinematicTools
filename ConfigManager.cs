using System;
using System.Collections.Generic;
using System.IO;
using MelonLoader;
using Newtonsoft.Json;
using UnityEngine;

namespace CinematicTools
{
    [Serializable]
    public class CameraConfig
    {
        public List<CameraKeyframe> keyframes;
        public bool useSmoothing;
        public string createdDate;

        public CameraConfig()
        {
            keyframes = new List<CameraKeyframe>();
            createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }

    public static class ConfigManager
    {
        private static string configDirectory = Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, "CinematicTools");
        private static string defaultConfigPath = Path.Combine(configDirectory, "camera_config.json");

        static ConfigManager()
        {
            if (!Directory.Exists(configDirectory))
            {
                Directory.CreateDirectory(configDirectory);
                MelonLogger.Msg(LocalizationManager.Get("log_config_dir_created", configDirectory));
            }
        }

        public static void SaveConfig(List<CameraKeyframe> keyframes, string filename = null)
        {
            try
            {
                var pathController = CinematicToolsMod.pathController;
                if (pathController == null)
                {
                    MelonLogger.Error(LocalizationManager.Get("log_path_controller_not_init"));
                    return;
                }

                CameraConfig config = new CameraConfig
                {
                    keyframes = keyframes,
                    useSmoothing = pathController.useSmoothing
                };

                string path = filename != null ? Path.Combine(configDirectory, filename) : defaultConfigPath;
                string json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(path, json);

                MelonLogger.Msg(LocalizationManager.Get("log_config_saved", path));
                MelonLogger.Msg(LocalizationManager.Get("log_keyframes_saved", keyframes.Count));
            }
            catch (Exception ex)
            {
                MelonLogger.Error(LocalizationManager.Get("log_save_config_failed", ex.Message));
            }
        }

        public static List<CameraKeyframe> LoadConfig(string filename = null)
        {
            try
            {
                string path = filename != null ? Path.Combine(configDirectory, filename) : defaultConfigPath;

                if (!File.Exists(path))
                {
                    MelonLogger.Warning(LocalizationManager.Get("log_config_not_found", path));
                    return null;
                }

                string json = File.ReadAllText(path);
                CameraConfig config = JsonConvert.DeserializeObject<CameraConfig>(json);

                var pathController = CinematicToolsMod.pathController;
                if (pathController != null)
                {
                    pathController.useSmoothing = config.useSmoothing;
                }

                MelonLogger.Msg(LocalizationManager.Get("log_config_loaded", path));
                MelonLogger.Msg(LocalizationManager.Get("log_keyframes_loaded", config.keyframes.Count));
                MelonLogger.Msg(LocalizationManager.Get("log_config_created", config.createdDate));

                return config.keyframes;
            }
            catch (Exception ex)
            {
                MelonLogger.Error(LocalizationManager.Get("log_load_config_failed", ex.Message));
                return null;
            }
        }

        public static List<string> GetSavedConfigs()
        {
            try
            {
                var files = Directory.GetFiles(configDirectory, "*.json");
                List<string> configNames = new List<string>();

                foreach (var file in files)
                {
                    configNames.Add(Path.GetFileName(file));
                }

                return configNames;
            }
            catch (Exception ex)
            {
                MelonLogger.Error(LocalizationManager.Get("log_get_config_list_failed", ex.Message));
                return new List<string>();
            }
        }

        public static void ExportConfig(List<CameraKeyframe> keyframes, string filename)
        {
            if (!filename.EndsWith(".json"))
            {
                filename += ".json";
            }
            SaveConfig(keyframes, filename);
        }

        public static void DeleteConfig(string filename)
        {
            try
            {
                string path = Path.Combine(configDirectory, filename);
                if (File.Exists(path))
                {
                    File.Delete(path);
                    MelonLogger.Msg(LocalizationManager.Get("log_config_deleted", filename));
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error(LocalizationManager.Get("log_delete_config_failed", ex.Message));
            }
        }
    }
}
