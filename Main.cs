using System.Collections;
using MelonLoader;
using UnityEngine;
using GHPC.State;
using GHPC.Camera;
using GHPC.Player;
using CinematicTools;

[assembly: MelonInfo(typeof(CinematicToolsMod), "Cinematic Tools", "1.0.0", "RoyZ")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace CinematicTools
{
    public class CinematicToolsMod : MelonMod
    {
        public static MelonPreferences_Category cfg;

        // 配置项
        public static MelonPreferences_Entry<KeyCode> menuKey;
        public static MelonPreferences_Entry<KeyCode> saveKeyframeKey;
        public static MelonPreferences_Entry<KeyCode> playPathKey;
        public static MelonPreferences_Entry<bool> autoDumpOnStart;
        public static MelonPreferences_Entry<int> defaultLanguage;
        public static MelonPreferences_Entry<float> uiScale;
        public static MelonPreferences_Entry<int> apiServerPort;

        // 游戏管理器引用
        private GameObject gameManager;
        public static CameraManager cameraManager;
        public static PlayerInput playerInput;

        // 功能控制器
        public static CameraPathController pathController;
        public static TimeController timeController;
        public static CinematicUI cinematicUI;
        public static DynamicAPIExecutor dynamicAPIExecutor;
        public static APIServer apiServer;
        public static DepthOfFieldController dofController;

        public IEnumerator GetGameManagers(GameState _)
        {
            gameManager = GameObject.Find("_APP_GHPC_");
            if (gameManager != null)
            {
                cameraManager = gameManager.GetComponent<CameraManager>();
                playerInput = gameManager.GetComponent<PlayerInput>();

                if (dofController != null)
                {
                    dofController.Initialize();
                }
            }
            yield break;
        }

        public override void OnInitializeMelon()
        {
            cfg = MelonPreferences.CreateCategory("CinematicTools");

            // 键位配置
            menuKey = cfg.CreateEntry("MenuKey", KeyCode.F9);
            menuKey.Comment = "Open/Close Menu - 打开/关闭菜单";

            saveKeyframeKey = cfg.CreateEntry("SaveKeyframeKey", KeyCode.F5);
            saveKeyframeKey.Comment = "Save Current Camera Keyframe - 保存当前镜头关键帧";

            playPathKey = cfg.CreateEntry("PlayPathKey", KeyCode.F6);
            playPathKey.Comment = "Play/Stop Camera Path - 播放/停止镜头路径";

            // API Dump 设置
            autoDumpOnStart = cfg.CreateEntry("AutoDumpOnStart", false);
            autoDumpOnStart.Comment = "Automatically dump game API information on start - 启动时自动转储游戏信息";

            // 语言设置 (0 = English, 1 = Chinese)
            defaultLanguage = cfg.CreateEntry("DefaultLanguage", 0);
            defaultLanguage.Comment = "Default language (0=English, 1=Chinese) - 默认语言";

            // UI 缩放设置
            uiScale = cfg.CreateEntry("UIScale", 1.0f);
            uiScale.Comment = "UI Scale for high resolution displays - UI缩放（适用于高分辨率显示器）";

            // API 服务器端口设置
            apiServerPort = cfg.CreateEntry("APIServerPort", 8828);
            apiServerPort.Comment = "API Server Port (default: 8828) - API服务器端口";

            // 设置语言
            LocalizationManager.SetLanguage((Language)defaultLanguage.Value);

            MelonLogger.Msg("========================================");
            MelonLogger.Msg(LocalizationManager.Get("log_mod_loaded"));
            MelonLogger.Msg(LocalizationManager.Get("log_hotkey_menu"));
            MelonLogger.Msg(LocalizationManager.Get("log_hotkey_save_keyframe"));
            MelonLogger.Msg(LocalizationManager.Get("log_hotkey_play_path"));
            MelonLogger.Msg("========================================");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            // 跳过菜单场景
            if (sceneName == "MainMenu2_Scene" || sceneName == "MainMenu2-1_Scene" ||
                sceneName == "LOADER_MENU" || sceneName == "LOADER_INITIAL" || sceneName == "t64_menu")
            {
                return;
            }

            // 在游戏场景中初始化
            StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(GetGameManagers), GameStatePriority.Medium);
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            if (pathController == null)
            {
                GameObject controllerObj = new GameObject("CinematicToolsController");
                GameObject.DontDestroyOnLoad(controllerObj);

                pathController = controllerObj.AddComponent<CameraPathController>();
                timeController = controllerObj.AddComponent<TimeController>();
                cinematicUI = controllerObj.AddComponent<CinematicUI>();
                dynamicAPIExecutor = controllerObj.AddComponent<DynamicAPIExecutor>();
                dofController = new DepthOfFieldController();

                // 自动转储 API 信息（如果启用）
                if (autoDumpOnStart.Value)
                {
                    MelonLogger.Msg(LocalizationManager.Get("log_auto_dumping"));
                    APIDumpTool.DumpGameInfo();
                }
            }
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(menuKey.Value))
            {
                cinematicUI?.ToggleMenu();
            }

            if (Input.GetKeyDown(saveKeyframeKey.Value))
            {
                pathController?.SaveCurrentKeyframe();
            }

            if (Input.GetKeyDown(playPathKey.Value))
            {
                pathController?.TogglePlayback();
            }
        }
    }
}
