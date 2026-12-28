using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class gml_Script_scr_Redirect_Elevator_Destination
    {
        internal static string[] DependsOn()
        {
            return new string[] {
                "gml_Script_scr_Warp_Samus"
            };
        }

        internal static void Apply(UndertaleData gmData)
        {
            CodeUtils.CreateFunction(
                gmData,
                "gml_Script_scr_Redirect_Elevator_Destination",
                """
                var elevator_id = string(argument0)
                var elevator = ds_map_find_value(global.ELEVATORS, elevator_id)
                if (is_undefined(elevator))
                    return 0;
                obj_MAIN.Screen_Cover_Alpha = 1
                obj_MAIN.Screen_Cover_Dir = -1
                if (ds_map_find_value(elevator, "end_game") > 0)
                    scr_Go_to_Ending()
                else
                {
                    var xx = ds_map_find_value(elevator, "destination_x")
                    var yy = ds_map_find_value(elevator, "destination_y")
                    scr_Warp_Samus(xx, yy)
                }
                return 1;
                """
            );
        }
    }
}
