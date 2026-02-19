using UnityEngine;
using MelonLoader;

namespace CinematicTools
{
    public class TimeController : MonoBehaviour
    {
        public bool isSlowMotion = false;
        public bool isPaused = false;
        public float slowMotionScale = 0.3f;

        public void ToggleSlowMotion()
        {
            if (isPaused)
            {
                MelonLogger.Msg(LocalizationManager.Get("log_unpause_first"));
                return;
            }

            isSlowMotion = !isSlowMotion;

            if (isSlowMotion)
            {
                Time.timeScale = slowMotionScale;
                MelonLogger.Msg(LocalizationManager.Get("log_slow_motion_enabled", slowMotionScale));
            }
            else
            {
                Time.timeScale = 1f;
                MelonLogger.Msg(LocalizationManager.Get("log_slow_motion_disabled"));
            }
        }

        public void TogglePause()
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                Time.timeScale = 0f;
                MelonLogger.Msg(LocalizationManager.Get("log_game_paused"));
            }
            else
            {
                Time.timeScale = isSlowMotion ? slowMotionScale : 1f;
                MelonLogger.Msg(LocalizationManager.Get("log_game_resumed"));
            }
        }


        void OnDestroy()
        {
            // 恢复正常时间
            Time.timeScale = 1f;
        }
    }
}
