using UndertaleModLib;
using UndertaleModLib.Decompiler;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.QoL
{
    internal static class RoomNameOnHUD
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext, RoomGuiType defaultValue)
        {
            CodeUtils.AddGlobalVariables(gmData, decompileContext, new Dictionary<string, object>()
            {
                { "ROOM_NAME_ON_HUD", (int)defaultValue },
                { "CURRENT_ROOM", "" },
                { "ROOM_NAME_REMAINING_DISPLAY_TIME", 0 },
                { "ROOM_NAME_TIME_TO_DISPLAY", 125 }
            });

            var ts_setup_menu_code = gmData.Code.ByName("gml_Script_scr_TS_Setup_Menu");
            var ts_setup_menu = Decompiler.Decompile(ts_setup_menu_code, decompileContext);

            ts_setup_menu = ts_setup_menu.Replace(
                """
                    scr_TS_Build_Option(10, (xx - 80), (yy + sep * 8.5), 70, 14, "ALT ESCAPE THEME", "OFF-ON-", 9, 4, 11, 8, -1, -1, -1)
                """,
                """
                    scr_TS_Build_Option(10, (xx - 80), (yy + sep * 8.5), 70, 14, "ALT ESCAPE THEME", "OFF-ON-", 9, 4, 11, 8, -1, 12, -1)
                """
            );

            ts_setup_menu = ts_setup_menu.Replace(
                """
                    scr_TS_Build_Option(11, (xx + 80), (yy + sep * 8.5), 70, 14, "SHOW UNEXPLORED MAP", "OFF-ON-", 10, 4, -1, 9, 10, -1, -1)
                """,
                """
                    scr_TS_Build_Option(11, (xx + 80), (yy + sep * 8.5), 70, 14, "SHOW UNEXPLORED MAP", "OFF-ON-", 10, 4, -1, 9, 10, 12, -1)
                    scr_TS_Build_Option(12, xx, (yy + (sep * 10)), 110, 14, "ROOM NAME ON HUD", "NONE-WITH FADE-ALWAYS-", 11, 4, 11, -1, 10, -1, -1)
                """
            );

            ts_setup_menu_code.ReplaceGML(ts_setup_menu, gmData);

            var ts_option_actions_code = gmData.Code.ByName("gml_Script_scr_TS_Option_Actions");
            var ts_option_actions = Decompiler.Decompile(ts_option_actions_code, decompileContext);

            ts_option_actions = ts_option_actions.Replace(
                """
                    if (action == 10)
                        global.SHOW_UNEXPLORED_MAP = wrap_val((global.SHOW_UNEXPLORED_MAP + 1), 0, 2)
                """,
                """
                    if (action == 10)
                        global.SHOW_UNEXPLORED_MAP = wrap_val((global.SHOW_UNEXPLORED_MAP + 1), 0, 2)
                    if (action == 11)
                        global.ROOM_NAME_ON_HUD = wrap_val((global.ROOM_NAME_ON_HUD + 1), 0, 3)
                """
            );

            ts_option_actions_code.ReplaceGML(ts_option_actions, gmData);

            var ts_update_option_code = gmData.Code.ByName("gml_Script_scr_TS_Update_Option");
            var ts_update_option = Decompiler.Decompile(ts_update_option_code, decompileContext);

            ts_update_option = ts_update_option.Replace(
                """
                }
                if (menu == 5)
                {
                """,
                """
                    if (name == "ROOM NAME ON HUD")
                    {
                        if (global.ROOM_NAME_ON_HUD == 0)
                            val = 0
                        if (global.ROOM_NAME_ON_HUD == 1)
                            val = 1
                        if (global.ROOM_NAME_ON_HUD == 2)
                            val = 2
                    }
                }
                if (menu == 5)
                {
                """
            );

            ts_update_option_code.ReplaceGML(ts_update_option, gmData);

            // display room name when transitioning room through a door
            var scr_Handle_Door_Transition_code = gmData.Code.ByName("gml_Script_scr_Handle_Door_Transition");
            var scr_Handle_Door_Transition = Decompiler.Decompile(scr_Handle_Door_Transition_code, decompileContext);

            scr_Handle_Door_Transition = scr_Handle_Door_Transition.Replace(
                """
                    if (Door_Transition == 3)
                    {
                        var time = 40

                """,
                """
                    // Don't show the current room if transitioning
                    if (Door_Transition == 3)
                    {
                        global.CURRENT_ROOM = ""
                        var time = 40

                """
            );

            scr_Handle_Door_Transition = scr_Handle_Door_Transition.Replace(
                """
                        Room_Transition_Timer -= 1
                        if (Room_Transition_Timer <= 0)
                        {

                """,
                """
                        Room_Transition_Timer -= 1
                        if (Room_Transition_Timer <= 0)
                        {
                            global.CURRENT_ROOM = scr_Current_Room_Name(Screen_X, Screen_Y)
                            global.ROOM_NAME_REMAINING_DISPLAY_TIME = global.ROOM_NAME_TIME_TO_DISPLAY

                """
            );

            scr_Handle_Door_Transition_code.ReplaceGML(scr_Handle_Door_Transition, gmData);

            // display room name when world is loaded
            var world_load_code = gmData.Code.ByName("gml_Script_World_Load");
            var world_load = Decompiler.Decompile(world_load_code, decompileContext);

            world_load = world_load.Replace(
                """
                        if (obj_NETWORK.Connection_Pos > -1)
                            NET_Apply_Shared_Data()

                """,
                """
                        if (obj_NETWORK.Connection_Pos > -1)
                            NET_Apply_Shared_Data()
                        global.CURRENT_ROOM = scr_Current_Room_Name(Screen_X, Screen_Y)
                        global.ROOM_NAME_REMAINING_DISPLAY_TIME = global.ROOM_NAME_TIME_TO_DISPLAY

                """
            );

            world_load_code.ReplaceGML(world_load, gmData);

            // display room name when using elevator
            var obj_Elevator_Step_0_code = gmData.Code.ByName("gml_Object_obj_Elevator_Step_0");
            var obj_Elevator_Step_0 = Decompiler.Decompile(obj_Elevator_Step_0_code, decompileContext);

            obj_Elevator_Step_0 = obj_Elevator_Step_0.Replace(
                """
                    if (obj_Samus.Dead > 0)
                """,
                """
                    global.CURRENT_ROOM = ""
                    if (obj_Samus.Dead > 0)
                """
            );

            obj_Elevator_Step_0 = obj_Elevator_Step_0.Replace(
                """
                            stop = 1

                """,
                """
                        {
                            stop = 1
                            var screen_x = floor((x / global.GAME_SCREEN_W))
                            var screen_y = floor((y / global.GAME_SCREEN_H))
                            global.CURRENT_ROOM = scr_Current_Room_Name(screen_x, screen_y)
                            global.ROOM_NAME_REMAINING_DISPLAY_TIME = global.ROOM_NAME_TIME_TO_DISPLAY
                        }

                """
            );

            obj_Elevator_Step_0_code.ReplaceGML(obj_Elevator_Step_0, gmData);

            // display room name on warp to start
            var scr_Handle_Pause_Menu_code = gmData.Code.ByName("gml_Script_scr_Handle_Pause_Menu");
            var scr_Handle_Pause_Menu = Decompiler.Decompile(scr_Handle_Pause_Menu_code, decompileContext);

            scr_Handle_Pause_Menu = scr_Handle_Pause_Menu.Replace(
                """
                                play_bgm(bgm_Samus_Entrance, 0)

                """,
                """
                                play_bgm(bgm_Samus_Entrance, 0)
                                var screen_x = floor((global.START_LOCATION_X / global.GAME_SCREEN_W))
                                var screen_y = floor((global.START_LOCATION_Y / global.GAME_SCREEN_H))
                                global.CURRENT_ROOM = scr_Current_Room_Name(screen_x, screen_y)
                                global.ROOM_NAME_REMAINING_DISPLAY_TIME = global.ROOM_NAME_TIME_TO_DISPLAY

                """
            );

            scr_Handle_Pause_Menu_code.ReplaceGML(scr_Handle_Pause_Menu, gmData);

            var scr_Draw_HUD_code = gmData.Code.ByName("gml_Script_scr_Draw_HUD");
            var scr_Draw_HUD = Decompiler.Decompile(scr_Draw_HUD_code, decompileContext);

            scr_Draw_HUD = scr_Draw_HUD.Replace(
                "    scr_Draw_Text_Outline(xx, yy, text, c_lime, c_black, font_Mago2)",
                """
                    scr_Draw_Text_Outline(xx, yy, text, c_lime, c_black, font_Mago2)
                    if (global.ROOM_NAME_ON_HUD >= 1 && global.ROOM_NAME_ON_HUD <= 2)
                    {
                        if (global.ROOM_NAME_ON_HUD == 1 && global.ROOM_NAME_REMAINING_DISPLAY_TIME > 0)
                        {
                            var fade_out = (global.ROOM_NAME_TIME_TO_DISPLAY * 0.1)
                            if (global.ROOM_NAME_REMAINING_DISPLAY_TIME >= 0 && global.ROOM_NAME_REMAINING_DISPLAY_TIME <= fade_out)
                                draw_set_alpha(global.ROOM_NAME_REMAINING_DISPLAY_TIME / fade_out)
                            else
                                draw_set_alpha(1)
                            global.ROOM_NAME_REMAINING_DISPLAY_TIME--
                        }
                        if (global.ROOM_NAME_REMAINING_DISPLAY_TIME == 0)
                            global.CURRENT_ROOM = ""
                        var orig_valign = draw_get_valign()
                        draw_set_valign(fa_bottom)
                        draw_set_color(c_white)
                        draw_text_ext((cam_x + (border_w / 2)), ((cam_y + cam_h) - 5), global.CURRENT_ROOM, 10, (border_w - 20))
                        draw_set_color(c_lime)
                        draw_set_valign(orig_valign)
                        draw_set_alpha(1)
                    }
                """
            );

            scr_Draw_HUD_code.ReplaceGML(scr_Draw_HUD, gmData);

            var scr_Save_Options_code = gmData.Code.ByName("gml_Script_scr_Save_Options");
            var scr_Save_Options = Decompiler.Decompile(scr_Save_Options_code, decompileContext);

            scr_Save_Options = scr_Save_Options.Replace(
                """
                ini_write_real("GAME OPTIONS", "Show Unexplored Map", global.SHOW_UNEXPLORED_MAP)
                """,
                """
                ini_write_real("GAME OPTIONS", "Show Unexplored Map", global.SHOW_UNEXPLORED_MAP)
                ini_write_real("GAME OPTIONS", "Room Name on HUD", global.ROOM_NAME_ON_HUD)
                """
            );

            scr_Save_Options_code.ReplaceGML(scr_Save_Options, gmData);

            var scr_Load_Options_code = gmData.Code.ByName("gml_Script_scr_Load_Options");
            var scr_Load_Options = Decompiler.Decompile(scr_Load_Options_code, decompileContext);

            scr_Load_Options = scr_Load_Options.Replace(
                """
                global.SHOW_UNEXPLORED_MAP = clamp(round(global.SHOW_UNEXPLORED_MAP), 0, 1)
                """,
                """
                global.SHOW_UNEXPLORED_MAP = clamp(round(global.SHOW_UNEXPLORED_MAP), 0, 1)
                global.ROOM_NAME_ON_HUD = ini_read_real("GAME OPTIONS", "Room Name on HUD", 0)
                global.ROOM_NAME_ON_HUD = clamp(round(global.ROOM_NAME_ON_HUD), 0, 2)
                """
            );

            scr_Load_Options_code.ReplaceGML(scr_Load_Options, gmData);
        }
    }
}
