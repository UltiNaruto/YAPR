using UndertaleModLib;
using UndertaleModLib.Decompiler;

namespace YAPR_LIB.Patches.Debug
{
    public static class DrawScreenCoords
    {
        public static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
        {
            var scr_Draw_HUD_code = gmData.Code.ByName("gml_Script_scr_Draw_HUD");
            var scr_Draw_HUD = Decompiler.Decompile(scr_Draw_HUD_code, decompileContext);

            scr_Draw_HUD = scr_Draw_HUD.Replace(
                """
                    scr_Draw_Text_Outline(xx, yy, text, c_lime, c_black, font_Mago2)
                """,
                """
                    scr_Draw_Text_Outline(xx, yy, text, c_lime, c_black, font_Mago2)
                    scr_Draw_Text_Outline(xx, (yy + 10), "Screen ("+string(Screen_X)+","+string(Screen_Y)+")", c_white, c_black, font_Mago2)
                    scr_Draw_Text_Outline(xx, (yy + 20), "Samus ("+string(obj_Samus.x)+","+string(obj_Samus.y)+")", c_white, c_black, font_Mago2)
                """
            );

            scr_Draw_HUD_code.ReplaceGML(scr_Draw_HUD, gmData);
        }
    }
}
