using UndertaleModLib;
using UndertaleModLib.Decompiler;

namespace YAPR_LIB.Patches.Debug
{
    internal static class WinTheGame
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
        {
            var scr_Handle_Escape_code = gmData.Code.ByName("gml_Script_scr_Handle_Escape");
            var scr_Handle_Escape = Decompiler.Decompile(scr_Handle_Escape_code, new UndertaleModLib.Decompiler.GlobalDecompileContext(gmData, false));

            scr_Handle_Escape = """
                                if (keyboard_check_pressed(vk_f3))
                                {
                                    if (audio_system_is_available() == 1)
                                        audio_stop_all()
                                    obj_MAIN.Screen_Cover_Alpha = 1
                                    scr_Go_to_Ending()
                                }
                                """ + scr_Handle_Escape;

            scr_Handle_Escape_code.ReplaceGML(scr_Handle_Escape, gmData);
        }
    }
}
