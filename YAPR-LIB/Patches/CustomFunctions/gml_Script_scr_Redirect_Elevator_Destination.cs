using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class gml_Script_scr_Redirect_Elevator_Destination
    {
        internal static string[] DependsOn()
        {
            return new string[0];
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
                    obj_Samus.Riding = 0
                    obj_Samus.x = ds_map_find_value(elevator, "destination_x")
                    obj_Samus.y = ds_map_find_value(elevator, "destination_y")
                    screen_x = floor((obj_Samus.x / global.GAME_SCREEN_W))
                    screen_y = floor((obj_Samus.y / global.GAME_SCREEN_H))
                    var xx = ((screen_x * global.GAME_SCREEN_W) - ((camera_get_view_width(view_camera[0]) - global.GAME_SCREEN_W) / 2))
                    var yy = (screen_y * global.GAME_SCREEN_H)
                    camera_set_view_pos(view_camera[0], xx, yy)
                }
                return 1;
                """
            );
        }
    }
}
