using UndertaleModLib.Decompiler;
using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.QoL
{
    public static class WarpToStart
    {
        public static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
        {
            var scr_Draw_Pause_Screen_code = gmData.Code.ByName("gml_Script_scr_Draw_Pause_Screen");
            var scr_Draw_Pause_Screen = Decompiler.Decompile(scr_Draw_Pause_Screen_code, decompileContext);

            scr_Draw_Pause_Screen = scr_Draw_Pause_Screen.Replace(
                """
                xx = center_x - global.CAMERA_W - Pause_Menu_X
                yy = center_y + 25
                c = c_black
                if (Pause_Cursor == 1 && Pause_Menu_Select == 1)
                    c = make_color_rgb(25, 75, 150)
                scr_Draw_Text_Outline(xx, yy, "TITLE SCREEN", c_white, c, font_Metroid)
                draw_set_halign(fa_left)
                draw_set_alpha(1)
                """,
                """
                xx = center_x - global.CAMERA_W - Pause_Menu_X
                yy = center_y
                c = c_black
                if (Pause_Cursor == 1 && Pause_Menu_Select == 1)
                    c = make_color_rgb(25, 75, 150)
                if (Escaping > 0 || obj_Samus.Riding > 0)
                    c_main = 8421504
                scr_Draw_Text_Outline(xx, yy, "WARP TO START", c_main, c, font_Metroid)
                xx = center_x - global.CAMERA_W - Pause_Menu_X
                yy = center_y + 25
                c = c_black
                if (Pause_Cursor == 2 && Pause_Menu_Select == 1)
                    c = make_color_rgb(25, 75, 150)
                scr_Draw_Text_Outline(xx, yy, "TITLE SCREEN", c_white, c, font_Metroid)
                draw_set_halign(fa_left)
                draw_set_alpha(1)
                """
            );

            scr_Draw_Pause_Screen_code.ReplaceGML(scr_Draw_Pause_Screen, gmData);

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

            var scr_Handle_Pause_Menu_code = gmData.Code.ByName("gml_Script_scr_Handle_Pause_Menu");
            var scr_Handle_Pause_Menu = Decompiler.Decompile(scr_Handle_Pause_Menu_code, decompileContext);

            scr_Handle_Pause_Menu = scr_Handle_Pause_Menu.Replace(
                """
                if (obj_MAIN.Elevator_Transition > 0)
                    allow_pause = 0
                """,
                """
                if (obj_MAIN.Elevator_Transition > 0)
                    allow_pause = 0
                if (obj_Samus.Riding > 0)
                    allow_pause = 0
                """
            );

            scr_Handle_Pause_Menu = scr_Handle_Pause_Menu.Replace(
                "Pause_Cursor = clamp(Pause_Cursor, 0, 1)",
                "Pause_Cursor = clamp(Pause_Cursor, 0, 2)"
            );

            scr_Handle_Pause_Menu = scr_Handle_Pause_Menu.Replace(
                """
                            if (Pause_Cursor == 1)
                                scr_Return_To_Title()
                """,
                """
                            if (Pause_Cursor == 1 && Escaping == 0 && obj_Samus.Riding == 0)
                            {
                                global.RUN_DATA[(2 << 0)] += 1
                                scr_Replay_Add_Stamp(2, 7)
                                Pause_Trans = -1
                                scr_Warp_Samus(global.START_LOCATION_X, global.START_LOCATION_Y)
                                obj_Samus.Energy = (99 + (100 * obj_Samus.Upgrade[7]))
                                obj_Samus.Previous_Energy = obj_Samus.Energy
                                obj_Samus.Ammo[1] = obj_Samus.Ammo_Cap[1]
                                obj_Samus.Ammo[2] = obj_Samus.Ammo_Cap[2]
                                obj_Samus.Ammo[3] = obj_Samus.Ammo_Cap[3]
                                Current_Event = (2 << 0)
                                Current_Event_Timer = 190
                                Spawn_Location = 0
                                play_bgm(bgm_Samus_Entrance, 0)
                            }
                            if (Pause_Cursor == 2)
                                scr_Return_To_Title()
                """
            );

            scr_Handle_Pause_Menu_code.ReplaceGML(scr_Handle_Pause_Menu, gmData);

            var Replay_Add_Event_code = gmData.Code.ByName("gml_Script_Replay_Add_Event");
            var Replay_Add_Event = Decompiler.Decompile(Replay_Add_Event_code, decompileContext);

            Replay_Add_Event = Replay_Add_Event.Replace(
                """
                    if (num == 6)
                    {
                        event = "Saved"
                        Replay_Save_State()
                    }
                """,
                """
                    if (num == 6)
                    {
                        event = "Saved"
                        Replay_Save_State()
                    }
                    if (num == 7)
                        event = "Warped To Start"
                """
            );

            Replay_Add_Event_code.ReplaceGML(Replay_Add_Event, gmData);
        }
    }
}
