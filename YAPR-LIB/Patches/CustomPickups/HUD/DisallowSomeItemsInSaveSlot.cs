using UndertaleModLib;
using UndertaleModLib.Decompiler;

namespace YAPR_LIB.Patches.CustomPickups.HUD
{
    internal class DisallowSomeItemsInSaveSlot
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
        {
            var scr_TS_Draw_Save_code = gmData.Code.ByName("gml_Script_scr_TS_Draw_Save");
            var scr_TS_Draw_Save = Decompiler.Decompile(scr_TS_Draw_Save_code, decompileContext);

            scr_TS_Draw_Save = scr_TS_Draw_Save.Replace(
                """
                repeat special_items
                """,
                """
                var disallow_items = ds_list_create();
                ds_list_add(
                    disallow_items,
                    spr_Small_Star,
                    spr_ITEM_Nothing,
                    spr_ITEM_Missile,
                    spr_ITEM_Big_Missile,
                    spr_ITEM_Tourian_Key,
                    spr_ITEM_Multiworld_Item
                );
                repeat special_items
                """
            );

            scr_TS_Draw_Save = scr_TS_Draw_Save.Replace(
                """
                    if (global.Item_Sprite[item] != spr_Small_Star && global.Item_Sprite[item] != spr_ITEM_Missile)
                """,
                """
                    if (ds_list_find_index(disallow_items, global.Item_Sprite[item]) == -1)
                """
            );

            scr_TS_Draw_Save += """
                                ds_list_destroy(disallow_items);
                                """;

            scr_TS_Draw_Save_code.ReplaceGML(scr_TS_Draw_Save, gmData);
        }
    }
}
