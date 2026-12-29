using UndertaleModLib;
using UndertaleModLib.Decompiler;

namespace YAPR_LIB.Patches.Debug
{
    internal static class DrawScreenCoords
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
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
                    scr_Draw_Text_Outline(xx, (yy + 20), "S. Size ("+string(global.GAME_SCREEN_W)+","+string(global.GAME_SCREEN_H)+")", c_white, c_black, font_Mago2)
                    scr_Draw_Text_Outline(xx, (yy + 30), "Samus ("+string(obj_Samus.x)+","+string(obj_Samus.y)+")", c_white, c_black, font_Mago2)
                    scr_Draw_Text_Outline(xx, (yy + 40), "Camera ("+string(camera_get_view_x(view_camera[0]))+","+string(camera_get_view_y(view_camera[0]))+")", c_white, c_black, font_Mago2)
                    scr_Draw_Text_Outline(xx, (yy + 50), "C. Size ("+string(camera_get_view_width(view_camera[0]))+","+string(camera_get_view_height(view_camera[0]))+")", c_white, c_black, font_Mago2)
                """
            );

            scr_Draw_HUD_code.ReplaceGML(scr_Draw_HUD, gmData);
        }
    }
}
