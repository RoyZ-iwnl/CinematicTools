using System;
using System.Net;
using System.Text;
using System.Threading;
using System.Reflection;
using System.Linq;
using MelonLoader;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

namespace CinematicTools
{
    /// <summary>
    /// HTTP API 服务器 - 用于远程控制和测试
    /// </summary>
    public class APIServer
    {
        private HttpListener listener;
        private Thread listenerThread;
        private bool isRunning = false;
        private int port;

        public void Start()
        {
            if (isRunning)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_api_server_running"));
                return;
            }

            try
            {
                port = CinematicToolsMod.apiServerPort.Value;
                listener = new HttpListener();
                listener.Prefixes.Add($"http://127.0.0.1:{port}/");
                listener.Start();
                isRunning = true;

                listenerThread = new Thread(ListenForRequests);
                listenerThread.IsBackground = true;
                listenerThread.Start();

                MelonLogger.Msg("========================================");
                MelonLogger.Msg(LocalizationManager.Get("log_api_server_started", port));
                MelonLogger.Msg(LocalizationManager.Get("log_api_endpoints"));
                MelonLogger.Msg("  GET  /status - 获取状态 / Get status");
                MelonLogger.Msg("  POST /execute - 执行代码 / Execute code");
                MelonLogger.Msg("  POST /blur/toggle - 切换模糊效果 / Toggle blur");
                MelonLogger.Msg("  GET  /keyframes - 获取关键帧 / Get keyframes");
                MelonLogger.Msg("  POST /keyframes/add - 添加关键帧 / Add keyframe");
                MelonLogger.Msg("  DELETE /keyframes/{id} - 删除关键帧 / Delete keyframe");
                MelonLogger.Msg("  POST /playback/toggle - 切换播放 / Toggle playback");
                MelonLogger.Msg("  POST /dof/set - 设置景深 / Set DOF");
                MelonLogger.Msg("========================================");
            }
            catch (Exception e)
            {
                MelonLogger.Error(LocalizationManager.Get("log_api_start_failed", e.Message));
                MelonLogger.Error(LocalizationManager.Get("log_stack_trace", e.StackTrace));
            }
        }

        public void Stop()
        {
            if (!isRunning) return;

            isRunning = false;
            listener?.Stop();
            listener?.Close();
            MelonLogger.Msg(LocalizationManager.Get("log_api_server_stopped"));
        }

        private void ListenForRequests()
        {
            while (isRunning)
            {
                try
                {
                    HttpListenerContext context = listener.GetContext();
                    ThreadPool.QueueUserWorkItem((_) => HandleRequest(context));
                }
                catch (Exception e)
                {
                    if (isRunning)
                    {
                        MelonLogger.Error($"处理请求时出错 / Error handling request: {e.Message}");
                    }
                }
            }
        }

        private void HandleRequest(HttpListenerContext context)
        {
            try
            {
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                string path = request.Url.AbsolutePath;
                string method = request.HttpMethod;

                MelonLogger.Msg($"收到请求 / Received request: {method} {path}");

                string responseString = "";

                // 路由处理
                if (method == "GET" && path == "/status")
                {
                    responseString = HandleGetStatus();
                }
                else if (method == "POST" && path == "/execute")
                {
                    responseString = HandleExecute(request);
                }
                else if (method == "POST" && path == "/blur/toggle")
                {
                    responseString = HandleBlurToggle(request);
                }
                else if (method == "GET" && path == "/keyframes")
                {
                    responseString = HandleGetKeyframes();
                }
                else if (method == "POST" && path == "/keyframes/add")
                {
                    responseString = HandleAddKeyframe(request);
                }
                else if (method == "DELETE" && path.StartsWith("/keyframes/"))
                {
                    responseString = HandleDeleteKeyframe(request);
                }
                else if (method == "POST" && path == "/playback/toggle")
                {
                    responseString = HandleTogglePlayback();
                }
                else if (method == "POST" && path == "/dof/set")
                {
                    responseString = HandleSetDOF(request);
                }
                else
                {
                    responseString = JsonConvert.SerializeObject(new
                    {
                        error = "未知端点 / Unknown endpoint",
                        path = path,
                        method = method
                    });
                }

                // 发送响应
                byte[] buffer = Encoding.UTF8.GetBytes(responseString);
                response.ContentLength64 = buffer.Length;
                response.ContentType = "application/json; charset=utf-8";
                response.AddHeader("Access-Control-Allow-Origin", "*");
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.OutputStream.Close();
            }
            catch (Exception e)
            {
                MelonLogger.Error($"处理请求失败 / Failed to handle request: {e.Message}");
            }
        }

        private string HandleGetStatus()
        {
            return JsonConvert.SerializeObject(new
            {
                status = "running",
                mod = "CinematicTools",
                version = "1.0.0",
                port = port,
                camera = CinematicToolsMod.cameraManager != null ? "available" : "null",
                keyframes = CinematicToolsMod.pathController?.keyframes.Count ?? 0
            });
        }

        private string HandleExecute(HttpListenerRequest request)
        {
            try
            {
                // 读取请求体
                string body = new System.IO.StreamReader(request.InputStream, request.ContentEncoding).ReadToEnd();
                var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);

                if (!data.ContainsKey("code"))
                {
                    return JsonConvert.SerializeObject(new
                    {
                        success = false,
                        error = "缺少 'code' 参数 / Missing 'code' parameter"
                    });
                }

                string code = data["code"].ToString();

                // 使用 DynamicAPIExecutor 执行代码
                if (CinematicToolsMod.dynamicAPIExecutor != null)
                {
                    string result = CinematicToolsMod.dynamicAPIExecutor.ExecuteCode(code);
                    return JsonConvert.SerializeObject(new
                    {
                        success = true,
                        result = result
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new
                    {
                        success = false,
                        error = "DynamicAPIExecutor 未初始化 / DynamicAPIExecutor not initialized"
                    });
                }
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new
                {
                    success = false,
                    error = e.Message
                });
            }
        }

        private string HandleBlurToggle(HttpListenerRequest request)
        {
            try
            {
                string body = new System.IO.StreamReader(request.InputStream, request.ContentEncoding).ReadToEnd();
                var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);

                string effectName = data.ContainsKey("effect") ? data["effect"].ToString() : "both";
                bool enabled = data.ContainsKey("enabled") ? Convert.ToBoolean(data["enabled"]) : false;

                var ppVolume = GHPC.Camera.CameraManager.Instance?.PostProcessingVolume;
                if (ppVolume == null)
                {
                    return JsonConvert.SerializeObject(new { success = false, error = "PostProcessVolume is null" });
                }

                int count = 0;
                foreach (var setting in ppVolume.profile.settings)
                {
                    string typeName = setting.GetType().Name;
                    if ((effectName == "both" || effectName == "preblur") && typeName == "PreBlur")
                    {
                        setting.enabled.overrideState = true;
                        setting.enabled.value = enabled;
                        count++;
                    }
                    if ((effectName == "both" || effectName == "blur") && typeName == "Blur")
                    {
                        setting.enabled.overrideState = true;
                        setting.enabled.value = enabled;
                        count++;
                    }
                }

                return JsonConvert.SerializeObject(new
                {
                    success = true,
                    message = $"Toggled {count} blur effect(s)",
                    effect = effectName,
                    enabled = enabled
                });
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new { success = false, error = e.Message });
            }
        }

        private string HandleGetKeyframes()
        {
            try
            {
                var pathController = CinematicToolsMod.pathController;
                if (pathController == null)
                    return JsonConvert.SerializeObject(new { success = false, error = "PathController is null" });

                var keyframes = pathController.keyframes.Select((kf, i) => new
                {
                    index = i,
                    name = kf.name,
                    position = new { x = kf.position.x, y = kf.position.y, z = kf.position.z },
                    rotation = new { x = kf.rotation.eulerAngles.x, y = kf.rotation.eulerAngles.y, z = kf.rotation.eulerAngles.z },
                    fov = kf.fov,
                    duration = kf.duration,
                    enableDOF = kf.enableDOF,
                    focusDistance = kf.focusDistance,
                    aperture = kf.aperture,
                    focalLength = kf.focalLength
                }).ToArray();

                return JsonConvert.SerializeObject(new { success = true, keyframes = keyframes, count = keyframes.Length });
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new { success = false, error = e.Message });
            }
        }

        private string HandleAddKeyframe(HttpListenerRequest request)
        {
            try
            {
                var pathController = CinematicToolsMod.pathController;
                if (pathController == null)
                    return JsonConvert.SerializeObject(new { success = false, error = "PathController is null" });

                pathController.SaveCurrentKeyframe();
                return JsonConvert.SerializeObject(new { success = true, message = "Keyframe added", count = pathController.keyframes.Count });
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new { success = false, error = e.Message });
            }
        }

        private string HandleDeleteKeyframe(HttpListenerRequest request)
        {
            try
            {
                var pathController = CinematicToolsMod.pathController;
                if (pathController == null)
                    return JsonConvert.SerializeObject(new { success = false, error = "PathController is null" });

                string path = request.Url.AbsolutePath;
                string indexStr = path.Substring("/keyframes/".Length);
                if (int.TryParse(indexStr, out int index))
                {
                    pathController.DeleteKeyframe(index);
                    return JsonConvert.SerializeObject(new { success = true, message = $"Deleted keyframe {index}" });
                }
                return JsonConvert.SerializeObject(new { success = false, error = "Invalid index" });
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new { success = false, error = e.Message });
            }
        }

        private string HandleTogglePlayback()
        {
            try
            {
                var pathController = CinematicToolsMod.pathController;
                if (pathController == null)
                    return JsonConvert.SerializeObject(new { success = false, error = "PathController is null" });

                pathController.TogglePlayback();
                return JsonConvert.SerializeObject(new { success = true, isPlaying = pathController.isPlaying });
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new { success = false, error = e.Message });
            }
        }

        private string HandleSetDOF(HttpListenerRequest request)
        {
            try
            {
                string body = new System.IO.StreamReader(request.InputStream, request.ContentEncoding).ReadToEnd();
                var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);

                var dofController = CinematicToolsMod.dofController;
                if (dofController == null)
                    return JsonConvert.SerializeObject(new { success = false, error = "DOFController is null" });

                if (data.ContainsKey("enabled"))
                    dofController.SetEnabled(Convert.ToBoolean(data["enabled"]));

                if (data.ContainsKey("focusDistance"))
                    dofController.SetFocusDistance(Convert.ToSingle(data["focusDistance"]));

                if (data.ContainsKey("aperture"))
                    dofController.SetAperture(Convert.ToSingle(data["aperture"]));

                if (data.ContainsKey("focalLength"))
                    dofController.SetFocalLength(Convert.ToSingle(data["focalLength"]));

                return JsonConvert.SerializeObject(new { success = true, message = "DOF settings updated" });
            }
            catch (Exception e)
            {
                return JsonConvert.SerializeObject(new { success = false, error = e.Message });
            }
        }
    }
}
