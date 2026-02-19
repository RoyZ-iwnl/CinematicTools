using System;
using UnityEngine;

namespace CinematicTools
{
    [Serializable]
    public class CameraKeyframe
    {
        public string name;
        public Vector3 position;
        public Quaternion rotation;
        public float fov;
        public float duration = 10f;

        // 景深参数
        public bool enableDOF;
        public float focusDistance;
        public float aperture;
        public float focalLength;

        // 分离的缓动类型
        public EasingType positionEasing;
        public EasingType rotationEasing;
        public EasingType fovEasing;
        public EasingType dofEasing;

        public CameraKeyframe(string name, Vector3 pos, Quaternion rot, float fov)
        {
            this.name = name;
            this.position = pos;
            this.rotation = rot;
            this.fov = fov;
            this.enableDOF = false;
            this.focusDistance = 10f;
            this.aperture = 5.6f;
            this.focalLength = 50f;
            this.positionEasing = EasingType.Linear;
            this.rotationEasing = EasingType.Linear;
            this.fovEasing = EasingType.Linear;
            this.dofEasing = EasingType.Linear;
        }

        public CameraKeyframe(Camera cam, string name = "Keyframe")
        {
            this.name = name;
            this.position = cam.transform.position;
            this.rotation = cam.transform.rotation;
            this.fov = cam.fieldOfView;

            // 从当前 DOF 控制器读取景深参数
            if (CinematicToolsMod.dofController != null)
            {
                this.enableDOF = CinematicToolsMod.dofController.IsEnabled;
                this.focusDistance = CinematicToolsMod.dofController.FocusDistance;
                this.aperture = CinematicToolsMod.dofController.Aperture;
                this.focalLength = CinematicToolsMod.dofController.FocalLength;
            }
            else
            {
                this.enableDOF = false;
                this.focusDistance = 10f;
                this.aperture = 5.6f;
                this.focalLength = 50f;
            }

            this.positionEasing = EasingType.Linear;
            this.rotationEasing = EasingType.Linear;
            this.fovEasing = EasingType.Linear;
            this.dofEasing = EasingType.Linear;
        }

        public void ApplyToCamera(Camera cam)
        {
            cam.transform.position = position;
            cam.transform.rotation = rotation;
            cam.fieldOfView = fov;

            // 应用景深
            if (CinematicToolsMod.dofController != null)
            {
                CinematicToolsMod.dofController.SetEnabled(enableDOF);
                if (enableDOF)
                {
                    CinematicToolsMod.dofController.SetFocusDistance(focusDistance);
                    CinematicToolsMod.dofController.SetAperture(aperture);
                    CinematicToolsMod.dofController.SetFocalLength(focalLength);
                }
            }
        }

        public override string ToString()
        {
            // string thermalStr = useThermal ? " [Thermal]" : "";
            return $"{name} - Pos: {position}, Rot: {rotation.eulerAngles}, FOV: {fov}";
        }
    }
}
