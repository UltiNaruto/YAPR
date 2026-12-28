using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.CustomFunctions
{
    internal static class gml_Script_scr_Warp_Samus
    {
        internal static string[] DependsOn()
        {
            return new string[0];
        }

        internal static void Apply(UndertaleData gmData)
        {
            CodeUtils.CreateFunction(
                gmData,
                "gml_Script_scr_Warp_Samus",
                """
                if (audio_system_is_available() == 1)
                    audio_stop_all()
                obj_MAIN.Screen_Cover_Alpha = 1
                obj_MAIN.Screen_Cover_Dir = -1
                obj_Samus.x = argument0
                obj_Samus.y = argument1
                obj_Samus.Previous_X = obj_Samus.x
                obj_Samus.Previous_Y = obj_Samus.y
                obj_Samus.H_Speed = 0
                obj_Samus.V_Speed = 0
                obj_Samus.H_Move = 0
                obj_Samus.V_Move = 0
                obj_Samus.Facing = 0
                obj_Samus.Direction_Time = 0
                obj_Samus.Momentum = 0
                obj_Samus.Slowed = 0
                obj_Samus.Mid_Air_Jump_Glitch = 0
                obj_Samus.Morphed = 0
                obj_Samus.Spinning = 0
                obj_Samus.Grounded = 1
                obj_Samus.Riding = 0
                obj_Samus.Sliding = 0
                obj_Samus.Platform = -1
                obj_Samus.In_Platform = -1
                obj_Samus.Springjump_Buffer = 0
                obj_Samus.Springjumped = 0
                obj_Samus.In_Lava = 0
                obj_Samus.Lava_Check = 0
                obj_Samus.Lava_Timer = 0
                obj_Samus.Spike_Contact = -1
                obj_Samus.Last_Step_Image = -1
                
                obj_MAIN.Screen_X = floor(obj_Samus.x / global.GAME_SCREEN_W)
                obj_MAIN.Screen_Y = floor(obj_Samus.y / global.GAME_SCREEN_H)
                obj_MAIN.Screen_X_Pre = obj_MAIN.Screen_X
                obj_MAIN.Screen_Y_Pre = obj_MAIN.Screen_Y
                
                var widescreen_offset = (global.CAMERA_W - global.GAME_SCREEN_W) / 2;
                
                var screen_left = (floor(obj_Samus.x / global.GAME_SCREEN_W) * global.GAME_SCREEN_W) - widescreen_offset
                var screen_right = screen_left + global.GAME_SCREEN_W
                
                var xx = clamp(obj_Samus.x - (global.CAMERA_W / 2), screen_left, screen_right)
                var yy = floor(obj_Samus.y / global.GAME_SCREEN_H) * global.GAME_SCREEN_H
                
                camera_set_view_pos(view_camera[0], xx, yy)
                
                obj_MAIN.Door_Transition = 0
                obj_MAIN.Elevator_Transition = 0
                obj_MAIN.Room_Transition_Step = 0
                """
            );
        }
    }
}
