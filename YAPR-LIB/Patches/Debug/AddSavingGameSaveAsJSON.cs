using UndertaleModLib;
using UndertaleModLib.Decompiler;

namespace YAPR_LIB.Patches.Debug
{
    internal static class AddSavingGameSaveAsJSON
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
        {
            var scr_Save_Data_Full_code = gmData.Code.ByName("gml_Script_scr_Save_Data_Full");
            var scr_Save_Data_Full = Decompiler.Decompile(scr_Save_Data_Full_code, decompileContext);

            scr_Save_Data_Full = scr_Save_Data_Full.Replace(
                """
                DATA_save(obj_MAIN.Save_File, 2, json_encode(save_map))
                """,
                """
                DATA_save(obj_MAIN.Save_File+".json", 100, json_encode(save_map))
                DATA_save(obj_MAIN.Save_File, 2, json_encode(save_map))
                """
            );

            scr_Save_Data_Full_code.ReplaceGML(scr_Save_Data_Full, gmData);
        }
    }
}
