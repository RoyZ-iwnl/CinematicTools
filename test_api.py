#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
GHPC Cinematic Tools - API Test Script
"""

import requests
import json
import time

API_BASE = "http://127.0.0.1:8828"

# ===========================================================
# TRANSLATIONS - Add new keys here for both languages
# ===========================================================
TRANSLATIONS = {
    "en": {
        # Startup
        "title":                    "GHPC Cinematic Tools - API Test Script",
        "select_lang":              "Select language / 选择语言:",
        "lang_en":                  "  1 - English",
        "lang_zh":                  "  2 - 中文",
        "lang_choice":              "Choice / 选择 (1/2): ",
        # Connection
        "test_connection":          "Test 1: Basic Connection",
        "connect_ok":               "Connected!",
        "connect_fail":             "Connection failed: {}",
        "connect_hint":             "\nCannot connect to API server. Please check:\n  1. Game is running\n  2. Mod is loaded\n  3. API server is started (in Debug Menu)\n  4. Port is correct (default: 8828)",
        # Menu
        "select_mode":              "Select test mode:",
        "mode_1":                   "  1 - Execute code test",
        "mode_2":                   "  2 - Keyframe test",
        "mode_3":                   "  3 - Playback test",
        "mode_4":                   "  4 - DOF test",
        "mode_5":                   "  5 - Interactive mode (recommended)",
        "mode_0":                   "  0 - Exit",
        "please_select":            "Select (0-5): ",
        "invalid_choice":           "Invalid choice",
        "exit":                     "Exit",
        # Interactive
        "interactive_title":        "Interactive Mode - API Debug Tool",
        "commands":                 "Commands:",
        "cmd_status":               "  status          - Get mod status",
        "cmd_exec":                 "  exec <code>     - Execute C# code",
        "cmd_keyframes":            "  keyframes        - List all keyframes",
        "cmd_add":                  "  add             - Add current camera as keyframe",
        "cmd_del":                  "  del <id>        - Delete keyframe by index",
        "cmd_play":                 "  play            - Toggle playback",
        "cmd_dof":                  "  dof <on/off>    - Enable/disable DOF",
        "cmd_blur":                 "  blur            - Toggle blur effects",
        "cmd_flir":                 "  flir            - Toggle thermal vision",
        "cmd_quit":                 "  quit            - Quit",
        "unknown_cmd":              "Unknown command. Type 'quit' to exit.",
        "usage_del":                "Usage: del <index>",
        "usage_dof":                "Usage: dof <on/off>",
        "quit_msg":                 "\nExiting...",
        "error":                    "Error: {}",
        # Tests
        "test_execute":             "Execute Code Test",
        "get_cam_name":             "1. Get camera name...",
        "get_fov":                  "2. Get FOV...",
        "get_thermal":              "3. Get thermal state...",
        "toggle_thermal":           "4. Toggle thermal...",
        "test_keyframes":           "Keyframe Test",
        "list_keyframes":           "1. List keyframes...",
        "add_keyframe":             "2. Add keyframe...",
        "list_after_add":           "3. List after add...",
        "test_playback":            "Playback Test",
        "toggle_play":              "1. Toggle playback...",
        "wait_3s":                  "   Waiting 3 seconds...",
        "stop_play":                "2. Stop playback...",
        "test_dof":                 "DOF Test",
        "enable_dof":               "1. Enable DOF (focusDistance=10, aperture=2.8)...",
        "disable_dof":              "2. Disable DOF...",
    },
    "zh": {
        # Startup
        "title":                    "GHPC Cinematic Tools - API 测试脚本",
        "select_lang":              "Select language / 选择语言:",
        "lang_en":                  "  1 - English",
        "lang_zh":                  "  2 - 中文",
        "lang_choice":              "Choice / 选择 (1/2): ",
        # Connection
        "test_connection":          "测试 1: 基本连接",
        "connect_ok":               "连接成功!",
        "connect_fail":             "连接失败: {}",
        "connect_hint":             "\n无法连接到 API 服务器，请确保:\n  1. 游戏正在运行\n  2. Mod 已加载\n  3. API 服务器已启动 (在 Debug Menu 中启动)\n  4. 端口配置正确 (默认: 8828)",
        # Menu
        "select_mode":              "选择测试模式:",
        "mode_1":                   "  1 - 执行代码测试",
        "mode_2":                   "  2 - 关键帧测试",
        "mode_3":                   "  3 - 播放测试",
        "mode_4":                   "  4 - 景深测试",
        "mode_5":                   "  5 - 交互模式 (推荐)",
        "mode_0":                   "  0 - 退出",
        "please_select":            "请选择 (0-5): ",
        "invalid_choice":           "无效选择",
        "exit":                     "退出",
        # Interactive
        "interactive_title":        "交互模式 - API 调试工具",
        "commands":                 "命令:",
        "cmd_status":               "  status          - 获取 Mod 状态",
        "cmd_exec":                 "  exec <代码>      - 执行 C# 代码",
        "cmd_keyframes":            "  keyframes        - 列出所有关键帧",
        "cmd_add":                  "  add             - 添加当前相机为关键帧",
        "cmd_del":                  "  del <id>        - 按索引删除关键帧",
        "cmd_play":                 "  play            - 切换播放",
        "cmd_dof":                  "  dof <on/off>    - 启用/禁用景深",
        "cmd_blur":                 "  blur            - 切换模糊效果",
        "cmd_flir":                 "  flir            - 切换热成像",
        "cmd_quit":                 "  quit            - 退出",
        "unknown_cmd":              "未知命令，输入 'quit' 退出",
        "usage_del":                "用法: del <索引>",
        "usage_dof":                "用法: dof <on/off>",
        "quit_msg":                 "\n退出...",
        "error":                    "错误: {}",
        # Tests
        "test_execute":             "执行代码测试",
        "get_cam_name":             "1. 获取相机名称...",
        "get_fov":                  "2. 获取 FOV...",
        "get_thermal":              "3. 获取热成像状态...",
        "toggle_thermal":           "4. 切换热成像...",
        "test_keyframes":           "关键帧测试",
        "list_keyframes":           "1. 列出关键帧...",
        "add_keyframe":             "2. 添加关键帧...",
        "list_after_add":           "3. 添加后再次列出...",
        "test_playback":            "播放测试",
        "toggle_play":              "1. 切换播放...",
        "wait_3s":                  "   等待 3 秒...",
        "stop_play":                "2. 停止播放...",
        "test_dof":                 "景深测试",
        "enable_dof":               "1. 启用景深 (focusDistance=10, aperture=2.8)...",
        "disable_dof":              "2. 关闭景深...",
    }
}

# Active language (set at startup)
_lang = "zh"


def t(key, *args):
    """Get translated string"""
    text = TRANSLATIONS[_lang].get(key, key)
    if args:
        text = text.format(*args)
    return text


# ===========================================================
# API CLIENT
# ===========================================================
class CinematicToolsAPI:
    def __init__(self, base_url=API_BASE):
        self.base_url = base_url

    def get_status(self):
        response = requests.get(f"{self.base_url}/status")
        return response.json()

    def execute_code(self, code):
        response = requests.post(f"{self.base_url}/execute", json={"code": code})
        return response.json()

    def toggle_blur(self):
        response = requests.post(f"{self.base_url}/blur/toggle")
        return response.json()

    def get_keyframes(self):
        response = requests.get(f"{self.base_url}/keyframes")
        return response.json()

    def add_keyframe(self):
        response = requests.post(f"{self.base_url}/keyframes/add")
        return response.json()

    def delete_keyframe(self, index):
        response = requests.delete(f"{self.base_url}/keyframes/{index}")
        return response.json()

    def toggle_playback(self):
        response = requests.post(f"{self.base_url}/playback/toggle")
        return response.json()

    def set_dof(self, enabled=None, focus_distance=None, aperture=None, focal_length=None):
        data = {}
        if enabled is not None:
            data["enabled"] = enabled
        if focus_distance is not None:
            data["focusDistance"] = focus_distance
        if aperture is not None:
            data["aperture"] = aperture
        if focal_length is not None:
            data["focalLength"] = focal_length
        response = requests.post(f"{self.base_url}/dof/set", json=data)
        return response.json()


# ===========================================================
# UTILITIES
# ===========================================================
def print_json(data):
    print(json.dumps(data, indent=2, ensure_ascii=False))

def section(title):
    print("\n" + "=" * 60)
    print(title)
    print("=" * 60)


# ===========================================================
# TESTS
# ===========================================================
def test_basic_connection():
    section(t("test_connection"))
    api = CinematicToolsAPI()
    try:
        result = api.get_status()
        print(f"✓ {t('connect_ok')}")
        print_json(result)
        return True
    except Exception as e:
        print(f"✗ {t('connect_fail', e)}")
        return False


def test_execute_code():
    section(t("test_execute"))
    api = CinematicToolsAPI()

    print(f"\n{t('get_cam_name')}")
    print_json(api.execute_code("Camera.main.name"))
    time.sleep(0.5)

    print(f"\n{t('get_fov')}")
    print_json(api.execute_code("Camera.main.fieldOfView"))
    time.sleep(0.5)

    print(f"\n{t('get_thermal')}")
    print_json(api.execute_code("FLIRCamera.Instance != null ? FLIRCamera.Instance.enabled.ToString() : \"null\""))
    time.sleep(0.5)

    print(f"\n{t('toggle_thermal')}")
    print_json(api.execute_code("FLIRCamera.Instance.enabled = !FLIRCamera.Instance.enabled"))


def test_keyframes():
    section(t("test_keyframes"))
    api = CinematicToolsAPI()

    print(f"\n{t('list_keyframes')}")
    print_json(api.get_keyframes())
    time.sleep(0.5)

    print(f"\n{t('add_keyframe')}")
    print_json(api.add_keyframe())
    time.sleep(0.5)

    print(f"\n{t('list_after_add')}")
    print_json(api.get_keyframes())


def test_playback():
    section(t("test_playback"))
    api = CinematicToolsAPI()

    print(f"\n{t('toggle_play')}")
    print_json(api.toggle_playback())

    print(t("wait_3s"))
    time.sleep(3)

    print(f"\n{t('stop_play')}")
    print_json(api.toggle_playback())


def test_dof():
    section(t("test_dof"))
    api = CinematicToolsAPI()

    print(f"\n{t('enable_dof')}")
    print_json(api.set_dof(enabled=True, focus_distance=10, aperture=2.8, focal_length=50))
    time.sleep(2)

    print(f"\n{t('disable_dof')}")
    print_json(api.set_dof(enabled=False))


# ===========================================================
# INTERACTIVE MODE
# ===========================================================
def interactive_mode():
    section(t("interactive_title"))
    print(f"\n{t('commands')}")
    for key in ["cmd_status","cmd_exec","cmd_keyframes","cmd_add","cmd_del",
                "cmd_play","cmd_dof","cmd_blur","cmd_flir","cmd_quit"]:
        print(t(key))
    print()

    api = CinematicToolsAPI()

    while True:
        try:
            cmd = input(">>> ").strip()
            if not cmd:
                continue

            if cmd == "quit":
                print(t("quit_msg"))
                break

            elif cmd == "status":
                print_json(api.get_status())

            elif cmd.startswith("exec "):
                print_json(api.execute_code(cmd[5:]))

            elif cmd == "keyframes":
                print_json(api.get_keyframes())

            elif cmd == "add":
                print_json(api.add_keyframe())

            elif cmd.startswith("del "):
                parts = cmd.split()
                if len(parts) == 2 and parts[1].isdigit():
                    print_json(api.delete_keyframe(int(parts[1])))
                else:
                    print(t("usage_del"))

            elif cmd == "play":
                print_json(api.toggle_playback())

            elif cmd.startswith("dof "):
                arg = cmd[4:].strip().lower()
                if arg == "on":
                    print_json(api.set_dof(enabled=True))
                elif arg == "off":
                    print_json(api.set_dof(enabled=False))
                else:
                    print(t("usage_dof"))

            elif cmd == "blur":
                print_json(api.toggle_blur())

            elif cmd == "flir":
                print_json(api.execute_code("FLIRCamera.Instance.enabled = !FLIRCamera.Instance.enabled"))

            else:
                print(t("unknown_cmd"))

        except KeyboardInterrupt:
            print(t("quit_msg"))
            break
        except Exception as e:
            print(t("error", e))


# ===========================================================
# MAIN
# ===========================================================
def select_language():
    global _lang
    print(t("select_lang"))
    print(t("lang_en"))
    print(t("lang_zh"))
    choice = input(t("lang_choice")).strip()
    if choice == "1":
        _lang = "en"


def main():
    select_language()

    print(t("title"))
    print("=" * 60)

    if not test_basic_connection():
        print(t("connect_hint"))
        return

    print(f"\n{t('select_mode')}")
    print(t("mode_1"))
    print(t("mode_2"))
    print(t("mode_3"))
    print(t("mode_4"))
    print(t("mode_5"))
    print(t("mode_0"))

    choice = input(f"\n{t('please_select')}").strip()

    if choice == "1":
        test_execute_code()
    elif choice == "2":
        test_keyframes()
    elif choice == "3":
        test_playback()
    elif choice == "4":
        test_dof()
    elif choice == "5":
        interactive_mode()
    elif choice == "0":
        print(t("exit"))
    else:
        print(t("invalid_choice"))


if __name__ == "__main__":
    main()
