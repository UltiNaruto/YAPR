using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class gml_Script_scr_Calculate_Credits_Length
    {
        internal static void Apply(UndertaleData gmData)
        {
            CodeUtils.CreateFunction(
                gmData,
                "gml_Script_scr_Calculate_Credits_Length",
                """
                var credits = argument0;
                var len = 50
                var sub_texts = []
                for (var i = 0; i < array_length_2d(credits, 0); i++)
                {
                    len += 50
                    sub_texts = credits[0, i]
                    for (var j = 0; j < array_length_1d(sub_texts); j++)
                        len += 20
                }
                if (len == 50)
                return 0;
                len += 20
                return len
                """
            );
        }
    }
}
