using System.Collections.Generic;
using MelonLoader;

namespace CinematicTools
{
    public enum Language
    {
        English,
        Chinese
    }

    public static class LocalizationManager
    {
        public static Language CurrentLanguage { get; private set; } = Language.English;

        private static Dictionary<string, Dictionary<Language, string>> translations = new Dictionary<string, Dictionary<Language, string>>()
        {
            // Menu titles
            { "menu_title", new Dictionary<Language, string> { { Language.English, "Cinematic Tools Control Panel" }, { Language.Chinese, "电影工具控制面板" } } },

            // Keyframe management
            { "keyframe_management", new Dictionary<Language, string> { { Language.English, "=== Keyframe Management ===" }, { Language.Chinese, "=== 关键帧管理 ===" } } },
            { "save_current_camera", new Dictionary<Language, string> { { Language.English, "Save Current Camera (F5)" }, { Language.Chinese, "保存当前镜头 (F5)" } } },
            { "saved_keyframes_count", new Dictionary<Language, string> { { Language.English, "Saved Keyframes Count: {0}" }, { Language.Chinese, "已保存关键帧数量: {0}" } } },
            { "keyframe_list", new Dictionary<Language, string> { { Language.English, "Keyframe List:" }, { Language.Chinese, "关键帧列表:" } } },
            { "current", new Dictionary<Language, string> { { Language.English, "[Current]" }, { Language.Chinese, "[当前]" } } },
            { "delete", new Dictionary<Language, string> { { Language.English, "Delete" }, { Language.Chinese, "删除" } } },
            { "clear_all_keyframes", new Dictionary<Language, string> { { Language.English, "Clear All Keyframes" }, { Language.Chinese, "清除所有关键帧" } } },
            { "move_up", new Dictionary<Language, string> { { Language.English, "↑" }, { Language.Chinese, "↑" } } },
            { "move_down", new Dictionary<Language, string> { { Language.English, "↓" }, { Language.Chinese, "↓" } } },
            { "rename", new Dictionary<Language, string> { { Language.English, "Rename" }, { Language.Chinese, "重命名" } } },
            { "rename_keyframe", new Dictionary<Language, string> { { Language.English, "Rename Keyframe #{0}" }, { Language.Chinese, "重命名关键帧 #{0}" } } },
            { "new_name", new Dictionary<Language, string> { { Language.English, "New Name:" }, { Language.Chinese, "新名称:" } } },
            { "confirm", new Dictionary<Language, string> { { Language.English, "Confirm" }, { Language.Chinese, "确认" } } },
            { "cancel", new Dictionary<Language, string> { { Language.English, "Cancel" }, { Language.Chinese, "取消" } } },
            { "edit", new Dictionary<Language, string> { { Language.English, "Edit" }, { Language.Chinese, "编辑" } } },
            { "edit_keyframe", new Dictionary<Language, string> { { Language.English, "Edit Keyframe" }, { Language.Chinese, "编辑关键帧" } } },
            { "editing_keyframe", new Dictionary<Language, string> { { Language.English, "Editing Keyframe" }, { Language.Chinese, "正在编辑关键帧" } } },
            { "position", new Dictionary<Language, string> { { Language.English, "Position" }, { Language.Chinese, "位置" } } },
            { "rotation", new Dictionary<Language, string> { { Language.English, "Rotation" }, { Language.Chinese, "旋转" } } },
            { "fov", new Dictionary<Language, string> { { Language.English, "FOV" }, { Language.Chinese, "视野" } } },
            { "apply", new Dictionary<Language, string> { { Language.English, "Apply" }, { Language.Chinese, "应用" } } },
            { "set", new Dictionary<Language, string> { { Language.English, "Set" }, { Language.Chinese, "设置" } } },
            { "reset_to_keyframe", new Dictionary<Language, string> { { Language.English, "Reset View to Keyframe" }, { Language.Chinese, "回正到关键帧视角" } } },
            { "duration", new Dictionary<Language, string> { { Language.English, "Duration" }, { Language.Chinese, "持续时间" } } },
            { "duration_seconds", new Dictionary<Language, string> { { Language.English, "Duration (seconds):" }, { Language.Chinese, "持续时间（秒）:" } } },

            // Depth of Field
            { "dof", new Dictionary<Language, string> { { Language.English, "Depth of Field" }, { Language.Chinese, "景深" } } },
            { "enable_dof", new Dictionary<Language, string> { { Language.English, "Enable DOF" }, { Language.Chinese, "启用景深" } } },
            { "focus_distance", new Dictionary<Language, string> { { Language.English, "Focus" }, { Language.Chinese, "焦距" } } },
            { "aperture", new Dictionary<Language, string> { { Language.English, "Aperture" }, { Language.Chinese, "光圈" } } },
            { "focal_length", new Dictionary<Language, string> { { Language.English, "Focal" }, { Language.Chinese, "焦段" } } },
            { "preset_closeup", new Dictionary<Language, string> { { Language.English, "Close-Up" }, { Language.Chinese, "近景" } } },
            { "preset_tank", new Dictionary<Language, string> { { Language.English, "Tank" }, { Language.Chinese, "坦克" } } },
            { "preset_wide", new Dictionary<Language, string> { { Language.English, "Wide" }, { Language.Chinese, "远景" } } },
            { "preset_portrait", new Dictionary<Language, string> { { Language.English, "Portrait" }, { Language.Chinese, "人像" } } },

            // Easing types
            { "easing_type", new Dictionary<Language, string> { { Language.English, "Easing Type" }, { Language.Chinese, "缓动类型" } } },
            { "position_easing", new Dictionary<Language, string> { { Language.English, "Position Easing" }, { Language.Chinese, "位置缓动" } } },
            { "rotation_easing", new Dictionary<Language, string> { { Language.English, "Rotation Easing" }, { Language.Chinese, "旋转缓动" } } },
            { "fov_easing", new Dictionary<Language, string> { { Language.English, "FOV Easing" }, { Language.Chinese, "视野缓动" } } },
            { "dof_easing", new Dictionary<Language, string> { { Language.English, "DOF Easing" }, { Language.Chinese, "景深缓动" } } },
            { "easing_linear", new Dictionary<Language, string> { { Language.English, "Linear" }, { Language.Chinese, "线性" } } },
            { "easing_easein", new Dictionary<Language, string> { { Language.English, "EaseIn" }, { Language.Chinese, "渐入" } } },
            { "easing_easeout", new Dictionary<Language, string> { { Language.English, "EaseOut" }, { Language.Chinese, "渐出" } } },
            { "easing_easeinout", new Dictionary<Language, string> { { Language.English, "EaseInOut" }, { Language.Chinese, "渐入渐出" } } },

            // Path playback
            { "path_playback", new Dictionary<Language, string> { { Language.English, "=== Path Playback Control ===" }, { Language.Chinese, "=== 路径播放控制 ===" } } },
            { "stop_playback", new Dictionary<Language, string> { { Language.English, "Stop Playback (F6)" }, { Language.Chinese, "停止播放 (F6)" } } },
            { "start_playback", new Dictionary<Language, string> { { Language.English, "Start Playback (F6)" }, { Language.Chinese, "开始播放 (F6)" } } },
            { "use_smoothing", new Dictionary<Language, string> { { Language.English, "Use Smooth Interpolation" }, { Language.Chinese, "使用平滑插值" } } },
            { "loop_playback", new Dictionary<Language, string> { { Language.English, "Loop Playback" }, { Language.Chinese, "循环播放" } } },
            { "need_two_keyframes", new Dictionary<Language, string> { { Language.English, "Need at least 2 keyframes to play path" }, { Language.Chinese, "需要至少 2 个关键帧才能播放路径" } } },

            // Time control
            { "time_control", new Dictionary<Language, string> { { Language.English, "=== Time Control ===" }, { Language.Chinese, "=== 时间控制 ===" } } },
            { "resume", new Dictionary<Language, string> { { Language.English, "Resume" }, { Language.Chinese, "恢复" } } },
            { "pause", new Dictionary<Language, string> { { Language.English, "Pause" }, { Language.Chinese, "暂停" } } },
            { "normal_speed", new Dictionary<Language, string> { { Language.English, "Normal Speed" }, { Language.Chinese, "正常速度" } } },
            { "slow_motion", new Dictionary<Language, string> { { Language.English, "Slow Motion" }, { Language.Chinese, "慢动作" } } },
            { "time_scale", new Dictionary<Language, string> { { Language.English, "Time Scale: {0:F2}x" }, { Language.Chinese, "时间缩放: {0:F2}x" } } },

            // Config files
            { "config_files", new Dictionary<Language, string> { { Language.English, "=== Config Files ===" }, { Language.Chinese, "=== 配置文件 ===" } } },
            { "save_config", new Dictionary<Language, string> { { Language.English, "Save Config" }, { Language.Chinese, "保存配置" } } },
            { "load_config", new Dictionary<Language, string> { { Language.English, "Load Config" }, { Language.Chinese, "加载配置" } } },

            // API Dump
            { "api_dump", new Dictionary<Language, string> { { Language.English, "=== API Dump Tool ===" }, { Language.Chinese, "=== API 转储工具 ===" } } },
            { "dump_game_info", new Dictionary<Language, string> { { Language.English, "Dump Game Info" }, { Language.Chinese, "转储游戏信息" } } },
            { "auto_dump_on_start", new Dictionary<Language, string> { { Language.English, "Auto Dump on Start" }, { Language.Chinese, "启动时自动转储" } } },

            // Settings
            { "settings", new Dictionary<Language, string> { { Language.English, "=== Settings ===" }, { Language.Chinese, "=== 设置 ===" } } },
            { "language", new Dictionary<Language, string> { { Language.English, "Language:" }, { Language.Chinese, "语言:" } } },
            { "english", new Dictionary<Language, string> { { Language.English, "English" }, { Language.Chinese, "English" } } },
            { "chinese", new Dictionary<Language, string> { { Language.English, "中文" }, { Language.Chinese, "中文" } } },

            // Hotkeys
            { "hotkeys", new Dictionary<Language, string> { { Language.English, "=== Hotkeys ===" }, { Language.Chinese, "=== 快捷键 ===" } } },
            { "hotkey_menu", new Dictionary<Language, string> { { Language.English, "F9 - Open/Close Menu" }, { Language.Chinese, "F9 - 打开/关闭菜单" } } },
            { "hotkey_save", new Dictionary<Language, string> { { Language.English, "F5 - Save Current Camera" }, { Language.Chinese, "F5 - 保存当前镜头" } } },
            { "hotkey_play", new Dictionary<Language, string> { { Language.English, "F6 - Play/Stop Path" }, { Language.Chinese, "F6 - 播放/停止路径" } } },

            // Messages
            { "controller_not_initialized", new Dictionary<Language, string> { { Language.English, "Controller not initialized" }, { Language.Chinese, "控制器未初始化" } } },

            // Logger messages - Time Control
            { "log_unpause_first", new Dictionary<Language, string> { { Language.English, "Please unpause first" }, { Language.Chinese, "请先取消暂停" } } },
            { "log_slow_motion_enabled", new Dictionary<Language, string> { { Language.English, "Slow motion enabled ({0}x)" }, { Language.Chinese, "慢动作已启用 ({0}x)" } } },
            { "log_slow_motion_disabled", new Dictionary<Language, string> { { Language.English, "Slow motion disabled" }, { Language.Chinese, "慢动作已禁用" } } },
            { "log_game_paused", new Dictionary<Language, string> { { Language.English, "Game paused" }, { Language.Chinese, "游戏已暂停" } } },
            { "log_game_resumed", new Dictionary<Language, string> { { Language.English, "Game resumed" }, { Language.Chinese, "游戏已恢复" } } },
            { "log_slow_motion_speed_set", new Dictionary<Language, string> { { Language.English, "Slow motion speed set to {0}x" }, { Language.Chinese, "慢动作速度设置为 {0}x" } } },

            // Logger messages - Config Manager
            { "log_config_dir_created", new Dictionary<Language, string> { { Language.English, "Created config directory: {0}" }, { Language.Chinese, "创建配置目录: {0}" } } },
            { "log_path_controller_not_init", new Dictionary<Language, string> { { Language.English, "Path controller not initialized" }, { Language.Chinese, "路径控制器未初始化" } } },
            { "log_config_saved", new Dictionary<Language, string> { { Language.English, "Config saved to: {0}" }, { Language.Chinese, "配置已保存到: {0}" } } },
            { "log_keyframes_saved", new Dictionary<Language, string> { { Language.English, "Saved {0} keyframes" }, { Language.Chinese, "保存了 {0} 个关键帧" } } },
            { "log_save_config_failed", new Dictionary<Language, string> { { Language.English, "Failed to save config: {0}" }, { Language.Chinese, "保存配置失败: {0}" } } },
            { "log_config_not_found", new Dictionary<Language, string> { { Language.English, "Config file not found: {0}" }, { Language.Chinese, "配置文件不存在: {0}" } } },
            { "log_config_loaded", new Dictionary<Language, string> { { Language.English, "Config loaded: {0}" }, { Language.Chinese, "配置已加载: {0}" } } },
            { "log_keyframes_loaded", new Dictionary<Language, string> { { Language.English, "Loaded {0} keyframes" }, { Language.Chinese, "加载了 {0} 个关键帧" } } },
            { "log_config_created", new Dictionary<Language, string> { { Language.English, "Config created: {0}" }, { Language.Chinese, "配置创建时间: {0}" } } },
            { "log_load_config_failed", new Dictionary<Language, string> { { Language.English, "Failed to load config: {0}" }, { Language.Chinese, "加载配置失败: {0}" } } },
            { "log_get_config_list_failed", new Dictionary<Language, string> { { Language.English, "Failed to get config list: {0}" }, { Language.Chinese, "获取配置列表失败: {0}" } } },
            { "log_config_deleted", new Dictionary<Language, string> { { Language.English, "Deleted config: {0}" }, { Language.Chinese, "已删除配置: {0}" } } },
            { "log_delete_config_failed", new Dictionary<Language, string> { { Language.English, "Failed to delete config: {0}" }, { Language.Chinese, "删除配置失败: {0}" } } },

            // Logger messages - Camera Path Controller
            { "log_camera_not_found", new Dictionary<Language, string> { { Language.English, "Active camera not found" }, { Language.Chinese, "未找到活动相机" } } },
            { "log_keyframe_saved", new Dictionary<Language, string> { { Language.English, "Saved keyframe #{0}: {1}" }, { Language.Chinese, "已保存关键帧 #{0}: {1}" } } },
            { "log_keyframe_index_out_of_range", new Dictionary<Language, string> { { Language.English, "Keyframe index out of range: {0}" }, { Language.Chinese, "关键帧索引超出范围: {0}" } } },
            { "log_jumped_to_keyframe", new Dictionary<Language, string> { { Language.English, "Jumped to keyframe #{0}" }, { Language.Chinese, "跳转到关键帧 #{0}" } } },
            { "log_need_two_keyframes", new Dictionary<Language, string> { { Language.English, "At least 2 keyframes required to play path!" }, { Language.Chinese, "至少需要 2 个关键帧才能播放路径!" } } },
            { "log_playback_started", new Dictionary<Language, string> { { Language.English, "Starting camera path playback (duration: {0:F2}sec)" }, { Language.Chinese, "开始播放镜头路径 (总时长: {0:F2}秒)" } } },
            { "log_playback_stopped", new Dictionary<Language, string> { { Language.English, "Stopped camera path playback" }, { Language.Chinese, "停止播放镜头路径" } } },
            { "log_segment_timestamp", new Dictionary<Language, string> { { Language.English, "Segment {0}-{1}: Using timestamp diff {2:F2}sec" }, { Language.Chinese, "段 {0}-{1}: 使用时间戳差 {2:F2}秒" } } },
            { "log_segment_calculated", new Dictionary<Language, string> { { Language.English, "Segment {0}-{1}: Using calculated duration {2:F2}sec" }, { Language.Chinese, "段 {0}-{1}: 使用计算持续时间 {2:F2}秒" } } },
            { "log_keyframe_deleted", new Dictionary<Language, string> { { Language.English, "Deleted keyframe #{0}" }, { Language.Chinese, "已删除关键帧 #{0}" } } },
            { "log_all_keyframes_cleared", new Dictionary<Language, string> { { Language.English, "Cleared all keyframes" }, { Language.Chinese, "已清除所有关键帧" } } },
            { "log_source_index_out_of_range", new Dictionary<Language, string> { { Language.English, "Source index out of range: {0}" }, { Language.Chinese, "源索引超出范围: {0}" } } },
            { "log_target_index_out_of_range", new Dictionary<Language, string> { { Language.English, "Target index out of range: {0}" }, { Language.Chinese, "目标索引超出范围: {0}" } } },
            { "log_keyframe_moved", new Dictionary<Language, string> { { Language.English, "Moved keyframe from position {0} to {1}" }, { Language.Chinese, "已将关键帧从位置 {0} 移动到 {1}" } } },
            { "log_keyframe_name_empty", new Dictionary<Language, string> { { Language.English, "Keyframe name cannot be empty!" }, { Language.Chinese, "关键帧名称不能为空!" } } },
            { "log_keyframe_renamed", new Dictionary<Language, string> { { Language.English, "Renamed keyframe #{0} from '{1}' to '{2}'" }, { Language.Chinese, "已将关键帧 #{0} 从 '{1}' 重命名为 '{2}'" } } },
            { "log_creating_cinematic_camera", new Dictionary<Language, string> { { Language.English, "Starting to create cinematic camera..." }, { Language.Chinese, "开始创建电影相机..." } } },
            { "log_camera_component_error", new Dictionary<Language, string> { { Language.English, "Cannot get Camera component from cloned GameObject!" }, { Language.Chinese, "无法从复制的 GameObject 获取 Camera 组件!" } } },
            { "log_cinematic_camera_created", new Dictionary<Language, string> { { Language.English, "Cinematic camera created successfully" }, { Language.Chinese, "电影相机创建完成" } } },
            { "log_playback_completed_restart", new Dictionary<Language, string> { { Language.English, "Camera path playback completed, restarting" }, { Language.Chinese, "镜头路径播放完毕，重新开始" } } },
            { "log_playback_completed_stopped", new Dictionary<Language, string> { { Language.English, "Camera path playback completed, stopped" }, { Language.Chinese, "镜头路径播放完毕，已停止" } } },
            { "log_get_thermal_failed", new Dictionary<Language, string> { { Language.English, "Failed to get thermal state: {0}" }, { Language.Chinese, "获取热成像状态失败: {0}" } } },
            { "log_flir_instance_null", new Dictionary<Language, string> { { Language.English, "FLIRCamera.Instance is null, cannot toggle thermal" }, { Language.Chinese, "FLIRCamera.Instance 为 null，无法切换热成像" } } },
            { "log_thermal_toggled", new Dictionary<Language, string> { { Language.English, "Toggled thermal state: {0}" }, { Language.Chinese, "已切换热成像状态: {0}" } } },
            { "log_thermal_on", new Dictionary<Language, string> { { Language.English, "ON" }, { Language.Chinese, "开启" } } },
            { "log_thermal_off", new Dictionary<Language, string> { { Language.English, "OFF" }, { Language.Chinese, "关闭" } } },
            { "log_thermal_already", new Dictionary<Language, string> { { Language.English, "Thermal state is already: {0}, no need to toggle" }, { Language.Chinese, "热成像状态已经是: {0}，无需切换" } } },
            { "log_apply_thermal_failed", new Dictionary<Language, string> { { Language.English, "Failed to apply thermal state: {0}" }, { Language.Chinese, "应用热成像状态失败: {0}" } } },

            // Logger messages - Main
            { "log_mod_loaded", new Dictionary<Language, string> { { Language.English, "Cinematic Tools Mod Loaded!" }, { Language.Chinese, "电影工具 Mod 已加载！" } } },
            { "log_hotkey_menu", new Dictionary<Language, string> { { Language.English, "F9 - Open Menu" }, { Language.Chinese, "F9 - 打开菜单" } } },
            { "log_hotkey_save_keyframe", new Dictionary<Language, string> { { Language.English, "F5 - Save Keyframe" }, { Language.Chinese, "F5 - 保存镜头关键帧" } } },
            { "log_hotkey_play_path", new Dictionary<Language, string> { { Language.English, "F6 - Play Path" }, { Language.Chinese, "F6 - 播放镜头路径" } } },
            { "log_auto_dumping", new Dictionary<Language, string> { { Language.English, "Auto-dumping game API information..." }, { Language.Chinese, "自动转储游戏 API 信息..." } } },

            // Logger messages - AssemblyAnalyzer
            { "log_export_thermal_start", new Dictionary<Language, string> { { Language.English, "Starting to export thermal-related types..." }, { Language.Chinese, "开始导出热成像相关类型..." } } },
            { "log_export_completed", new Dictionary<Language, string> { { Language.English, "Export completed! Files saved at: {0}" }, { Language.Chinese, "导出完成！文件保存在: {0}" } } },
            { "log_export_failed", new Dictionary<Language, string> { { Language.English, "Export failed: {0}" }, { Language.Chinese, "导出失败: {0}" } } },
            { "log_export_all_api_start", new Dictionary<Language, string> { { Language.English, "Starting to export all game API..." }, { Language.Chinese, "开始导出所有游戏 API..." } } },
            { "log_exported_file", new Dictionary<Language, string> { { Language.English, "Exported: {0}" }, { Language.Chinese, "已导出: {0}" } } },
            { "log_stack_trace", new Dictionary<Language, string> { { Language.English, "Stack trace: {0}" }, { Language.Chinese, "堆栈跟踪: {0}" } } },
            { "log_exported_namespace", new Dictionary<Language, string> { { Language.English, "Exported: {0} ({1} types)" }, { Language.Chinese, "已导出: {0} ({1} 个类型)" } } },
            { "log_export_namespace_failed", new Dictionary<Language, string> { { Language.English, "Failed to export namespace {0}: {1}" }, { Language.Chinese, "导出命名空间失败 {0}: {1}" } } },

            // Logger messages - APIServer
            { "log_api_server_running", new Dictionary<Language, string> { { Language.English, "API Server is already running" }, { Language.Chinese, "API 服务器已经在运行" } } },
            { "log_api_server_started", new Dictionary<Language, string> { { Language.English, "API Server Started: http://127.0.0.1:{0}/" }, { Language.Chinese, "API 服务器已启动: http://127.0.0.1:{0}/" } } },
            { "log_api_endpoints", new Dictionary<Language, string> { { Language.English, "Available Endpoints:" }, { Language.Chinese, "可用端点:" } } },
            { "log_api_start_failed", new Dictionary<Language, string> { { Language.English, "Failed to start API server: {0}" }, { Language.Chinese, "启动 API 服务器失败: {0}" } } },
            { "log_api_server_stopped", new Dictionary<Language, string> { { Language.English, "API Server stopped" }, { Language.Chinese, "API 服务器已停止" } } },

            // Logger messages - DynamicAPIExecutor
            { "log_executing_code", new Dictionary<Language, string> { { Language.English, "Executing dynamic code:" }, { Language.Chinese, "执行动态代码:" } } },
            { "log_execute_success_result", new Dictionary<Language, string> { { Language.English, "Execution successful, result: {0}" }, { Language.Chinese, "执行成功，返回值: {0}" } } },
            { "log_execute_success_null", new Dictionary<Language, string> { { Language.English, "Execution successful, result: null" }, { Language.Chinese, "执行成功，返回值: null" } } },
            { "log_execute_failed", new Dictionary<Language, string> { { Language.English, "Execution failed: {0}" }, { Language.Chinese, "执行失败: {0}" } } },

            // Logger messages - CameraStateMonitor
            { "log_monitor_start", new Dictionary<Language, string> { { Language.English, "Started monitoring CameraManager state changes" }, { Language.Chinese, "开始监控 CameraManager 状态变化" } } },
            { "log_monitor_hint", new Dictionary<Language, string> { { Language.English, "Press N to toggle thermal and observe changes" }, { Language.Chinese, "请切换热成像（按 N 键）来观察变化" } } },
            { "log_monitor_stop", new Dictionary<Language, string> { { Language.English, "Stopped monitoring CameraManager state" }, { Language.Chinese, "停止监控 CameraManager 状态" } } },

            // Logger messages - APIDumpTool
            { "log_dump_dir_created", new Dictionary<Language, string> { { Language.English, "Created API dump directory: {0}" }, { Language.Chinese, "创建 API 转储目录: {0}" } } },
            { "log_dump_saved", new Dictionary<Language, string> { { Language.English, "API dump saved to: {0}" }, { Language.Chinese, "API 转储已保存到: {0}" } } },
            { "log_dump_failed", new Dictionary<Language, string> { { Language.English, "Failed to dump API info: {0}" }, { Language.Chinese, "转储 API 信息失败: {0}" } } },

            // Logger messages - CinematicUI
            { "log_camera_script_disabled", new Dictionary<Language, string> { { Language.English, "Disabled camera control script: {0}" }, { Language.Chinese, "已禁用相机控制脚本: {0}" } } },
            { "log_keyframe_updated", new Dictionary<Language, string> { { Language.English, "Updated keyframe #{0}" }, { Language.Chinese, "已更新关键帧 #{0}" } } },
            { "log_parse_failed", new Dictionary<Language, string> { { Language.English, "Failed to parse value: {0}" }, { Language.Chinese, "解析数值失败: {0}" } } },

            // Logger messages - BlurManager
            { "log_blur_disabled", new Dictionary<Language, string> { { Language.English, "Disabled BlurManager for cinematic playback" }, { Language.Chinese, "已禁用 BlurManager 以进行电影播放" } } },
            { "log_blur_restored", new Dictionary<Language, string> { { Language.English, "Restored BlurManager" }, { Language.Chinese, "已恢复 BlurManager" } } },

            // Logger messages - Language
            { "log_language_changed", new Dictionary<Language, string> { { Language.English, "Language changed to: {0}" }, { Language.Chinese, "语言已切换为: {0}" } } },
        };

        public static string Get(string key)
        {
            if (translations.ContainsKey(key) && translations[key].ContainsKey(CurrentLanguage))
            {
                return translations[key][CurrentLanguage];
            }
            return key;
        }

        public static string Get(string key, params object[] args)
        {
            string text = Get(key);
            return string.Format(text, args);
        }

        public static void SetLanguage(Language language)
        {
            CurrentLanguage = language;
            MelonLogger.Msg(LocalizationManager.Get("log_language_changed", language));
        }

        public static void ToggleLanguage()
        {
            CurrentLanguage = CurrentLanguage == Language.English ? Language.Chinese : Language.English;
            MelonLogger.Msg(LocalizationManager.Get("log_language_changed", CurrentLanguage));
        }
    }
}
