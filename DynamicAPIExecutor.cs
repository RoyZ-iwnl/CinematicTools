using System;
using System.Reflection;
using System.Linq;
using UnityEngine;
using MelonLoader;

namespace CinematicTools
{
    /// <summary>
    /// 动态 API 执行器 - 允许在运行时执行 C# 代码片段
    /// </summary>
    public class DynamicAPIExecutor : MonoBehaviour
    {
        private string codeInput = "";
        private string lastResult = "";
        private Vector2 codeScrollPosition = Vector2.zero;

        /// <summary>
        /// 执行 C# 代码字符串
        /// </summary>
        public string ExecuteCode(string code)
        {
            try
            {
                MelonLogger.Msg("========================================");
                MelonLogger.Msg(LocalizationManager.Get("log_executing_code"));
                MelonLogger.Msg(code);
                MelonLogger.Msg("========================================");

                // 简单的代码执行 - 支持常见的 API 调用
                object result = EvaluateExpression(code);

                if (result != null)
                {
                    lastResult = $"✓ 成功\n返回值: {result}\n类型: {result.GetType().Name}";
                    MelonLogger.Msg(LocalizationManager.Get("log_execute_success_result", result));
                }
                else
                {
                    lastResult = "✓ 成功\n返回值: null";
                    MelonLogger.Msg(LocalizationManager.Get("log_execute_success_null"));
                }
            }
            catch (Exception e)
            {
                lastResult = $"✗ 失败\n错误: {e.Message}\n堆栈:\n{e.StackTrace}";
                MelonLogger.Error(LocalizationManager.Get("log_execute_failed", e.Message));
                MelonLogger.Error(LocalizationManager.Get("log_stack_trace", e.StackTrace));
            }

            MelonLogger.Msg("========================================");
            return lastResult;
        }

        private object EvaluateExpression(string code)
        {
            code = code.Trim();

            // 支持简单的属性访问和方法调用
            // 格式: ClassName.StaticProperty 或 ClassName.StaticMethod(args)

            // 示例:
            // FLIRCamera.Instance.enabled
            // FLIRCamera.Instance.enabled = true
            // FLIR.SetFLIR(true, true)
            // CameraManager.Instance.ExteriorMode

            // 处理赋值语句
            if (code.Contains("=") && !code.Contains("=="))
            {
                return ExecuteAssignment(code);
            }

            // 处理方法调用
            if (code.Contains("(") && code.Contains(")"))
            {
                return ExecuteMethodCall(code);
            }

            // 处理属性/字段访问
            return ExecutePropertyAccess(code);
        }

        private object ExecuteAssignment(string code)
        {
            string[] parts = code.Split(new[] { '=' }, 2);
            if (parts.Length != 2)
            {
                throw new Exception("赋值语句格式错误");
            }

            string target = parts[0].Trim();
            string valueStr = parts[1].Trim();

            // 获取目标对象和成员
            var (obj, member) = ResolveMember(target);

            // 解析值
            object value = ParseValue(valueStr);

            // 执行赋值
            if (member is PropertyInfo prop)
            {
                prop.SetValue(obj, value);
                return value;
            }
            else if (member is FieldInfo field)
            {
                field.SetValue(obj, value);
                return value;
            }

            throw new Exception("无法赋值到该成员");
        }

        private object ExecuteMethodCall(string code)
        {
            int openParen = code.IndexOf('(');
            int closeParen = code.LastIndexOf(')');

            if (openParen == -1 || closeParen == -1)
            {
                throw new Exception("方法调用格式错误");
            }

            string methodPath = code.Substring(0, openParen).Trim();
            string argsStr = code.Substring(openParen + 1, closeParen - openParen - 1).Trim();

            // 解析参数
            object[] args = ParseArguments(argsStr);

            // 获取方法
            var (obj, methodName) = ResolveObject(methodPath);

            Type type = obj is Type ? (Type)obj : obj.GetType();
            BindingFlags flags = obj is Type ? BindingFlags.Static : BindingFlags.Instance;
            flags |= BindingFlags.Public | BindingFlags.NonPublic;

            MethodInfo method = type.GetMethod(methodName, flags);
            if (method == null)
            {
                throw new Exception($"未找到方法: {methodName}");
            }

            return method.Invoke(obj is Type ? null : obj, args);
        }

        private object ExecutePropertyAccess(string code)
        {
            var (obj, member) = ResolveMember(code);

            if (member is PropertyInfo prop)
            {
                return prop.GetValue(obj);
            }
            else if (member is FieldInfo field)
            {
                return field.GetValue(obj);
            }

            throw new Exception("无法访问该成员");
        }

        private (object obj, MemberInfo member) ResolveMember(string path)
        {
            int lastDot = path.LastIndexOf('.');
            if (lastDot == -1)
            {
                throw new Exception("路径格式错误");
            }

            string objectPath = path.Substring(0, lastDot);
            string memberName = path.Substring(lastDot + 1);

            var (obj, _) = ResolveObject(objectPath);

            Type type = obj is Type ? (Type)obj : obj.GetType();
            BindingFlags flags = obj is Type ? BindingFlags.Static : BindingFlags.Instance;
            flags |= BindingFlags.Public | BindingFlags.NonPublic;

            MemberInfo member = type.GetProperty(memberName, flags);
            if (member == null)
            {
                member = type.GetField(memberName, flags);
            }

            if (member == null)
            {
                throw new Exception($"未找到成员: {memberName}");
            }

            return (obj is Type ? null : obj, member);
        }

        private (object obj, string lastPart) ResolveObject(string path)
        {
            string[] parts = path.Split('.');

            // 尝试解析类型
            Type type = null;
            int typeEndIndex = -1;

            for (int i = parts.Length; i > 0; i--)
            {
                string typeName = string.Join(".", parts.Take(i));

                // 尝试常见的命名空间
                string[] namespaces = {
                    "GHPC.Thermals",
                    "GHPC.Camera",
                    "GHPC.Equipment.Optics",
                    "UnityEngine",
                    "CinematicTools"
                };

                foreach (string ns in namespaces)
                {
                    // 尝试从所有已加载的程序集中查找类型
                    foreach (var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
                    {
                        type = assembly.GetType($"{ns}.{typeName}");
                        if (type != null)
                        {
                            typeEndIndex = i;
                            break;
                        }
                    }
                    if (type != null) break;
                }

                if (type != null) break;
            }

            if (type == null)
            {
                throw new Exception($"未找到类型: {parts[0]}");
            }

            object current = type;

            // 解析剩余的路径
            for (int i = typeEndIndex; i < parts.Length; i++)
            {
                string part = parts[i];

                if (current is Type t)
                {
                    // 静态成员
                    PropertyInfo prop = t.GetProperty(part, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    if (prop != null)
                    {
                        current = prop.GetValue(null);
                        continue;
                    }

                    FieldInfo field = t.GetField(part, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    if (field != null)
                    {
                        current = field.GetValue(null);
                        continue;
                    }

                    // 如果是最后一部分，返回类型和成员名
                    if (i == parts.Length - 1)
                    {
                        return (t, part);
                    }

                    throw new Exception($"未找到静态成员: {part}");
                }
                else
                {
                    // 实例成员
                    Type objType = current.GetType();
                    PropertyInfo prop = objType.GetProperty(part, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (prop != null)
                    {
                        current = prop.GetValue(current);
                        continue;
                    }

                    FieldInfo field = objType.GetField(part, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (field != null)
                    {
                        current = field.GetValue(current);
                        continue;
                    }

                    // 如果是最后一部分，返回对象和成员名
                    if (i == parts.Length - 1)
                    {
                        return (current, part);
                    }

                    throw new Exception($"未找到实例成员: {part}");
                }
            }

            return (current, "");
        }

        private object[] ParseArguments(string argsStr)
        {
            if (string.IsNullOrWhiteSpace(argsStr))
            {
                return new object[0];
            }

            string[] argStrings = argsStr.Split(',');
            object[] args = new object[argStrings.Length];

            for (int i = 0; i < argStrings.Length; i++)
            {
                args[i] = ParseValue(argStrings[i].Trim());
            }

            return args;
        }

        private object ParseValue(string valueStr)
        {
            valueStr = valueStr.Trim();

            // bool
            if (valueStr.Equals("true", StringComparison.OrdinalIgnoreCase))
                return true;
            if (valueStr.Equals("false", StringComparison.OrdinalIgnoreCase))
                return false;

            // null
            if (valueStr.Equals("null", StringComparison.OrdinalIgnoreCase))
                return null;

            // 字符串
            if (valueStr.StartsWith("\"") && valueStr.EndsWith("\""))
                return valueStr.Substring(1, valueStr.Length - 2);

            // 数字
            if (int.TryParse(valueStr, out int intVal))
                return intVal;
            if (float.TryParse(valueStr, out float floatVal))
                return floatVal;

            throw new Exception($"无法解析值: {valueStr}");
        }

        public string GetCodeInput()
        {
            return codeInput;
        }

        public void SetCodeInput(string code)
        {
            codeInput = code;
        }

        public string GetLastResult()
        {
            return lastResult;
        }
    }
}
