using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Linq;
using MelonLoader;

namespace CinematicTools
{
    /// <summary>
    /// 分析 Assembly-CSharp-Publicized.dll 的工具
    /// 用于查找特定类的所有成员
    /// </summary>
    public static class AssemblyAnalyzer
    {
        private static string outputDirectory = Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory, "CinematicTools", "AssemblyAnalysis");

        /// <summary>
        /// 导出所有热成像相关类型到文件
        /// </summary>
        public static void ExportThermalRelatedTypes()
        {
            try
            {
                if (!Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
                }

                Assembly assembly = Assembly.Load("Assembly-CSharp");

                MelonLogger.Msg(LocalizationManager.Get("log_export_thermal_start"));

                // 导出关键类型
                ExportTypeToFile(assembly, "GHPC.Camera.CameraManager");
                ExportTypeToFile(assembly, "GHPC.Equipment.Optics.CameraSlot");
                ExportTypeToFile(assembly, "GHPC.Camera.BufferedCameraFollow");
                ExportTypeToFile(assembly, "GHPC.Thermals.FLIRCamera");
                ExportTypeToFile(assembly, "GHPC.Equipment.Optics.NightVisionType");

                // 搜索所有相关类型
                ExportSearchResults(assembly);

                MelonLogger.Msg(LocalizationManager.Get("log_export_completed", outputDirectory));
            }
            catch (Exception e)
            {
                MelonLogger.Error(LocalizationManager.Get("log_export_failed", e.Message));
            }
        }

        /// <summary>
        /// 导出所有游戏 API 类型（按命名空间分类）
        /// </summary>
        public static void ExportAllGameAPI()
        {
            try
            {
                if (!Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
                }

                Assembly assembly = Assembly.Load("Assembly-CSharp");
                Type[] allTypes = assembly.GetTypes();

                MelonLogger.Msg(LocalizationManager.Get("log_export_all_api_start"));

                // 按命名空间分组
                var namespaceGroups = allTypes
                    .Where(t => t.Namespace != null)
                    .GroupBy(t => t.Namespace)
                    .OrderBy(g => g.Key);

                StringBuilder indexSb = new StringBuilder();
                indexSb.AppendLine("=".PadRight(80, '='));
                indexSb.AppendLine("GHPC Game API Index - 游戏 API 索引");
                indexSb.AppendLine("=".PadRight(80, '='));
                indexSb.AppendLine();
                indexSb.AppendLine($"导出时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                indexSb.AppendLine($"总命名空间数: {namespaceGroups.Count()}");
                indexSb.AppendLine($"总类型数: {allTypes.Length}");
                indexSb.AppendLine();

                // 重点命名空间
                string[] importantNamespaces = {
                    "GHPC.Camera",
                    "GHPC.Equipment.Optics",
                    "GHPC.Thermals",
                    "GHPC.Player",
                    "GHPC.State",
                    "GHPC.UI",
                    "GHPC.Weapons",
                    "GHPC.Vehicle"
                };

                indexSb.AppendLine("=== 重点命名空间 (Important Namespaces) ===");
                indexSb.AppendLine();

                foreach (string ns in importantNamespaces)
                {
                    var matchingGroups = namespaceGroups.Where(g => g.Key.StartsWith(ns));
                    if (matchingGroups.Any())
                    {
                        indexSb.AppendLine($"[{ns}]");
                        foreach (var group in matchingGroups)
                        {
                            indexSb.AppendLine($"  {group.Key} ({group.Count()} types)");
                        }
                        indexSb.AppendLine();
                    }
                }

                indexSb.AppendLine();
                indexSb.AppendLine("=== 所有命名空间 (All Namespaces) ===");
                indexSb.AppendLine();

                foreach (var group in namespaceGroups)
                {
                    indexSb.AppendLine($"{group.Key} ({group.Count()} types)");
                }

                // 保存索引文件
                string indexFile = Path.Combine(outputDirectory, "API_Index.txt");
                File.WriteAllText(indexFile, indexSb.ToString());
                MelonLogger.Msg(LocalizationManager.Get("log_exported_file", "API_Index.txt"));

                // 导出每个重点命名空间的详细信息
                foreach (string ns in importantNamespaces)
                {
                    ExportNamespaceTypes(assembly, ns);
                }

                MelonLogger.Msg(LocalizationManager.Get("log_export_completed", outputDirectory));
            }
            catch (Exception e)
            {
                MelonLogger.Error(LocalizationManager.Get("log_export_failed", e.Message));
                MelonLogger.Error(LocalizationManager.Get("log_stack_trace", e.StackTrace));
            }
        }

        private static void ExportNamespaceTypes(Assembly assembly, string namespacePrefix)
        {
            try
            {
                var types = assembly.GetTypes()
                    .Where(t => t.Namespace != null && t.Namespace.StartsWith(namespacePrefix))
                    .OrderBy(t => t.FullName)
                    .ToArray();

                if (types.Length == 0) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine($"命名空间: {namespacePrefix}");
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine();
                sb.AppendLine($"类型数量: {types.Length}");
                sb.AppendLine();

                // 按子命名空间分组
                var subGroups = types.GroupBy(t => t.Namespace).OrderBy(g => g.Key);

                foreach (var group in subGroups)
                {
                    sb.AppendLine($"\n### {group.Key} ###\n");

                    foreach (var type in group.OrderBy(t => t.Name))
                    {
                        string typeKind = type.IsEnum ? "[Enum]" :
                                        type.IsInterface ? "[Interface]" :
                                        type.IsValueType ? "[Struct]" :
                                        type.IsClass ? "[Class]" : "[Type]";

                        sb.AppendLine($"  {typeKind} {type.Name}");

                        // 如果是枚举，列出枚举值
                        if (type.IsEnum)
                        {
                            foreach (var value in Enum.GetValues(type))
                            {
                                sb.AppendLine($"      {value} = {(int)value}");
                            }
                        }
                        // 如果是类，列出公共成员
                        else if (type.IsClass || type.IsValueType)
                        {
                            // 公共字段
                            var publicFields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                            if (publicFields.Length > 0)
                            {
                                sb.AppendLine($"      --- Fields ({publicFields.Length}) ---");
                                foreach (var field in publicFields)
                                {
                                    string staticStr = field.IsStatic ? "static " : "";
                                    sb.AppendLine($"      {staticStr}{field.FieldType.Name} {field.Name}");
                                }
                            }

                            // 公共属性
                            var publicProps = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                            if (publicProps.Length > 0)
                            {
                                sb.AppendLine($"      --- Properties ({publicProps.Length}) ---");
                                foreach (var prop in publicProps)
                                {
                                    string getter = prop.CanRead ? "get;" : "";
                                    string setter = prop.CanWrite ? "set;" : "";
                                    string staticStr = (prop.GetMethod != null && prop.GetMethod.IsStatic) ||
                                                      (prop.SetMethod != null && prop.SetMethod.IsStatic) ? "static " : "";
                                    sb.AppendLine($"      {staticStr}{prop.PropertyType.Name} {prop.Name} {{ {getter} {setter} }}");
                                }
                            }

                            // 公共方法（显示完整签名）
                            var publicMethods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                                .Where(m => !m.IsSpecialName) // 排除属性的 get/set
                                .ToArray();
                            if (publicMethods.Length > 0)
                            {
                                sb.AppendLine($"      --- Methods ({publicMethods.Length}) ---");
                                foreach (var method in publicMethods)
                                {
                                    string staticStr = method.IsStatic ? "static " : "";
                                    var parameters = method.GetParameters();
                                    string paramStr = string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"));
                                    sb.AppendLine($"      {staticStr}{method.ReturnType.Name} {method.Name}({paramStr})");
                                }
                            }
                        }

                        sb.AppendLine();
                    }
                }

                // 保存文件
                string safeFileName = namespacePrefix.Replace(".", "_");
                string filename = Path.Combine(outputDirectory, $"{safeFileName}.txt");
                File.WriteAllText(filename, sb.ToString());
                MelonLogger.Msg(LocalizationManager.Get("log_exported_namespace", $"{safeFileName}.txt", types.Length));
            }
            catch (Exception e)
            {
                MelonLogger.Error(LocalizationManager.Get("log_export_namespace_failed", namespacePrefix, e.Message));
            }
        }

        private static void ExportSearchResults(Assembly assembly)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=".PadRight(80, '='));
            sb.AppendLine("所有热成像/夜视相关类型");
            sb.AppendLine("=".PadRight(80, '='));
            sb.AppendLine();

            string[] keywords = { "Night", "Vision", "Thermal", "FLIR", "Intensifier", "Light" };

            foreach (string keyword in keywords)
            {
                sb.AppendLine($"\n### 包含 '{keyword}' 的类型 ###\n");

                var types = assembly.GetTypes()
                    .Where(t => t.FullName != null && t.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    .OrderBy(t => t.FullName);

                foreach (var type in types)
                {
                    sb.AppendLine($"  {type.FullName}");
                }
            }

            string filename = Path.Combine(outputDirectory, "AllRelatedTypes.txt");
            File.WriteAllText(filename, sb.ToString());
            MelonLogger.Msg($"已导出 / Exported: AllRelatedTypes.txt");
        }

        private static void ExportTypeToFile(Assembly assembly, string typeName)
        {
            try
            {
                Type type = assembly.GetType(typeName);
                if (type == null)
                {
                    MelonLogger.Warning($"未找到类型 / Type not found: {typeName}");
                    return;
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine($"类型: {type.FullName}");
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine();

                // 基本信息
                sb.AppendLine($"命名空间: {type.Namespace}");
                sb.AppendLine($"程序集: {type.Assembly.GetName().Name}");
                if (type.BaseType != null)
                {
                    sb.AppendLine($"基类: {type.BaseType.FullName}");
                }
                sb.AppendLine();

                // 如果是枚举
                if (type.IsEnum)
                {
                    sb.AppendLine("=== 枚举值 ===");
                    foreach (var value in Enum.GetValues(type))
                    {
                        sb.AppendLine($"  {value} = {(int)value}");
                    }
                    sb.AppendLine();
                }
                else
                {
                    // 字段
                    ExportFieldsToString(type, sb);

                    // 属性
                    ExportPropertiesToString(type, sb);

                    // 方法
                    ExportMethodsToString(type, sb);
                }

                string filename = Path.Combine(outputDirectory, $"{type.Name}.txt");
                File.WriteAllText(filename, sb.ToString());
                MelonLogger.Msg($"已导出 / Exported: {type.Name}.txt");
            }
            catch (Exception e)
            {
                MelonLogger.Error($"导出类型失败 / Failed to export type {typeName}: {e.Message}");
            }
        }

        private static void ExportFieldsToString(Type type, StringBuilder sb)
        {
            sb.AppendLine("=== 字段 (Fields) ===");
            sb.AppendLine();

            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

            foreach (var field in fields.OrderBy(f => f.Name))
            {
                string access = field.IsPublic ? "public" : (field.IsPrivate ? "private" : "protected");
                string staticStr = field.IsStatic ? "static " : "";
                sb.AppendLine($"  {access} {staticStr}{field.FieldType.Name} {field.Name}");
            }
            sb.AppendLine();
        }

        private static void ExportPropertiesToString(Type type, StringBuilder sb)
        {
            sb.AppendLine("=== 属性 (Properties) ===");
            sb.AppendLine();

            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

            foreach (var prop in properties.OrderBy(p => p.Name))
            {
                string access = "public";
                if (prop.GetMethod != null)
                {
                    access = prop.GetMethod.IsPublic ? "public" : (prop.GetMethod.IsPrivate ? "private" : "protected");
                }

                string getter = prop.CanRead ? "get;" : "";
                string setter = prop.CanWrite ? "set;" : "";
                sb.AppendLine($"  {access} {prop.PropertyType.Name} {prop.Name} {{ {getter} {setter} }}");
            }
            sb.AppendLine();
        }

        private static void ExportMethodsToString(Type type, StringBuilder sb)
        {
            sb.AppendLine("=== 方法 (Methods) ===");
            sb.AppendLine();

            MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);

            foreach (var method in methods.OrderBy(m => m.Name))
            {
                // 跳过属性的 get/set 方法
                if (method.IsSpecialName) continue;

                string access = method.IsPublic ? "public" : (method.IsPrivate ? "private" : "protected");
                string staticStr = method.IsStatic ? "static " : "";

                var parameters = method.GetParameters();
                string paramStr = string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"));

                sb.AppendLine($"  {access} {staticStr}{method.ReturnType.Name} {method.Name}({paramStr})");
            }
            sb.AppendLine();
        }

        /// <summary>
        /// 搜索包含指定关键词的类型
        /// </summary>
        public static void SearchTypes(string keyword)
        {
            try
            {
                Assembly assembly = Assembly.Load("Assembly-CSharp");
                Type[] types = assembly.GetTypes();

                MelonLogger.Msg($"========================================");
                MelonLogger.Msg($"搜索包含 '{keyword}' 的类型 / Searching for types containing '{keyword}':");
                MelonLogger.Msg($"========================================");

                int count = 0;
                foreach (Type type in types)
                {
                    if (type.FullName != null && type.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        MelonLogger.Msg($"  {type.FullName}");
                        count++;
                    }
                }

                MelonLogger.Msg($"找到 {count} 个匹配的类型 / Found {count} matching types");
                MelonLogger.Msg($"========================================");
            }
            catch (Exception e)
            {
                MelonLogger.Error($"搜索类型失败 / Failed to search types: {e.Message}");
            }
        }

        /// <summary>
        /// 分析指定类型的所有成员
        /// </summary>
        public static void AnalyzeType(string typeName)
        {
            try
            {
                Assembly assembly = Assembly.Load("Assembly-CSharp");
                Type type = assembly.GetType(typeName);

                if (type == null)
                {
                    MelonLogger.Warning($"未找到类型 / Type not found: {typeName}");
                    return;
                }

                MelonLogger.Msg($"========================================");
                MelonLogger.Msg($"类型 / Type: {type.FullName}");
                MelonLogger.Msg($"========================================");

                // 字段
                AnalyzeFields(type);

                // 属性
                AnalyzeProperties(type);

                // 方法
                AnalyzeMethods(type);

                MelonLogger.Msg($"========================================");
            }
            catch (Exception e)
            {
                MelonLogger.Error($"分析类型失败 / Failed to analyze type: {e.Message}");
            }
        }

        private static void AnalyzeFields(Type type)
        {
            MelonLogger.Msg("\n=== 字段 (Fields) ===");
            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

            foreach (var field in fields.OrderBy(f => f.Name))
            {
                string access = field.IsPublic ? "public" : (field.IsPrivate ? "private" : "protected");
                string staticStr = field.IsStatic ? "static " : "";
                MelonLogger.Msg($"  {access} {staticStr}{field.FieldType.Name} {field.Name}");
            }
        }

        private static void AnalyzeProperties(Type type)
        {
            MelonLogger.Msg("\n=== 属性 (Properties) ===");
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

            foreach (var prop in properties.OrderBy(p => p.Name))
            {
                string access = "public";
                if (prop.GetMethod != null)
                {
                    access = prop.GetMethod.IsPublic ? "public" : (prop.GetMethod.IsPrivate ? "private" : "protected");
                }

                string getter = prop.CanRead ? "get;" : "";
                string setter = prop.CanWrite ? "set;" : "";
                MelonLogger.Msg($"  {access} {prop.PropertyType.Name} {prop.Name} {{ {getter} {setter} }}");
            }
        }

        private static void AnalyzeMethods(Type type)
        {
            MelonLogger.Msg("\n=== 方法 (Methods) ===");
            MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);

            foreach (var method in methods.OrderBy(m => m.Name))
            {
                // 跳过属性的 get/set 方法
                if (method.IsSpecialName) continue;

                string access = method.IsPublic ? "public" : (method.IsPrivate ? "private" : "protected");
                string staticStr = method.IsStatic ? "static " : "";

                var parameters = method.GetParameters();
                string paramStr = string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"));

                MelonLogger.Msg($"  {access} {staticStr}{method.ReturnType.Name} {method.Name}({paramStr})");
            }
        }
    }
}
