using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using MelonLoader;
using GHPC.Camera;

namespace CinematicTools
{
    public class DepthOfFieldController
    {
        private PostProcessVolume postProcessVolume;
        private DepthOfField depthOfFieldLayer;

        public bool IsEnabled => depthOfFieldLayer != null && depthOfFieldLayer.enabled.value;
        public float FocusDistance => depthOfFieldLayer?.focusDistance.value ?? 10f;
        public float Aperture => depthOfFieldLayer?.aperture.value ?? 5.6f;
        public float FocalLength => depthOfFieldLayer?.focalLength.value ?? 50f;

        public void Initialize()
        {
            try
            {
                if (CameraManager.Instance != null)
                {
                    postProcessVolume = CameraManager.Instance.PostProcessingVolume;
                    if (postProcessVolume != null && !postProcessVolume.profile.TryGetSettings(out depthOfFieldLayer))
                    {
                        depthOfFieldLayer = postProcessVolume.profile.AddSettings<DepthOfField>();
                    }

                    if (depthOfFieldLayer != null)
                    {
                        depthOfFieldLayer.kernelSize.value = KernelSize.VeryLarge;
                    }
                }
            }
            catch (System.Exception e)
            {
                MelonLogger.Error($"DOF init failed: {e.Message}");
            }
        }

        public void SetEnabled(bool enabled)
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer != null)
            {
                depthOfFieldLayer.enabled.overrideState = true;
                depthOfFieldLayer.enabled.value = enabled;

                // 启用景深时自动禁用 blur 效果
                if (enabled)
                {
                    DisableBlurEffects();
                }
            }
        }

        public void SetFocusDistance(float distance)
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer != null)
            {
                depthOfFieldLayer.focusDistance.overrideState = true;
                depthOfFieldLayer.focusDistance.value = distance;
            }
        }

        public void SetAperture(float aperture)
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer != null)
            {
                depthOfFieldLayer.aperture.overrideState = true;
                depthOfFieldLayer.aperture.value = aperture;
            }
        }

        public void SetFocalLength(float focalLength)
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer != null)
            {
                depthOfFieldLayer.focalLength.overrideState = true;
                depthOfFieldLayer.focalLength.value = focalLength;
            }
        }

        public void SetCloseUpMode()
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer != null)
            {
                depthOfFieldLayer.enabled.value = true;
                depthOfFieldLayer.focusDistance.value = 2f;
                depthOfFieldLayer.aperture.value = 1.4f;
                depthOfFieldLayer.focalLength.value = 85f;
            }
        }

        public void LogCurrentSettings()
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer != null)
            {
                MelonLogger.Msg("=== Current DOF Settings ===");
                MelonLogger.Msg($"PostProcessVolume.enabled: {postProcessVolume?.enabled}");
                MelonLogger.Msg($"PostProcessVolume.weight: {postProcessVolume?.weight}");
                MelonLogger.Msg($"DOF.enabled: {depthOfFieldLayer.enabled.value}");
                MelonLogger.Msg($"DOF.active: {depthOfFieldLayer.active}");
                MelonLogger.Msg($"FocusDistance: {depthOfFieldLayer.focusDistance.value}");
                MelonLogger.Msg($"Aperture: {depthOfFieldLayer.aperture.value}");
                MelonLogger.Msg($"FocalLength: {depthOfFieldLayer.focalLength.value}");
                MelonLogger.Msg($"KernelSize: {depthOfFieldLayer.kernelSize.value}");
            }
        }

        public void ListAllPostProcessEffects()
        {
            if (postProcessVolume == null) Initialize();
            if (postProcessVolume != null)
            {
                MelonLogger.Msg("=== All PostProcess Effects ===");
                foreach (var setting in postProcessVolume.profile.settings)
                {
                    MelonLogger.Msg($"- {setting.GetType().Name}: enabled={setting.enabled.value}, active={setting.active}");
                }
            }
        }

        public void DisableBlurEffects()
        {
            DisableBlurEffects(false);
        }

        public void DisableBlurEffects(bool showLog)
        {
            if (postProcessVolume == null) Initialize();
            if (postProcessVolume != null)
            {
                foreach (var setting in postProcessVolume.profile.settings)
                {
                    string typeName = setting.GetType().Name;
                    if (typeName == "PreBlur" || typeName == "Blur")
                    {
                        setting.enabled.overrideState = true;
                        setting.enabled.value = false;
                        if (showLog)
                        {
                            MelonLogger.Msg($"Disabled {typeName}");
                        }
                    }
                }
            }
        }

        public void TogglePreBlur()
        {
            if (postProcessVolume == null) Initialize();
            if (postProcessVolume != null)
            {
                foreach (var setting in postProcessVolume.profile.settings)
                {
                    if (setting.GetType().Name == "PreBlur")
                    {
                        setting.enabled.overrideState = true;
                        setting.enabled.value = !setting.enabled.value;
                        MelonLogger.Msg($"PreBlur: {setting.enabled.value}");
                        return;
                    }
                }
            }
        }

        public void ToggleBlur()
        {
            if (postProcessVolume == null) Initialize();
            if (postProcessVolume != null)
            {
                foreach (var setting in postProcessVolume.profile.settings)
                {
                    if (setting.GetType().Name == "Blur")
                    {
                        setting.enabled.overrideState = true;
                        setting.enabled.value = !setting.enabled.value;
                        MelonLogger.Msg($"Blur: {setting.enabled.value}");
                        return;
                    }
                }
            }
        }

        // 景深预设
        public void ApplyPreset(string preset)
        {
            if (depthOfFieldLayer == null) Initialize();
            if (depthOfFieldLayer == null) return;

            depthOfFieldLayer.enabled.overrideState = true;
            depthOfFieldLayer.enabled.value = true;
            depthOfFieldLayer.focusDistance.overrideState = true;
            depthOfFieldLayer.aperture.overrideState = true;
            depthOfFieldLayer.focalLength.overrideState = true;

            switch (preset)
            {
                case "closeup": // 近景特写
                    depthOfFieldLayer.focusDistance.value = 2f;
                    depthOfFieldLayer.aperture.value = 1.4f;
                    depthOfFieldLayer.focalLength.value = 85f;
                    break;
                case "tank": // 坦克拍摄
                    depthOfFieldLayer.focusDistance.value = 15f;
                    depthOfFieldLayer.aperture.value = 2.8f;
                    depthOfFieldLayer.focalLength.value = 50f;
                    break;
                case "wide": // 远景
                    depthOfFieldLayer.focusDistance.value = 50f;
                    depthOfFieldLayer.aperture.value = 8f;
                    depthOfFieldLayer.focalLength.value = 24f;
                    break;
                case "portrait": // 人像
                    depthOfFieldLayer.focusDistance.value = 3f;
                    depthOfFieldLayer.aperture.value = 1.8f;
                    depthOfFieldLayer.focalLength.value = 85f;
                    break;
            }
        }
    }
}
