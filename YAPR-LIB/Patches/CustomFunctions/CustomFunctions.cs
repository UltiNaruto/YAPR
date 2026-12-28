using System.Reflection;
using UndertaleModLib;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class CustomFunctions
    {
        internal static void Apply(UndertaleData gmData)
        {
            var i = 0;
            var allCustomFunctions = Assembly.GetExecutingAssembly()
                                             .GetTypes()
                                             .Where(t => String.Equals(t.Namespace, "YAPR_LIB.Patches.CustomFunctions", StringComparison.Ordinal) && t.Name.StartsWith("gml_Script_"))
                                             .ToArray();

            var dependencies = new Dictionary<Type, List<string>>();

            // Check the dependencies of each custom function
            foreach (var func in allCustomFunctions)
            {
                dependencies.Add(func, new List<string>());
                dependencies[func].AddRange(((string[]?)func.GetMethod("DependsOn", BindingFlags.Static | BindingFlags.NonPublic)?.Invoke(null, null)) ?? new string[0]);

                // Check for invalid dependencies
                foreach (var dep in dependencies[func])
                    if (!allCustomFunctions.Any(f => f.Name == dep))
                        throw new Exception($"Invalid dependency found for function: {func.Name}. Dependency: {dep}");
            }

            // Sort functions based on dependencies
            var sorted = new List<Type>();
            var done = new HashSet<string>();

            while (sorted.Count < allCustomFunctions.Length)
            {
                // Not sorted yet, and all dependencies already sorted
                var ready = allCustomFunctions.Where(f => !done.Contains(f.Name) && dependencies[f].All(done.Contains))
                                              .ToList();

                // No progress possible: there is a cycle
                if (ready.Count == 0)
                {
                    var blocked = allCustomFunctions.Where(f => !done.Contains(f.Name)).Select(f => f.Name);
                    throw new Exception($"Circular dependency found among: {string.Join(", ", blocked)}");
                }

                foreach (var func in ready)
                {
                    sorted.Add(func);
                    done.Add(func.Name);
                }
            }

            // Apply all custom functions in the correct order
            foreach (var func in sorted)
            {
                func.GetMethod("Apply", BindingFlags.Static | BindingFlags.NonPublic)?.Invoke(null, new object[] { gmData });
            }
        }
    }
}
