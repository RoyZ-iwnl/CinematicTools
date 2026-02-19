using System.Collections.Generic;
using UnityEngine;
using MelonLoader;
using GHPC.Camera;
using GHPC.Equipment.Optics;
// using GHPC.Thermals;

namespace CinematicTools
{
    public class CameraPathController : MonoBehaviour
    {
        public List<CameraKeyframe> keyframes = new List<CameraKeyframe>();
        public int currentKeyframeIndex = -1;

        public bool isPlaying = false;
        private float globalPlaybackTime = 0f; // 全局时间，从 0 开始累加

        // 播放设置
        public bool useSmoothing = true;
        public bool loopPlayback = true;

        // 每段的累计时间（用于全局时间映射）
        private List<float> segmentEndTimes = new List<float>();
        private float totalPathDuration = 0f;

        private Camera activeCamera;
        private Camera originalCamera;
        private bool isCinematicCameraActive = false;

        private MonoBehaviour blurManager;
        private bool blurManagerWasEnabled = false;

        private Vector3 savedCameraPosition;
        private Quaternion savedCameraRotation;

        public void SaveCurrentKeyframe()
        {
            Camera cam = GetActiveCamera();
            if (cam == null)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_camera_not_found"));
                return;
            }

            string keyframeName = $"Keyframe_{keyframes.Count + 1}";
            CameraKeyframe keyframe = new CameraKeyframe(cam, keyframeName);

            keyframes.Add(keyframe);
            currentKeyframeIndex = keyframes.Count - 1;

            MelonLogger.Msg(LocalizationManager.Get("log_keyframe_saved", keyframes.Count, keyframe));
        }

        public void JumpToKeyframe(int index)
        {
            if (index < 0 || index >= keyframes.Count)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_keyframe_index_out_of_range", index));
                return;
            }

            Camera cam = GetActiveCamera();
            if (cam == null) return;

            keyframes[index].ApplyToCamera(cam);
            currentKeyframeIndex = index;

            // 应用热成像状态
            // ApplyThermalState(keyframes[index].useThermal);

            // 通知 UI 更新锁定的相机位置（用于菜单打开时的预览）
            if (CinematicToolsMod.cinematicUI != null)
            {
                CinematicToolsMod.cinematicUI.UpdateLockedCameraPosition();
            }

            MelonLogger.Msg(LocalizationManager.Get("log_jumped_to_keyframe", index + 1));
        }

        public void TogglePlayback()
        {
            if (keyframes.Count < 2)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_need_two_keyframes"));
                return;
            }

            isPlaying = !isPlaying;

            if (isPlaying)
            {
                EnableCinematicCamera();
                CalculatePathDurations(); // 预计算每段时间
                globalPlaybackTime = 0f;

                // 播放时禁用 blur 效果
                if (CinematicToolsMod.dofController != null)
                {
                    CinematicToolsMod.dofController.DisableBlurEffects();
                }

                MelonLogger.Msg(LocalizationManager.Get("log_playback_started", totalPathDuration));
            }
            else
            {
                DisableCinematicCamera();
                MelonLogger.Msg(LocalizationManager.Get("log_playback_stopped"));
            }
        }

        private void CalculatePathDurations()
        {
            segmentEndTimes.Clear();
            float cumulativeTime = 0f;

            for (int i = 0; i < keyframes.Count - 1; i++)
            {
                cumulativeTime += keyframes[i].duration;
                segmentEndTimes.Add(cumulativeTime);
            }

            totalPathDuration = cumulativeTime;
        }

        public void DeleteKeyframe(int index)
        {
            if (index < 0 || index >= keyframes.Count) return;

            keyframes.RemoveAt(index);
            if (currentKeyframeIndex >= keyframes.Count)
            {
                currentKeyframeIndex = keyframes.Count - 1;
            }
            MelonLogger.Msg(LocalizationManager.Get("log_keyframe_deleted", index + 1));
        }

        public void ClearAllKeyframes()
        {
            keyframes.Clear();
            currentKeyframeIndex = -1;
            MelonLogger.Msg(LocalizationManager.Get("log_all_keyframes_cleared"));
        }

        public void MoveKeyframe(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || fromIndex >= keyframes.Count)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_source_index_out_of_range", fromIndex));
                return;
            }

            if (toIndex < 0 || toIndex >= keyframes.Count)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_target_index_out_of_range", toIndex));
                return;
            }

            if (fromIndex == toIndex)
            {
                return;
            }

            var keyframe = keyframes[fromIndex];
            keyframes.RemoveAt(fromIndex);
            keyframes.Insert(toIndex, keyframe);

            // 更新当前关键帧索引
            if (currentKeyframeIndex == fromIndex)
            {
                currentKeyframeIndex = toIndex;
            }
            else if (fromIndex < currentKeyframeIndex && toIndex >= currentKeyframeIndex)
            {
                currentKeyframeIndex--;
            }
            else if (fromIndex > currentKeyframeIndex && toIndex <= currentKeyframeIndex)
            {
                currentKeyframeIndex++;
            }

            MelonLogger.Msg(LocalizationManager.Get("log_keyframe_moved", fromIndex + 1, toIndex + 1));
        }

        public void RenameKeyframe(int index, string newName)
        {
            if (index < 0 || index >= keyframes.Count)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_keyframe_index_out_of_range", index));
                return;
            }

            if (string.IsNullOrEmpty(newName))
            {
                MelonLogger.Warning(LocalizationManager.Get("log_keyframe_name_empty"));
                return;
            }

            string oldName = keyframes[index].name;
            keyframes[index].name = newName;
            MelonLogger.Msg(LocalizationManager.Get("log_keyframe_renamed", index + 1, oldName, newName));
        }

        private void EnableCinematicCamera()
        {
            if (isCinematicCameraActive) return;

            originalCamera = Camera.main;
            if (originalCamera == null) return;

            savedCameraPosition = originalCamera.transform.position;
            savedCameraRotation = originalCamera.transform.rotation;

            MelonLogger.Msg(LocalizationManager.Get("log_creating_cinematic_camera"));

            // 直接复制整个相机 GameObject（包括所有子对象）
            GameObject camObj = GameObject.Instantiate(originalCamera.gameObject);
            camObj.name = "CinematicCamera";
            activeCamera = camObj.GetComponent<Camera>();

            if (activeCamera == null)
            {
                MelonLogger.Error(LocalizationManager.Get("log_camera_component_error"));
                Destroy(camObj);
                return;
            }

            // 应用第一个关键帧
            keyframes[0].ApplyToCamera(activeCamera);

            // 处理音频监听器 - 只禁用原相机的，启用电影相机的
            AudioListener originalListener = originalCamera.GetComponent<AudioListener>();
            if (originalListener != null)
            {
                originalListener.enabled = false;
            }

            AudioListener cinematicListener = activeCamera.GetComponent<AudioListener>();
            if (cinematicListener != null)
            {
                cinematicListener.enabled = true;
            }

            // 禁用原相机
            originalCamera.enabled = false;
            isCinematicCameraActive = true;

            // 禁用 BlurManager 以防止它清除景深效果
            try
            {
                blurManager = FindObjectOfType(System.Type.GetType("GHPC.Camera.BlurManager, Assembly-CSharp")) as MonoBehaviour;
                if (blurManager != null)
                {
                    blurManagerWasEnabled = blurManager.enabled;
                    blurManager.enabled = false;
                    MelonLogger.Msg(LocalizationManager.Get("log_blur_disabled"));
                }
            }
            catch (System.Exception e)
            {
                MelonLogger.Warning($"Failed to disable BlurManager: {e.Message}");
            }

            MelonLogger.Msg(LocalizationManager.Get("log_cinematic_camera_created"));
        }

        private void DisableCinematicCamera()
        {
            if (!isCinematicCameraActive) return;

            if (originalCamera != null)
            {
                // 恢复原相机 transform，使游戏 FreeCam 控制器状态一致
                originalCamera.transform.position = savedCameraPosition;
                originalCamera.transform.rotation = savedCameraRotation;
                originalCamera.enabled = true;
                AudioListener originalListener = originalCamera.GetComponent<AudioListener>();
                if (originalListener != null)
                {
                    originalListener.enabled = true;
                }
            }

            if (activeCamera != null)
            {
                Destroy(activeCamera.gameObject);
                activeCamera = null;
            }

            // 恢复 BlurManager
            if (blurManager != null)
            {
                blurManager.enabled = blurManagerWasEnabled;
                MelonLogger.Msg(LocalizationManager.Get("log_blur_restored"));
            }

            isCinematicCameraActive = false;
        }

        private Camera GetActiveCamera()
        {
            if (isCinematicCameraActive && activeCamera != null)
            {
                return activeCamera;
            }
            return Camera.main;
        }

        void Update()
        {
            if (!isPlaying || keyframes.Count < 2) return;

            Camera cam = GetActiveCamera();
            if (cam == null) return;

            // 更新全局时间
            globalPlaybackTime += Time.unscaledDeltaTime;

            // 处理循环或停止
            if (globalPlaybackTime >= totalPathDuration)
            {
                if (loopPlayback)
                {
                    globalPlaybackTime = 0f;
                    MelonLogger.Msg(LocalizationManager.Get("log_playback_completed_restart"));
                }
                else
                {
                    isPlaying = false;
                    DisableCinematicCamera();
                    MelonLogger.Msg(LocalizationManager.Get("log_playback_completed_stopped"));
                    return;
                }
            }

            // 根据全局时间找到当前所在的段
            int segmentIndex = 0;
            float segmentStartTime = 0f;
            for (int i = 0; i < segmentEndTimes.Count; i++)
            {
                if (globalPlaybackTime <= segmentEndTimes[i])
                {
                    segmentIndex = i;
                    segmentStartTime = (i == 0) ? 0f : segmentEndTimes[i - 1];
                    break;
                }
            }

            // 检查是否切换到新段，如果是则更新热成像状态
            // if (segmentIndex != currentKeyframeIndex)
            // {
            //     currentKeyframeIndex = segmentIndex;
            //     UpdateThermalDuringPlayback(segmentIndex);
            // }
            currentKeyframeIndex = segmentIndex;

            // 计算在当前段内的局部时间 t (0-1)
            float segmentDuration = segmentEndTimes[segmentIndex] - segmentStartTime;
            float localTime = (globalPlaybackTime - segmentStartTime) / segmentDuration;
            localTime = Mathf.Clamp01(localTime);

            // 获取当前段的起始和结束关键帧
            CameraKeyframe p1 = keyframes[segmentIndex];
            CameraKeyframe p2 = keyframes[segmentIndex + 1];

            // 缓动函数用于线性插值模式
            float tPos = Easing.Apply(localTime, p1.positionEasing);
            float tRot = Easing.Apply(localTime, p1.rotationEasing);
            float tFov = Easing.Apply(localTime, p1.fovEasing);
            float tDof = Easing.Apply(localTime, p1.dofEasing);

            if (useSmoothing && keyframes.Count >= 4)
            {
                // Catmull-Rom 使用未经 easing 的 localTime，保证关键帧处速度连续
                // 边界处使用镜像虚拟点，避免首尾速度跳变
                Vector3 p0Pos = segmentIndex > 0 ? keyframes[segmentIndex - 1].position : p1.position * 2 - p2.position;
                Vector3 p3Pos = segmentIndex + 2 < keyframes.Count ? keyframes[segmentIndex + 2].position : p2.position * 2 - p1.position;
                Quaternion p0Rot = segmentIndex > 0 ? keyframes[segmentIndex - 1].rotation : Quaternion.SlerpUnclamped(p2.rotation, p1.rotation, 2f);
                Quaternion p3Rot = segmentIndex + 2 < keyframes.Count ? keyframes[segmentIndex + 2].rotation : Quaternion.SlerpUnclamped(p1.rotation, p2.rotation, 2f);
                float p0Fov = segmentIndex > 0 ? keyframes[segmentIndex - 1].fov : p1.fov * 2 - p2.fov;
                float p3Fov = segmentIndex + 2 < keyframes.Count ? keyframes[segmentIndex + 2].fov : p2.fov * 2 - p1.fov;

                cam.transform.position = CatmullRomPosition(p0Pos, p1.position, p2.position, p3Pos, localTime);
                cam.transform.rotation = CatmullRomRotation(p0Rot, p1.rotation, p2.rotation, p3Rot, localTime);
                cam.fieldOfView = CatmullRomFloat(p0Fov, p1.fov, p2.fov, p3Fov, localTime);
            }
            else
            {
                cam.transform.position = Vector3.Lerp(p1.position, p2.position, tPos);
                cam.transform.rotation = Quaternion.Slerp(p1.rotation, p2.rotation, tRot);
                cam.fieldOfView = Mathf.Lerp(p1.fov, p2.fov, tFov);
            }

            // 插值景深
            if (CinematicToolsMod.dofController != null)
            {
                if (!p1.enableDOF && !p2.enableDOF)
                {
                    CinematicToolsMod.dofController.SetEnabled(false);
                }
                else
                {
                    CinematicToolsMod.dofController.SetEnabled(true);
                    float fd1 = p1.enableDOF ? p1.focusDistance : 100f;
                    float ap1 = p1.enableDOF ? p1.aperture : 22f;
                    float fl1 = p1.enableDOF ? p1.focalLength : p2.focalLength;
                    float fd2 = p2.enableDOF ? p2.focusDistance : 100f;
                    float ap2 = p2.enableDOF ? p2.aperture : 22f;
                    float fl2 = p2.enableDOF ? p2.focalLength : p1.focalLength;
                    CinematicToolsMod.dofController.SetFocusDistance(Mathf.Lerp(fd1, fd2, tDof));
                    CinematicToolsMod.dofController.SetAperture(Mathf.Lerp(ap1, ap2, tDof));
                    CinematicToolsMod.dofController.SetFocalLength(Mathf.Lerp(fl1, fl2, tDof));
                }
            }

            // 同步原相机的位置和旋转，让下雨特效等跟随
            if (originalCamera != null && isCinematicCameraActive)
            {
                originalCamera.transform.position = cam.transform.position;
                originalCamera.transform.rotation = cam.transform.rotation;
            }
        }

        void OnDestroy()
        {
            if (isCinematicCameraActive)
            {
                DisableCinematicCamera();
            }
        }

        // Catmull-Rom 样条插值辅助函数
        private Vector3 CatmullRomPosition(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;

            // Catmull-Rom 公式
            Vector3 result = 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3
            );

            return result;
        }

        private float CatmullRomFloat(float p0, float p1, float p2, float p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;

            float result = 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3
            );

            return result;
        }

        private Quaternion CatmullRomRotation(Quaternion q0, Quaternion q1, Quaternion q2, Quaternion q3, float t)
        {
            // 对于四元数，使用 Squad（Spherical Quadrangle）插值
            // 这是四元数的 Catmull-Rom 等价物
            // 简化版本：使用三次 Slerp

            // 确保所有四元数在同一半球（避免长路径）
            if (Quaternion.Dot(q0, q1) < 0) q1 = new Quaternion(-q1.x, -q1.y, -q1.z, -q1.w);
            if (Quaternion.Dot(q1, q2) < 0) q2 = new Quaternion(-q2.x, -q2.y, -q2.z, -q2.w);
            if (Quaternion.Dot(q2, q3) < 0) q3 = new Quaternion(-q3.x, -q3.y, -q3.z, -q3.w);

            // 计算切线四元数
            Quaternion t1 = QuaternionTangent(q0, q1, q2);
            Quaternion t2 = QuaternionTangent(q1, q2, q3);

            // Squad 插值
            Quaternion slerpQ1Q2 = Quaternion.Slerp(q1, q2, t);
            Quaternion slerpT1T2 = Quaternion.Slerp(t1, t2, t);

            return Quaternion.Slerp(slerpQ1Q2, slerpT1T2, 2f * t * (1f - t));
        }

        private Quaternion QuaternionTangent(Quaternion qPrev, Quaternion qCurr, Quaternion qNext)
        {
            // 计算四元数的切线（用于 Squad 插值）
            Quaternion invQ = Quaternion.Inverse(qCurr);
            Quaternion logPrev = QuaternionLog(invQ * qPrev);
            Quaternion logNext = QuaternionLog(invQ * qNext);

            Quaternion sum = new Quaternion(
                logPrev.x + logNext.x,
                logPrev.y + logNext.y,
                logPrev.z + logNext.z,
                logPrev.w + logNext.w
            );

            Quaternion tangent = QuaternionExp(new Quaternion(
                -sum.x * 0.25f,
                -sum.y * 0.25f,
                -sum.z * 0.25f,
                -sum.w * 0.25f
            ));

            return qCurr * tangent;
        }

        private Quaternion QuaternionLog(Quaternion q)
        {
            // 四元数对数
            float length = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z);

            if (length < 0.0001f)
                return new Quaternion(0, 0, 0, 0);

            float angle = Mathf.Atan2(length, q.w);
            float sinAngle = Mathf.Sin(angle);

            if (Mathf.Abs(sinAngle) < 0.0001f)
                return new Quaternion(0, 0, 0, 0);

            float coeff = angle / sinAngle;
            return new Quaternion(q.x * coeff, q.y * coeff, q.z * coeff, 0);
        }

        private Quaternion QuaternionExp(Quaternion q)
        {
            // 四元数指数
            float angle = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z);

            if (angle < 0.0001f)
                return new Quaternion(0, 0, 0, 1);

            float sinAngle = Mathf.Sin(angle);
            float cosAngle = Mathf.Cos(angle);
            float coeff = sinAngle / angle;

            return new Quaternion(q.x * coeff, q.y * coeff, q.z * coeff, cosAngle);
        }

        // 热成像相关方法
        /*
        private bool GetCurrentThermalState()
        {
            try
            {
                // 使用 FLIRCamera.Instance.enabled 来检查热成像状态
                FLIRCamera flirCam = FLIRCamera.Instance;
                if (flirCam != null)
                {
                    return flirCam.enabled;
                }
            }
            catch (System.Exception e)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_get_thermal_failed", e.Message));
            }
            return false;
        }

        private void ApplyThermalState(bool useThermal)
        {
            try
            {
                FLIRCamera flirCam = FLIRCamera.Instance;
                if (flirCam == null)
                {
                    MelonLogger.Warning(LocalizationManager.Get("log_flir_instance_null"));
                    return;
                }

                // 检查当前状态
                bool currentState = flirCam.enabled;

                // 如果目标状态与当前状态不同，则切换
                if (currentState != useThermal)
                {
                    // 直接设置 enabled 属性
                    flirCam.enabled = useThermal;
                    string state = useThermal ? LocalizationManager.Get("log_thermal_on") : LocalizationManager.Get("log_thermal_off");
                    MelonLogger.Msg(LocalizationManager.Get("log_thermal_toggled", state));
                }
                else
                {
                    string state = useThermal ? LocalizationManager.Get("log_thermal_on") : LocalizationManager.Get("log_thermal_off");
                    MelonLogger.Msg(LocalizationManager.Get("log_thermal_already", state));
                }
            }
            catch (System.Exception e)
            {
                MelonLogger.Warning(LocalizationManager.Get("log_apply_thermal_failed", e.Message));
            }
        }

        // 在播放过程中根据关键帧切换热成像
        private void UpdateThermalDuringPlayback(int currentSegmentIndex)
        {
            if (currentSegmentIndex >= 0 && currentSegmentIndex < keyframes.Count)
            {
                // 使用当前段起始关键帧的热成像状态
                ApplyThermalState(keyframes[currentSegmentIndex].useThermal);
            }
        }
        */
    }
}
