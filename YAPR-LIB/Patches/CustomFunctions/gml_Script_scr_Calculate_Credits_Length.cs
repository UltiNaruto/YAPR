using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class gml_Script_scr_Calculate_Credits_Length
    {
        internal static string[] DependsOn()
        {
            return new string[0];
        }

        internal static void Apply(UndertaleData gmData)
        {
            CodeUtils.CreateFunction(
                gmData,
                "gml_Script_scr_Calculate_Credits_Length",
                """
                var credits = argument0
                var credits_categories = argument1

                if (Credits_Translation_Speed <= 0)
                    return 0

                var cat_count = ds_list_size(credits_categories)
                if (cat_count == 0)
                    return 0

                var font_bak = draw_get_font()
                draw_set_font(Credits_Font)
                var font_size = string_height("A")
                draw_set_font(font_bak)

                var len = camera_get_view_height(view_camera[0])
                for (var i = 0; i < cat_count; i++)
                {
                    var credits_category = ds_list_find_value(credits_categories, i)
                    var entry_count = 0

                    if (ds_map_exists(credits, credits_category))
                    {
                        var entry = ds_map_find_value(credits, credits_category)
                        if (!is_undefined(entry))
                            entry_count = ds_list_size(entry)
                    }

                    len += 1.5 * font_size
                    if (entry_count == 0 || (entry_count == 1 && ds_list_find_value(entry, 0) == ""))
                    {
                        len += 2 * font_size
                    }
                    else
                    {
                        len += 5 + entry_count * (font_size + 5)
                    }
                }

                len += 8 * font_size
                return ceil(len / Credits_Translation_Speed)
                """
            );
        }
    }
}
