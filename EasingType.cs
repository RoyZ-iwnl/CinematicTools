using System;

namespace CinematicTools
{
    [Serializable]
    public enum EasingType
    {
        Linear,
        EaseIn,
        EaseOut,
        EaseInOut
    }

    public static class Easing
    {
        public static float Apply(float t, EasingType type)
        {
            switch (type)
            {
                case EasingType.EaseIn:
                    return t * t;
                case EasingType.EaseOut:
                    return t * (2f - t);
                case EasingType.EaseInOut:
                    return t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;
                default:
                    return t;
            }
        }
    }
}
