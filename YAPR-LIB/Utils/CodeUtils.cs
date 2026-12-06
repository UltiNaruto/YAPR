using System.Text.RegularExpressions;
using UndertaleModLib;
using UndertaleModLib.Decompiler;
using UndertaleModLib.Models;

namespace YAPR_LIB.Utils
{
    public static class CodeUtils
    {
        public static void AddVariables(UndertaleData gmData, params string[] varNames)
        {
            void AddVariable(UndertaleData gmData, string varName)
            {
                var varStr = new UndertaleString(varName);

                gmData.Strings.Add(varStr);
                gmData.Variables.Add(new UndertaleVariable()
                {
                    NameStringID = gmData.Strings.IndexOf(varStr),
                    Name = varStr,
                    InstanceType = UndertaleInstruction.InstanceType.Global,
                    VarID = gmData.Variables.Count + 1
                });
            }

            foreach (var varName in varNames)
                AddVariable(gmData, varName);
        }

        public static void AddGlobalVariables(UndertaleData gmData, GlobalDecompileContext decompileContext, Dictionary<string, object> variablesToAdd)
        {
            var title_screen_other_4_code = gmData.Code.ByName("gml_Object_obj_Title_Screen_Other_4");
            var title_screen_other_4 = Decompiler.Decompile(title_screen_other_4_code, decompileContext);
            var default_value = string.Empty;
            var to_add = string.Empty;

            AddVariables(gmData, variablesToAdd.Keys.ToArray());

            foreach (var variableString in variablesToAdd.Keys)
            {
                if (variablesToAdd[variableString] is bool)
                    title_screen_other_4 = title_screen_other_4.Replace(
                        """
                            int_Enums()
                        """,
                      $$"""
                            global.{{variableString}} = {{((bool)variablesToAdd[variableString] ? 1 : 0)}}
                            int_Enums()
                        """
                    );
                else if (variablesToAdd[variableString] is string)
                    title_screen_other_4 = title_screen_other_4.Replace(
                        """
                            int_Enums()
                        """,
                      $$"""
                            global.{{variableString}} = "{{variablesToAdd[variableString]}}"
                            int_Enums()
                        """
                    );
                else if (variablesToAdd[variableString].GetType().IsGenericType && variablesToAdd[variableString].GetType().GetGenericTypeDefinition() == typeof(List<>))
                {
                    to_add = $"    global.{variableString} = ds_list_create()";
                    foreach (var item in (List<Object>)variablesToAdd[variableString])
                        to_add += $"\n    ds_list_add(global.{variableString}, {(item is string ? $"\"{item}\"" : item.ToString())})";
                    to_add += "\n    int_Enums()";

                    title_screen_other_4 = title_screen_other_4.Replace(
                        """
                            int_Enums()
                        """,
                        to_add
                    );
                }
                else if (variablesToAdd[variableString].GetType().IsGenericType && variablesToAdd[variableString].GetType().GetGenericTypeDefinition() == typeof(Dictionary<,>))
                {
                    to_add = $"    global.{variableString} = ds_map_create()";
                    foreach (var item in (Dictionary<String, Object>)variablesToAdd[variableString])
                        to_add += $"\n    ds_map_add(global.{variableString}, {(item.Key is string ? $"\"{item.Key}\"" : item.Key.ToString())}, {(item.Value is string ? $"\"{item.Value}\"" : item.Value.ToString())})";
                    to_add += "\n    int_Enums()";

                    title_screen_other_4 = title_screen_other_4.Replace(
                        """
                            int_Enums()
                        """,
                        to_add
                    );
                }
                else
                    title_screen_other_4 = title_screen_other_4.Replace(
                        """
                            int_Enums()
                        """,
                      $$"""
                            global.{{variableString}} = {{variablesToAdd[variableString]}}
                            int_Enums()
                        """
                    );
            }

            title_screen_other_4_code.ReplaceGML(title_screen_other_4, gmData);
        }

        public static void CreateFunction(UndertaleData gmData, string name, string code)
        {
            const string scriptPrefix = "gml_Script_";
            const string objectPrefix = "gml_Object_";
            var funcScript = default(UndertaleScript);
            var funcFunc = default(UndertaleFunction);

            bool isEvent = name.StartsWith(objectPrefix);

            if (gmData.Code.ByName(name) is not null)
                throw new Exception($"Function already exists: {name}");

            var funcCode = new UndertaleCode();
            funcCode.Name = gmData.Strings.MakeString(name);

            if (!isEvent)
            {
                var shortName = name.Replace(scriptPrefix, "");

                if (gmData.Scripts.ByName(shortName) is null)
                {
                    funcScript = new UndertaleScript();
                    funcScript.Name = gmData.Strings.MakeString(shortName);
                    funcScript.Code = funcCode;
                    gmData.Scripts.Add(funcScript);
                }

                if (gmData.Functions.ByName(shortName) is null)
                {
                    funcFunc = new UndertaleFunction();
                    funcFunc.Name = gmData.Strings.MakeString(shortName);
                    funcFunc.NameStringID = gmData.Strings.IndexOf(funcFunc.Name);
                    gmData.Functions.Add(funcFunc);
                }
            }

            try {
                funcCode.ReplaceGML(code, gmData);
            } catch {
                if (funcScript is not null && funcScript.Code == funcCode) gmData.Scripts.Remove(funcScript);
                if (funcFunc is not null) gmData.Functions.Remove(funcFunc);
                throw;
            }

            var codeLocals = new UndertaleCodeLocals()
            {
                Name = funcCode.Name
            };

            var vars = funcCode.FindReferencedVars().ToList();

            var argRegex = new Regex("^argument([0-9]+)$");
            int maxArg = -1;

            vars.ForEach(v =>
            {
                var m = argRegex.Match(v.Name.Content);
                var isArgument = m.Success;

                if (isArgument)
                    maxArg = Math.Max(maxArg, int.Parse(m.Groups[1].Value));

                if (!isArgument && !gmData.Variables.Any(v2 => v2.Name.Content == v.Name.Content))
                    gmData.Variables.Add(v);
                if (!gmData.Strings.Any(str => str.Content == v.Name.Content))
                    gmData.Strings.Add(v.Name);

                if (!isArgument && v.InstanceType == UndertaleInstruction.InstanceType.Local)
                {
                    codeLocals.Locals.Add(new UndertaleCodeLocals.LocalVar()
                    {
                        Index = (uint)v.VarID,
                        Name = v.Name
                    });
                }
            });

            if (maxArg >= 0)
            {
                codeLocals.Locals.Add(new UndertaleCodeLocals.LocalVar()
                {
                    Index = 0,
                    Name = gmData.Strings.MakeString("arguments")
                });
            }

            gmData.CodeLocals.Add(codeLocals);
            funcCode.ArgumentsCount = (ushort)(maxArg + 1);
            funcCode.LocalsCount = (uint)Math.Max(codeLocals.Locals.Count - 1, 0);
            funcCode.UpdateAddresses();
            gmData.Code.Add(funcCode);
        }
    }
}
