using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using MelonLoader;
using GHPC.State;
using GHPC.Camera;
using GHPC.Player;

namespace CinematicTools
{
    public class APIDumpTool
    {
        private static string dumpDirectory = Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, "CinematicTools", "APIDumps");

        static APIDumpTool()
        {
            if (!Directory.Exists(dumpDirectory))
            {
                Directory.CreateDirectory(dumpDirectory);
                MelonLogger.Msg(LocalizationManager.Get("log_dump_dir_created", dumpDirectory));
            }
        }

        public static void DumpGameInfo()
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string filename = $"GameAPI_Dump_{timestamp}.txt";
                string filepath = Path.Combine(dumpDirectory, filename);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine("GHPC Cinematic Tools - API Dump");
                sb.AppendLine($"Generated: {DateTime.Now}");
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine();

                // Dump Camera.main info
                DumpCameraInfo(sb);

                // Dump GameState info
                DumpGameStateInfo(sb);

                // Dump CameraManager info
                DumpCameraManagerInfo(sb);

                // Dump PlayerInput info
                DumpPlayerInputInfo(sb);

                // Dump Scene info
                DumpSceneInfo(sb);

                // Dump Unity version
                DumpUnityInfo(sb);

                File.WriteAllText(filepath, sb.ToString());
                MelonLogger.Msg(LocalizationManager.Get("log_dump_saved", filepath));
            }
            catch (Exception ex)
            {
                MelonLogger.Error(LocalizationManager.Get("log_dump_failed", ex.Message));
                MelonLogger.Error(LocalizationManager.Get("log_stack_trace", ex.StackTrace));
            }
        }

        private static void DumpCameraInfo(StringBuilder sb)
        {
            sb.AppendLine("### Camera.main Information ###");
            sb.AppendLine();

            try
            {
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    sb.AppendLine($"Camera Name: {mainCam.name}");
                    sb.AppendLine($"Position: {mainCam.transform.position}");
                    sb.AppendLine($"Rotation: {mainCam.transform.rotation.eulerAngles}");
                    sb.AppendLine($"FOV: {mainCam.fieldOfView}");
                    sb.AppendLine($"Near Clip: {mainCam.nearClipPlane}");
                    sb.AppendLine($"Far Clip: {mainCam.farClipPlane}");
                    sb.AppendLine($"Depth: {mainCam.depth}");
                    sb.AppendLine($"Render Mode: {mainCam.renderingPath}");

                    // Dump components
                    sb.AppendLine("\nCamera Components:");
                    Component[] components = mainCam.GetComponents<Component>();
                    foreach (var comp in components)
                    {
                        sb.AppendLine($"  - {comp.GetType().FullName}");
                    }

                    // Dump parent hierarchy
                    sb.AppendLine("\nCamera Hierarchy:");
                    Transform current = mainCam.transform;
                    int depth = 0;
                    while (current != null)
                    {
                        sb.AppendLine($"{"  ".PadLeft(depth * 2)}{current.name}");
                        current = current.parent;
                        depth++;
                    }
                }
                else
                {
                    sb.AppendLine("Camera.main is NULL");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error dumping camera info: {ex.Message}");
            }

            sb.AppendLine();
        }

        private static void DumpGameStateInfo(StringBuilder sb)
        {
            sb.AppendLine("### GameState Information ###");
            sb.AppendLine();

            try
            {
                sb.AppendLine("GameState enum values:");
                foreach (GameState state in Enum.GetValues(typeof(GameState)))
                {
                    sb.AppendLine($"  - {state} ({(int)state})");
                }

                // Try to get current state if possible
                sb.AppendLine("\nStateController type info:");
                Type stateControllerType = typeof(StateController);
                sb.AppendLine($"  Full Name: {stateControllerType.FullName}");
                sb.AppendLine($"  Assembly: {stateControllerType.Assembly.GetName().Name}");

                sb.AppendLine("\nStateController methods:");
                MethodInfo[] methods = stateControllerType.GetMethods(BindingFlags.Public | BindingFlags.Static);
                foreach (var method in methods)
                {
                    sb.AppendLine($"  - {method.Name}({string.Join(", ", Array.ConvertAll(method.GetParameters(), p => p.ParameterType.Name + " " + p.Name))})");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error dumping GameState info: {ex.Message}");
            }

            sb.AppendLine();
        }

        private static void DumpCameraManagerInfo(StringBuilder sb)
        {
            sb.AppendLine("### CameraManager Information ###");
            sb.AppendLine();

            try
            {
                if (CinematicToolsMod.cameraManager != null)
                {
                    var camManager = CinematicToolsMod.cameraManager;
                    sb.AppendLine($"CameraManager found: {camManager.GetType().FullName}");

                    // Dump public fields
                    sb.AppendLine("\nPublic Fields:");
                    FieldInfo[] fields = camManager.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var field in fields)
                    {
                        try
                        {
                            object value = field.GetValue(camManager);
                            sb.AppendLine($"  - {field.FieldType.Name} {field.Name} = {value}");
                        }
                        catch
                        {
                            sb.AppendLine($"  - {field.FieldType.Name} {field.Name} = <error reading value>");
                        }
                    }

                    // Dump public properties
                    sb.AppendLine("\nPublic Properties:");
                    PropertyInfo[] properties = camManager.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var prop in properties)
                    {
                        try
                        {
                            if (prop.CanRead)
                            {
                                object value = prop.GetValue(camManager);
                                sb.AppendLine($"  - {prop.PropertyType.Name} {prop.Name} = {value}");
                            }
                            else
                            {
                                sb.AppendLine($"  - {prop.PropertyType.Name} {prop.Name} = <write-only>");
                            }
                        }
                        catch
                        {
                            sb.AppendLine($"  - {prop.PropertyType.Name} {prop.Name} = <error reading value>");
                        }
                    }

                    // Dump public methods
                    sb.AppendLine("\nPublic Methods:");
                    MethodInfo[] methods = camManager.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                    foreach (var method in methods)
                    {
                        sb.AppendLine($"  - {method.ReturnType.Name} {method.Name}({string.Join(", ", Array.ConvertAll(method.GetParameters(), p => p.ParameterType.Name + " " + p.Name))})");
                    }
                }
                else
                {
                    sb.AppendLine("CameraManager is NULL (not in game scene?)");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error dumping CameraManager info: {ex.Message}");
            }

            sb.AppendLine();
        }

        private static void DumpPlayerInputInfo(StringBuilder sb)
        {
            sb.AppendLine("### PlayerInput Information ###");
            sb.AppendLine();

            try
            {
                if (CinematicToolsMod.playerInput != null)
                {
                    var playerInput = CinematicToolsMod.playerInput;
                    sb.AppendLine($"PlayerInput found: {playerInput.GetType().FullName}");

                    // Dump public fields
                    sb.AppendLine("\nPublic Fields:");
                    FieldInfo[] fields = playerInput.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var field in fields)
                    {
                        try
                        {
                            object value = field.GetValue(playerInput);
                            sb.AppendLine($"  - {field.FieldType.Name} {field.Name} = {value}");
                        }
                        catch
                        {
                            sb.AppendLine($"  - {field.FieldType.Name} {field.Name} = <error reading value>");
                        }
                    }

                    // Dump public properties
                    sb.AppendLine("\nPublic Properties:");
                    PropertyInfo[] properties = playerInput.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var prop in properties)
                    {
                        try
                        {
                            if (prop.CanRead)
                            {
                                object value = prop.GetValue(playerInput);
                                sb.AppendLine($"  - {prop.PropertyType.Name} {prop.Name} = {value}");
                            }
                            else
                            {
                                sb.AppendLine($"  - {prop.PropertyType.Name} {prop.Name} = <write-only>");
                            }
                        }
                        catch
                        {
                            sb.AppendLine($"  - {prop.PropertyType.Name} {prop.Name} = <error reading value>");
                        }
                    }

                    // Dump public methods
                    sb.AppendLine("\nPublic Methods:");
                    MethodInfo[] methods = playerInput.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                    foreach (var method in methods)
                    {
                        sb.AppendLine($"  - {method.ReturnType.Name} {method.Name}({string.Join(", ", Array.ConvertAll(method.GetParameters(), p => p.ParameterType.Name + " " + p.Name))})");
                    }
                }
                else
                {
                    sb.AppendLine("PlayerInput is NULL (not in game scene?)");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error dumping PlayerInput info: {ex.Message}");
            }

            sb.AppendLine();
        }

        private static void DumpSceneInfo(StringBuilder sb)
        {
            sb.AppendLine("### Scene Information ###");
            sb.AppendLine();

            try
            {
                sb.AppendLine($"Active Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
                sb.AppendLine($"Scene Count: {UnityEngine.SceneManagement.SceneManager.sceneCount}");
                sb.AppendLine($"Build Index: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex}");

                sb.AppendLine("\nAll Loaded Scenes:");
                for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
                {
                    var scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
                    sb.AppendLine($"  [{i}] {scene.name} (loaded: {scene.isLoaded}, buildIndex: {scene.buildIndex})");
                }

                // Find important game objects
                sb.AppendLine("\nImportant GameObjects:");
                GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
                foreach (var obj in rootObjects)
                {
                    if (obj.name.Contains("APP") || obj.name.Contains("Manager") || obj.name.Contains("Camera"))
                    {
                        sb.AppendLine($"  - {obj.name}");
                        Component[] components = obj.GetComponents<Component>();
                        foreach (var comp in components)
                        {
                            sb.AppendLine($"      * {comp.GetType().Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error dumping scene info: {ex.Message}");
            }

            sb.AppendLine();
        }

        private static void DumpUnityInfo(StringBuilder sb)
        {
            sb.AppendLine("### Unity Engine Information ###");
            sb.AppendLine();

            try
            {
                sb.AppendLine($"Unity Version: {Application.unityVersion}");
                sb.AppendLine($"Platform: {Application.platform}");
                sb.AppendLine($"Product Name: {Application.productName}");
                sb.AppendLine($"Company Name: {Application.companyName}");
                sb.AppendLine($"Data Path: {Application.dataPath}");
                sb.AppendLine($"Persistent Data Path: {Application.persistentDataPath}");
                sb.AppendLine($"System Language: {Application.systemLanguage}");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"Error dumping Unity info: {ex.Message}");
            }

            sb.AppendLine();
        }
    }
}
