using System.Reflection;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class CustomFunctions
    {
        internal static void Apply(UndertaleModLib.UndertaleData gmData)
        {
            var allCustomFunctions = Assembly.GetExecutingAssembly()
                                             .GetTypes()
                                             .Where(t => String.Equals(t.Namespace, "YAPR_LIB.Patches.CustomFunctions", StringComparison.Ordinal) && t.Name.StartsWith("gml_Script_"));

            foreach(var func in allCustomFunctions)
            {
                func.GetMethod("Apply", BindingFlags.Static | BindingFlags.NonPublic)?.Invoke(null, new object[] { gmData });
            }
        }
    }
}
