using System.Collections.Generic;
using UnityEngine;
using MelonLoader;

namespace CinematicTools
{
    public class CinematicUI : MonoBehaviour
    {
        private bool showMenu = false;
        private bool showDebugMenu = false;
        private bool showKeyframeEditWindow = false;
        private Rect windowRect = new Rect(20, 20, 450, 650);
        private Rect debugWindowRect = new Rect(500, 20, 400, 1000);
        private Rect keyframeEditWindowRect = new Rect(500, 20, 450, 1000);
        private Vector2 scrollPosition = Vector2.zero;
        private Vector2 debugScrollPosition = Vector2.zero;

        private int editingKeyframeIndex = -1;
        private bool isRenamingKeyframe = false;
        private int renamingKeyframeIndex = -1;
        private string renameInputText = "";

        // 关键帧编辑的临时变量
        private string editPosX = "";
        private string editPosY = "";
        private string editPosZ = "";
        private string editFov = "";
        private string editDuration = "";
        private string editFocusDistance = "";
        private string editAperture = "";
        private string editFocalLength = "";
        private bool editEnableDOF = false;

        // 速度输入的临时变量

        // API 服务器配置输入
        private string inputServerPort = "";

        // 景深控制输入
        private string inputFocusDistance = "";
        private string inputAperture = "";
        private string inputFocalLength = "";

        private CursorLockMode previousCursorLockMode;
        private bool previousCursorVisible;
        private bool previousPlayerInputEnabled;
        private float previousTimeScale;
        private List<MonoBehaviour> disabledCameraScripts = new List<MonoBehaviour>();

        // 用于阻止输入的标志
        private bool blockInput = false;

        // 保存相机的原始位置和旋转
        private Vector3 lockedCameraPosition;
        private Quaternion lockedCameraRotation;
        private float lockedCameraFov;

        public void ToggleMenu()
        {
            showMenu = !showMenu;

            if (showMenu)
            {
                // 保存当前鼠标状态
                previousCursorLockMode = Cursor.lockState;
                previousCursorVisible = Cursor.visible;

                // 显示鼠标并解锁
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                // 保存并暂停时间，防止游戏继续运行
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;

                // 同步 TimeController 的暂停状态
                if (CinematicToolsMod.timeController != null)
                {
                    CinematicToolsMod.timeController.isPaused = true;
                }

                // 启用输入阻止
                blockInput = true;

                // 锁定相机位置和旋转
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    lockedCameraPosition = mainCam.transform.position;
                    lockedCameraRotation = mainCam.transform.rotation;
                    lockedCameraFov = mainCam.fieldOfView;
                }

                // 禁用玩家输入
                if (CinematicToolsMod.playerInput != null)
                {
                    previousPlayerInputEnabled = CinematicToolsMod.playerInput.enabled;
                    CinematicToolsMod.playerInput.enabled = false;
                }

                // 禁用相机管理器（如果存在）
                if (CinematicToolsMod.cameraManager != null)
                {
                    CinematicToolsMod.cameraManager.enabled = false;
                }

                // 禁用相机上的输入控制脚本（但保留视觉效果脚本）
                if (mainCam != null)
                {
                    disabledCameraScripts.Clear();
                    MonoBehaviour[] scripts = mainCam.GetComponents<MonoBehaviour>();

                    // 需要保留的视觉效果组件类型名称
                    string[] visualEffectComponents = new string[]
                    {
                        "PostProcessLayer",
                        "AmplifyOcclusionEffect",
                        "NatureRendererCameraSettings",
                        "NatureRendererDefaultSettings",
                        "KeepDepthTexture",
                        "FlareLayer",
                        "GlobalNonJitter"
                    };

                    foreach (var script in scripts)
                    {
                        if (script != null && script.enabled)
                        {
                            string typeName = script.GetType().Name;
                            bool isVisualEffect = false;

                            // 检查是否是视觉效果组件
                            foreach (string effectName in visualEffectComponents)
                            {
                                if (typeName.Contains(effectName))
                                {
                                    isVisualEffect = true;
                                    break;
                                }
                            }

                            // 只禁用非视觉效果的脚本
                            if (!isVisualEffect)
                            {
                                script.enabled = false;
                                disabledCameraScripts.Add(script);
                                MelonLogger.Msg(LocalizationManager.Get("log_camera_script_disabled", typeName));
                            }
                        }
                    }
                }
            }
            else
            {
                // 禁用输入阻止
                blockInput = false;

                // 恢复之前的鼠标状态
                Cursor.lockState = previousCursorLockMode;
                Cursor.visible = previousCursorVisible;

                // 恢复时间
                Time.timeScale = previousTimeScale;

                // 同步 TimeController 的暂停状态
                if (CinematicToolsMod.timeController != null)
                {
                    CinematicToolsMod.timeController.isPaused = (previousTimeScale == 0f);
                }

                // 恢复玩家输入
                if (CinematicToolsMod.playerInput != null)
                {
                    CinematicToolsMod.playerInput.enabled = previousPlayerInputEnabled;
                }

                // 恢复相机管理器
                if (CinematicToolsMod.cameraManager != null)
                {
                    CinematicToolsMod.cameraManager.enabled = true;
                }

                // 恢复相机 transform 到锁定位置（关键帧预览位置），再让游戏控制器接管
                Camera closeCam = Camera.main;
                if (closeCam != null)
                {
                    closeCam.transform.position = lockedCameraPosition;
                    closeCam.transform.rotation = lockedCameraRotation;
                    closeCam.fieldOfView = lockedCameraFov;
                }

                // 恢复之前禁用的相机脚本
                foreach (var script in disabledCameraScripts)
                {
                    if (script != null)
                    {
                        script.enabled = true;
                    }
                }
                disabledCameraScripts.Clear();
            }
        }

        // 更新锁定的相机位置（用于关键帧预览）
        public void UpdateLockedCameraPosition()
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                lockedCameraPosition = mainCam.transform.position;
                lockedCameraRotation = mainCam.transform.rotation;
                lockedCameraFov = mainCam.fieldOfView;
            }
        }

        void Update()
        {
            // 当菜单打开时，重置鼠标增量
            if (blockInput)
            {
                Input.ResetInputAxes();
            }
        }

        void LateUpdate()
        {
            // 在 LateUpdate 中锁定相机，覆盖所有其他脚本的相机控制
            // 但如果正在播放路径，则不锁定（允许运镜）
            if (blockInput)
            {
                var pathController = CinematicToolsMod.pathController;
                if (pathController != null && !pathController.isPlaying)
                {
                    Camera mainCam = Camera.main;
                    if (mainCam != null)
                    {
                        mainCam.transform.position = lockedCameraPosition;
                        mainCam.transform.rotation = lockedCameraRotation;
                        mainCam.fieldOfView = lockedCameraFov;
                    }
                }
            }
        }

        void OnGUI()
        {
            if (!showMenu) return;

            // 应用 UI 缩放
            float scale = CinematicToolsMod.uiScale.Value;
            Matrix4x4 originalMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            // 调整窗口位置和大小以适应缩放
            Rect scaledWindowRect = new Rect(
                windowRect.x / scale,
                windowRect.y / scale,
                windowRect.width,
                windowRect.height
            );

            scaledWindowRect = GUI.Window(0, scaledWindowRect, DrawWindow, LocalizationManager.Get("menu_title"));

            // 更新原始窗口位置
            windowRect.x = scaledWindowRect.x * scale;
            windowRect.y = scaledWindowRect.y * scale;

            if (showDebugMenu)
            {
                Rect scaledDebugRect = new Rect(
                    debugWindowRect.x / scale,
                    debugWindowRect.y / scale,
                    debugWindowRect.width,
                    debugWindowRect.height
                );

                scaledDebugRect = GUI.Window(1, scaledDebugRect, DrawDebugWindow, "Debug Menu");

                debugWindowRect.x = scaledDebugRect.x * scale;
                debugWindowRect.y = scaledDebugRect.y * scale;
            }

            if (showKeyframeEditWindow)
            {
                Rect scaledEditRect = new Rect(
                    keyframeEditWindowRect.x / scale,
                    keyframeEditWindowRect.y / scale,
                    keyframeEditWindowRect.width,
                    keyframeEditWindowRect.height
                );

                scaledEditRect = GUI.Window(2, scaledEditRect, DrawKeyframeEditWindow, LocalizationManager.Get("edit_keyframe"));

                keyframeEditWindowRect.x = scaledEditRect.x * scale;
                keyframeEditWindowRect.y = scaledEditRect.y * scale;
            }

            // 恢复原始矩阵
            GUI.matrix = originalMatrix;
        }

        void DrawWindow(int windowID)
        {
            var pathController = CinematicToolsMod.pathController;
            var timeController = CinematicToolsMod.timeController;

            if (pathController == null || timeController == null)
            {
                GUILayout.Label(LocalizationManager.Get("controller_not_initialized"));
                return;
            }

            scrollPosition = GUILayout.BeginScrollView(scrollPosition);

            // ===== 语言设置 =====
            GUILayout.Label(LocalizationManager.Get("settings"), GUI.skin.box);
            GUILayout.Space(5);
            GUILayout.BeginHorizontal();
            GUILayout.Label(LocalizationManager.Get("language"));
            if (GUILayout.Button(LocalizationManager.Get("english"), GUILayout.Width(80)))
            {
                LocalizationManager.SetLanguage(Language.English);
                CinematicToolsMod.defaultLanguage.Value = 0;
            }
            if (GUILayout.Button(LocalizationManager.Get("chinese"), GUILayout.Width(80)))
            {
                LocalizationManager.SetLanguage(Language.Chinese);
                CinematicToolsMod.defaultLanguage.Value = 1;
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(15);

            // ===== 关键帧管理 =====
            GUILayout.Label(LocalizationManager.Get("keyframe_management"), GUI.skin.box);
            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalizationManager.Get("save_current_camera"), GUILayout.Height(30)))
            {
                pathController.SaveCurrentKeyframe();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10);
            GUILayout.Label(LocalizationManager.Get("saved_keyframes_count", pathController.keyframes.Count));

            // 显示所有关键帧
            if (pathController.keyframes.Count > 0)
            {
                GUILayout.Space(5);
                GUILayout.Label(LocalizationManager.Get("keyframe_list"), GUI.skin.box);

                for (int i = 0; i < pathController.keyframes.Count; i++)
                {
                    var keyframe = pathController.keyframes[i];

                    // 如果正在重命名这个关键帧
                    if (isRenamingKeyframe && renamingKeyframeIndex == i)
                    {
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(LocalizationManager.Get("new_name"));
                        renameInputText = GUILayout.TextField(renameInputText, GUILayout.Width(150));

                        if (GUILayout.Button(LocalizationManager.Get("confirm"), GUILayout.Width(50)))
                        {
                            if (!string.IsNullOrEmpty(renameInputText))
                            {
                                pathController.RenameKeyframe(i, renameInputText);
                                isRenamingKeyframe = false;
                                renamingKeyframeIndex = -1;
                            }
                        }

                        if (GUILayout.Button(LocalizationManager.Get("cancel"), GUILayout.Width(50)))
                        {
                            isRenamingKeyframe = false;
                            renamingKeyframeIndex = -1;
                        }
                        GUILayout.EndHorizontal();
                    }
                    else
                    {
                        GUILayout.BeginHorizontal();

                        string label = $"#{i + 1}: {keyframe.name}";
                        if (i == pathController.currentKeyframeIndex)
                        {
                            label = $"{LocalizationManager.Get("current")} {label}";
                        }

                        if (GUILayout.Button(label, GUILayout.Width(180)))
                        {
                            OpenKeyframeEditWindow(i);
                        }

                        // 上移按钮
                        if (GUILayout.Button(LocalizationManager.Get("move_up"), GUILayout.Width(30)))
                        {
                            pathController.MoveKeyframe(i, i - 1);
                        }

                        // 下移按钮
                        if (GUILayout.Button(LocalizationManager.Get("move_down"), GUILayout.Width(30)))
                        {
                            pathController.MoveKeyframe(i, i + 1);
                        }

                        // 重命名按钮
                        if (GUILayout.Button(LocalizationManager.Get("rename"), GUILayout.Width(60)))
                        {
                            isRenamingKeyframe = true;
                            renamingKeyframeIndex = i;
                            renameInputText = keyframe.name;
                        }

                        // 编辑按钮
                        if (GUILayout.Button(LocalizationManager.Get("edit"), GUILayout.Width(50)))
                        {
                            OpenKeyframeEditWindow(i);
                        }

                        // 删除按钮
                        if (GUILayout.Button(LocalizationManager.Get("delete"), GUILayout.Width(50)))
                        {
                            pathController.DeleteKeyframe(i);
                        }

                        GUILayout.EndHorizontal();
                    }
                }

                GUILayout.Space(5);
                if (GUILayout.Button(LocalizationManager.Get("clear_all_keyframes"), GUILayout.Height(25)))
                {
                    pathController.ClearAllKeyframes();
                }
            }

            GUILayout.Space(15);

            // ===== 路径播放控制 =====
            GUILayout.Label(LocalizationManager.Get("path_playback"), GUI.skin.box);
            GUILayout.Space(5);

            if (pathController.keyframes.Count >= 2)
            {
                string playButtonText = pathController.isPlaying ?
                    LocalizationManager.Get("stop_playback") :
                    LocalizationManager.Get("start_playback");

                if (GUILayout.Button(playButtonText, GUILayout.Height(30)))
                {
                    pathController.TogglePlayback();
                }

                GUILayout.Space(10);

                pathController.useSmoothing = GUILayout.Toggle(pathController.useSmoothing, LocalizationManager.Get("use_smoothing"));

                GUILayout.Space(5);

                pathController.loopPlayback = GUILayout.Toggle(pathController.loopPlayback, LocalizationManager.Get("loop_playback"));
            }
            else
            {
                GUILayout.Label(LocalizationManager.Get("need_two_keyframes"));
            }

            GUILayout.Space(15);

            // ===== 时间控制 =====
            GUILayout.Label(LocalizationManager.Get("time_control"), GUI.skin.box);
            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(timeController.isPaused ?
                LocalizationManager.Get("resume") :
                LocalizationManager.Get("pause")))
            {
                timeController.TogglePause();
            }
            if (GUILayout.Button(timeController.isSlowMotion ?
                LocalizationManager.Get("normal_speed") :
                LocalizationManager.Get("slow_motion")))
            {
                timeController.ToggleSlowMotion();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(5);
            GUILayout.Label(LocalizationManager.Get("time_scale", timeController.slowMotionScale));
            timeController.slowMotionScale = GUILayout.HorizontalSlider(timeController.slowMotionScale, 0.05f, 1f);

            GUILayout.Space(15);

            // ===== 配置文件 =====
            GUILayout.Label(LocalizationManager.Get("config_files"), GUI.skin.box);
            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalizationManager.Get("save_config")))
            {
                ConfigManager.SaveConfig(pathController.keyframes);
            }
            if (GUILayout.Button(LocalizationManager.Get("load_config")))
            {
                var loaded = ConfigManager.LoadConfig();
                if (loaded != null)
                {
                    pathController.keyframes = loaded;
                    pathController.currentKeyframeIndex = -1;
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(15);

            // ===== 调试菜单切换 =====
            GUILayout.Label(LocalizationManager.Get("settings"), GUI.skin.box);
            GUILayout.Space(5);

            showDebugMenu = GUILayout.Toggle(showDebugMenu, "Show Debug Menu");

            GUILayout.Space(5);

            // UI 缩放调整
            GUILayout.Label($"UI Scale: {CinematicToolsMod.uiScale.Value:F1}x");
            float newScale = GUILayout.HorizontalSlider(CinematicToolsMod.uiScale.Value, 0.5f, 3.0f);
            if (newScale != CinematicToolsMod.uiScale.Value)
            {
                CinematicToolsMod.uiScale.Value = newScale;
            }

            GUILayout.Space(15);

            // ===== 帮助信息 =====
            GUILayout.Label(LocalizationManager.Get("hotkeys"), GUI.skin.box);
            GUILayout.Label(LocalizationManager.Get("hotkey_menu"));
            GUILayout.Label(LocalizationManager.Get("hotkey_save"));
            GUILayout.Label(LocalizationManager.Get("hotkey_play"));

            GUILayout.EndScrollView();

            GUI.DragWindow();
        }

        void DrawDebugWindow(int windowID)
        {
            debugScrollPosition = GUILayout.BeginScrollView(debugScrollPosition);

            GUILayout.Label("=== Debug Tools ===", GUI.skin.box);
            GUILayout.Space(10);

            // ===== Dynamic API Executor =====
            GUILayout.Label("=== Dynamic API Executor ===", GUI.skin.box);
            GUILayout.Space(5);

            if (CinematicToolsMod.dynamicAPIExecutor != null)
            {
                GUILayout.Label("输入 C# 代码:");

                // 代码输入框
                string currentCode = CinematicToolsMod.dynamicAPIExecutor.GetCodeInput();
                string newCode = GUILayout.TextArea(currentCode, GUILayout.Height(60));
                if (newCode != currentCode)
                {
                    CinematicToolsMod.dynamicAPIExecutor.SetCodeInput(newCode);
                }

                // 执行按钮
                if (GUILayout.Button("Execute Code (执行代码)", GUILayout.Height(30)))
                {
                    CinematicToolsMod.dynamicAPIExecutor.ExecuteCode(newCode);
                }

                GUILayout.Space(5);

                // 显示上次执行结果
                GUILayout.Label("执行结果:");
                GUILayout.TextArea(CinematicToolsMod.dynamicAPIExecutor.GetLastResult(), GUILayout.Height(80));
            }
            else
            {
                GUILayout.Label("Dynamic API Executor not initialized", GUI.skin.box);
            }

            GUILayout.Space(15);

            // ===== Assembly Analyzer =====
            GUILayout.Label("=== Assembly Analyzer ===", GUI.skin.box);
            GUILayout.Space(5);

            if (GUILayout.Button("Export All Game API (导出完整游戏API)", GUILayout.Height(30)))
            {
                AssemblyAnalyzer.ExportAllGameAPI();
            }

            GUILayout.Space(15);

            // ===== API Server =====
            GUILayout.Label("=== API Server ===", GUI.skin.box);
            GUILayout.Space(5);

            bool isServerRunning = CinematicToolsMod.apiServer != null;
            string serverStatus = isServerRunning ? "运行中 (Running)" : "未启动 (Stopped)";
            GUILayout.Label($"状态 (Status): {serverStatus}");

            if (!isServerRunning)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("端口 (Port):", GUILayout.Width(80));
                if (string.IsNullOrEmpty(inputServerPort))
                    inputServerPort = CinematicToolsMod.apiServerPort.Value.ToString();
                inputServerPort = GUILayout.TextField(inputServerPort, GUILayout.Width(80));
                GUILayout.EndHorizontal();

                if (GUILayout.Button("启动 API 服务器 (Start Server)", GUILayout.Height(30)))
                {
                    if (int.TryParse(inputServerPort, out int port) && port > 0 && port < 65536)
                    {
                        CinematicToolsMod.apiServerPort.Value = port;
                        CinematicToolsMod.apiServer = new APIServer();
                        CinematicToolsMod.apiServer.Start();
                    }
                }
            }
            else
            {
                GUILayout.Label($"地址 (Address): http://127.0.0.1:{CinematicToolsMod.apiServerPort.Value}");

                if (GUILayout.Button("停止 API 服务器 (Stop Server)", GUILayout.Height(30)))
                {
                    CinematicToolsMod.apiServer.Stop();
                    CinematicToolsMod.apiServer = null;
                }
            }

            GUILayout.Space(15);

            // ===== Depth of Field =====
            GUILayout.Label("=== Depth of Field (景深) ===", GUI.skin.box);
            GUILayout.Space(5);

            if (CinematicToolsMod.dofController != null)
            {
                bool dofEnabled = CinematicToolsMod.dofController.IsEnabled;
                bool newEnabled = GUILayout.Toggle(dofEnabled, "Enable DOF (启用景深)");
                if (newEnabled != dofEnabled)
                {
                    CinematicToolsMod.dofController.SetEnabled(newEnabled);
                }

                if (newEnabled)
                {
                    GUILayout.Space(5);

                    // Focus Distance
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"Focus Distance (焦距): {CinematicToolsMod.dofController.FocusDistance:F1}m", GUILayout.Width(200));
                    if (string.IsNullOrEmpty(inputFocusDistance))
                        inputFocusDistance = CinematicToolsMod.dofController.FocusDistance.ToString("F1");
                    inputFocusDistance = GUILayout.TextField(inputFocusDistance, GUILayout.Width(60));
                    if (GUILayout.Button("Set", GUILayout.Width(40)))
                    {
                        if (float.TryParse(inputFocusDistance, out float val))
                            CinematicToolsMod.dofController.SetFocusDistance(val);
                    }
                    GUILayout.EndHorizontal();

                    // Aperture
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"Aperture (光圈): f/{CinematicToolsMod.dofController.Aperture:F1}", GUILayout.Width(200));
                    if (string.IsNullOrEmpty(inputAperture))
                        inputAperture = CinematicToolsMod.dofController.Aperture.ToString("F1");
                    inputAperture = GUILayout.TextField(inputAperture, GUILayout.Width(60));
                    if (GUILayout.Button("Set", GUILayout.Width(40)))
                    {
                        if (float.TryParse(inputAperture, out float val))
                            CinematicToolsMod.dofController.SetAperture(val);
                    }
                    GUILayout.EndHorizontal();

                    // Focal Length
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"Focal Length (焦段): {CinematicToolsMod.dofController.FocalLength:F0}mm", GUILayout.Width(200));
                    if (string.IsNullOrEmpty(inputFocalLength))
                        inputFocalLength = CinematicToolsMod.dofController.FocalLength.ToString("F0");
                    inputFocalLength = GUILayout.TextField(inputFocalLength, GUILayout.Width(60));
                    if (GUILayout.Button("Set", GUILayout.Width(40)))
                    {
                        if (float.TryParse(inputFocalLength, out float val))
                            CinematicToolsMod.dofController.SetFocalLength(val);
                    }
                    GUILayout.EndHorizontal();

                    GUILayout.Space(5);

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("Close-Up (近景)", GUILayout.Height(25)))
                    {
                        CinematicToolsMod.dofController.SetCloseUpMode();
                        inputFocusDistance = "2.0";
                        inputAperture = "1.4";
                        inputFocalLength = "85";
                    }
                    if (GUILayout.Button("Reset (重置)", GUILayout.Height(25)))
                    {
                        CinematicToolsMod.dofController.SetFocusDistance(10f);
                        CinematicToolsMod.dofController.SetAperture(5.6f);
                        CinematicToolsMod.dofController.SetFocalLength(50f);
                        inputFocusDistance = "10.0";
                        inputAperture = "5.6";
                        inputFocalLength = "50";
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Log", GUILayout.Height(25)))
                {
                    CinematicToolsMod.dofController.LogCurrentSettings();
                }
                if (GUILayout.Button("List Effects", GUILayout.Height(25)))
                {
                    CinematicToolsMod.dofController.ListAllPostProcessEffects();
                }
                if (GUILayout.Button("Disable Blur", GUILayout.Height(25)))
                {
                    CinematicToolsMod.dofController.DisableBlurEffects(true);
                }
                GUILayout.EndHorizontal();

                GUILayout.Space(5);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Toggle PreBlur", GUILayout.Height(25)))
                {
                    CinematicToolsMod.dofController.TogglePreBlur();
                }
                if (GUILayout.Button("Toggle Blur", GUILayout.Height(25)))
                {
                    CinematicToolsMod.dofController.ToggleBlur();
                }
                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();

            GUI.DragWindow();
        }

        // 打开关键帧编辑窗口
        private void OpenKeyframeEditWindow(int index)
        {
            var pathController = CinematicToolsMod.pathController;
            if (pathController == null || index < 0 || index >= pathController.keyframes.Count)
                return;

            // 跳转到该关键帧
            pathController.JumpToKeyframe(index);

            editingKeyframeIndex = index;
            var keyframe = pathController.keyframes[index];

            // 初始化编辑字段
            editPosX = keyframe.position.x.ToString("F2");
            editPosY = keyframe.position.y.ToString("F2");
            editPosZ = keyframe.position.z.ToString("F2");
            editFov = keyframe.fov.ToString("F2");

            // 最后一帧的 duration 不被使用，不显示
            if (index < pathController.keyframes.Count - 1)
                editDuration = keyframe.duration.ToString("F2");
            else
                editDuration = "10.00";

            // 初始化景深参数
            editEnableDOF = keyframe.enableDOF;
            editFocusDistance = keyframe.focusDistance.ToString("F1");
            editAperture = keyframe.aperture.ToString("F1");
            editFocalLength = keyframe.focalLength.ToString("F0");

            showKeyframeEditWindow = true;
        }

        // 绘制关键帧编辑窗口
        void DrawKeyframeEditWindow(int windowID)
        {
            var pathController = CinematicToolsMod.pathController;
            if (pathController == null || editingKeyframeIndex < 0 || editingKeyframeIndex >= pathController.keyframes.Count)
            {
                showKeyframeEditWindow = false;
                return;
            }

            var keyframe = pathController.keyframes[editingKeyframeIndex];

            GUILayout.Label($"{LocalizationManager.Get("editing_keyframe")}: #{editingKeyframeIndex + 1} - {keyframe.name}");
            GUILayout.Space(10);

            // 位置编辑
            GUILayout.Label(LocalizationManager.Get("position"), GUI.skin.box);

            // X 轴
            GUILayout.BeginHorizontal();
            GUILayout.Label("X:", GUILayout.Width(20));
            editPosX = GUILayout.TextField(editPosX, GUILayout.Width(80));
            GUILayout.EndHorizontal();
            if (float.TryParse(editPosX, out float tempX))
            {
                float newX = GUILayout.HorizontalSlider(tempX, -1000f, 1000f);
                if (Mathf.Abs(newX - tempX) > 0.01f)
                {
                    editPosX = newX.ToString("F2");
                }
            }

            // Y 轴
            GUILayout.BeginHorizontal();
            GUILayout.Label("Y:", GUILayout.Width(20));
            editPosY = GUILayout.TextField(editPosY, GUILayout.Width(80));
            GUILayout.EndHorizontal();
            if (float.TryParse(editPosY, out float tempY))
            {
                float newY = GUILayout.HorizontalSlider(tempY, -1000f, 1000f);
                if (Mathf.Abs(newY - tempY) > 0.01f)
                {
                    editPosY = newY.ToString("F2");
                }
            }

            // Z 轴
            GUILayout.BeginHorizontal();
            GUILayout.Label("Z:", GUILayout.Width(20));
            editPosZ = GUILayout.TextField(editPosZ, GUILayout.Width(80));
            GUILayout.EndHorizontal();
            if (float.TryParse(editPosZ, out float tempZ))
            {
                float newZ = GUILayout.HorizontalSlider(tempZ, -1000f, 1000f);
                if (Mathf.Abs(newZ - tempZ) > 0.01f)
                {
                    editPosZ = newZ.ToString("F2");
                }
            }

            GUILayout.Space(10);

            // FOV 编辑
            GUILayout.Label(LocalizationManager.Get("fov"), GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label("FOV:", GUILayout.Width(40));
            editFov = GUILayout.TextField(editFov, GUILayout.Width(80));
            GUILayout.EndHorizontal();
            if (float.TryParse(editFov, out float tempFov))
            {
                float newFov = GUILayout.HorizontalSlider(tempFov, 10f, 120f);
                if (Mathf.Abs(newFov - tempFov) > 0.01f)
                {
                    editFov = newFov.ToString("F2");
                }
            }

            GUILayout.Space(10);

            // 时间间隔编辑（最后一帧不显示）
            if (editingKeyframeIndex < pathController.keyframes.Count - 1)
            {
                GUILayout.Label(LocalizationManager.Get("duration"), GUI.skin.box);
                GUILayout.BeginHorizontal();
                GUILayout.Label(LocalizationManager.Get("duration_seconds"), GUILayout.Width(100));
                editDuration = GUILayout.TextField(editDuration, GUILayout.Width(80));
                GUILayout.EndHorizontal();
                if (float.TryParse(editDuration, out float tempDuration))
                {
                    float newDuration = GUILayout.HorizontalSlider(tempDuration, 0.1f, 30f);
                    if (Mathf.Abs(newDuration - tempDuration) > 0.01f)
                    {
                        editDuration = newDuration.ToString("F2");
                    }
                }
                GUILayout.Space(10);
            }

            // 景深编辑
            GUILayout.Label(LocalizationManager.Get("dof"), GUI.skin.box);
            bool prevEnableDOF = editEnableDOF;
            editEnableDOF = GUILayout.Toggle(editEnableDOF, LocalizationManager.Get("enable_dof"));
            if (editEnableDOF != prevEnableDOF && CinematicToolsMod.dofController != null)
                CinematicToolsMod.dofController.SetEnabled(editEnableDOF);

            if (editEnableDOF)
            {
                // Focus Distance
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{LocalizationManager.Get("focus_distance")}: {editFocusDistance}m", GUILayout.Width(100));
                editFocusDistance = GUILayout.TextField(editFocusDistance, GUILayout.Width(60));
                GUILayout.EndHorizontal();
                if (float.TryParse(editFocusDistance, out float fd))
                {
                    float newFd = GUILayout.HorizontalSlider(fd, 0.5f, 100f);
                    if (Mathf.Abs(newFd - fd) > 0.01f) editFocusDistance = newFd.ToString("F1");
                }

                // Aperture
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{LocalizationManager.Get("aperture")}: f/{editAperture}", GUILayout.Width(100));
                editAperture = GUILayout.TextField(editAperture, GUILayout.Width(60));
                GUILayout.EndHorizontal();
                if (float.TryParse(editAperture, out float ap))
                {
                    float newAp = GUILayout.HorizontalSlider(ap, 1.4f, 22f);
                    if (Mathf.Abs(newAp - ap) > 0.01f) editAperture = newAp.ToString("F1");
                }

                // Focal Length
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{LocalizationManager.Get("focal_length")}: {editFocalLength}mm", GUILayout.Width(100));
                editFocalLength = GUILayout.TextField(editFocalLength, GUILayout.Width(60));
                GUILayout.EndHorizontal();
                if (float.TryParse(editFocalLength, out float fl))
                {
                    float newFl = GUILayout.HorizontalSlider(fl, 24f, 200f);
                    if (Mathf.Abs(newFl - fl) > 0.01f) editFocalLength = newFl.ToString("F0");
                }

                // 预设按钮
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(LocalizationManager.Get("preset_closeup"), GUILayout.Width(70))) { editFocusDistance = "2"; editAperture = "1.4"; editFocalLength = "85"; }
                if (GUILayout.Button(LocalizationManager.Get("preset_tank"), GUILayout.Width(70))) { editFocusDistance = "15"; editAperture = "2.8"; editFocalLength = "50"; }
                if (GUILayout.Button(LocalizationManager.Get("preset_wide"), GUILayout.Width(70))) { editFocusDistance = "50"; editAperture = "8"; editFocalLength = "24"; }
                if (GUILayout.Button(LocalizationManager.Get("preset_portrait"), GUILayout.Width(70))) { editFocusDistance = "3"; editAperture = "1.8"; editFocalLength = "85"; }
                GUILayout.EndHorizontal();

                // 实时预览
                if (CinematicToolsMod.dofController != null)
                {
                    CinematicToolsMod.dofController.SetEnabled(true);
                    if (float.TryParse(editFocusDistance, out float pfd)) CinematicToolsMod.dofController.SetFocusDistance(pfd);
                    if (float.TryParse(editAperture, out float pap)) CinematicToolsMod.dofController.SetAperture(pap);
                    if (float.TryParse(editFocalLength, out float pfl)) CinematicToolsMod.dofController.SetFocalLength(pfl);
                }
            }

            GUILayout.Space(10);

            // Position Easing
            GUILayout.Label(LocalizationManager.Get("position_easing"), GUI.skin.box);
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(keyframe.positionEasing == EasingType.Linear, LocalizationManager.Get("easing_linear"))) keyframe.positionEasing = EasingType.Linear;
            if (GUILayout.Toggle(keyframe.positionEasing == EasingType.EaseIn, LocalizationManager.Get("easing_easein"))) keyframe.positionEasing = EasingType.EaseIn;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(keyframe.positionEasing == EasingType.EaseOut, LocalizationManager.Get("easing_easeout"))) keyframe.positionEasing = EasingType.EaseOut;
            if (GUILayout.Toggle(keyframe.positionEasing == EasingType.EaseInOut, LocalizationManager.Get("easing_easeinout"))) keyframe.positionEasing = EasingType.EaseInOut;
            GUILayout.EndHorizontal();

            // Rotation Easing
            GUILayout.Label(LocalizationManager.Get("rotation_easing"), GUI.skin.box);
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(keyframe.rotationEasing == EasingType.Linear, LocalizationManager.Get("easing_linear"))) keyframe.rotationEasing = EasingType.Linear;
            if (GUILayout.Toggle(keyframe.rotationEasing == EasingType.EaseIn, LocalizationManager.Get("easing_easein"))) keyframe.rotationEasing = EasingType.EaseIn;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(keyframe.rotationEasing == EasingType.EaseOut, LocalizationManager.Get("easing_easeout"))) keyframe.rotationEasing = EasingType.EaseOut;
            if (GUILayout.Toggle(keyframe.rotationEasing == EasingType.EaseInOut, LocalizationManager.Get("easing_easeinout"))) keyframe.rotationEasing = EasingType.EaseInOut;
            GUILayout.EndHorizontal();

            // FOV Easing
            GUILayout.Label(LocalizationManager.Get("fov_easing"), GUI.skin.box);
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(keyframe.fovEasing == EasingType.Linear, LocalizationManager.Get("easing_linear"))) keyframe.fovEasing = EasingType.Linear;
            if (GUILayout.Toggle(keyframe.fovEasing == EasingType.EaseIn, LocalizationManager.Get("easing_easein"))) keyframe.fovEasing = EasingType.EaseIn;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Toggle(keyframe.fovEasing == EasingType.EaseOut, LocalizationManager.Get("easing_easeout"))) keyframe.fovEasing = EasingType.EaseOut;
            if (GUILayout.Toggle(keyframe.fovEasing == EasingType.EaseInOut, LocalizationManager.Get("easing_easeinout"))) keyframe.fovEasing = EasingType.EaseInOut;
            GUILayout.EndHorizontal();

            // DOF Easing
            if (editEnableDOF)
            {
                GUILayout.Label(LocalizationManager.Get("dof_easing"), GUI.skin.box);
                GUILayout.BeginHorizontal();
                if (GUILayout.Toggle(keyframe.dofEasing == EasingType.Linear, LocalizationManager.Get("easing_linear"))) keyframe.dofEasing = EasingType.Linear;
                if (GUILayout.Toggle(keyframe.dofEasing == EasingType.EaseIn, LocalizationManager.Get("easing_easein"))) keyframe.dofEasing = EasingType.EaseIn;
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Toggle(keyframe.dofEasing == EasingType.EaseOut, LocalizationManager.Get("easing_easeout"))) keyframe.dofEasing = EasingType.EaseOut;
                if (GUILayout.Toggle(keyframe.dofEasing == EasingType.EaseInOut, LocalizationManager.Get("easing_easeinout"))) keyframe.dofEasing = EasingType.EaseInOut;
                GUILayout.EndHorizontal();
            }

            pathController.keyframes[editingKeyframeIndex] = keyframe;
            GUILayout.Space(10);

            // 应用和取消按钮
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(LocalizationManager.Get("apply"), GUILayout.Height(30)))
            {
                ApplyKeyframeEdit();
            }
            if (GUILayout.Button(LocalizationManager.Get("cancel"), GUILayout.Height(30)))
            {
                showKeyframeEditWindow = false;
            }
            GUILayout.EndHorizontal();

            GUI.DragWindow();
        }

        // 应用关键帧编辑
        private void ApplyKeyframeEdit()
        {
            var pathController = CinematicToolsMod.pathController;
            if (pathController == null || editingKeyframeIndex < 0 || editingKeyframeIndex >= pathController.keyframes.Count)
                return;

            try
            {
                float posX = float.Parse(editPosX);
                float posY = float.Parse(editPosY);
                float posZ = float.Parse(editPosZ);
                float fov = float.Parse(editFov);

                // 更新关键帧
                var keyframe = pathController.keyframes[editingKeyframeIndex];
                keyframe.position = new Vector3(posX, posY, posZ);
                keyframe.fov = fov;

                // 保存景深参数
                keyframe.enableDOF = editEnableDOF;
                keyframe.focusDistance = float.Parse(editFocusDistance);
                keyframe.aperture = float.Parse(editAperture);
                keyframe.focalLength = float.Parse(editFocalLength);

                // 保存持续时间（如果不是第一帧）
                if (editingKeyframeIndex < pathController.keyframes.Count - 1 && float.TryParse(editDuration, out float duration))
                    keyframe.duration = duration;

                pathController.keyframes[editingKeyframeIndex] = keyframe;

                // 跳转到该关键帧以实时预览
                pathController.JumpToKeyframe(editingKeyframeIndex);

                MelonLogger.Msg(LocalizationManager.Get("log_keyframe_updated", editingKeyframeIndex + 1));
                showKeyframeEditWindow = false;
            }
            catch (System.Exception ex)
            {
                MelonLogger.Error(LocalizationManager.Get("log_parse_failed", ex.Message));
            }
        }
    }
}
