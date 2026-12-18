using UndertaleModLib;
using UndertaleModLib.Decompiler;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches
{
    public static class AddCreditsScreen
    {
        public static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext, Room room, List<Text>? creditsString)
        {
            if (room == Room.rm_Novus)
                throw new NotImplementedException();

            if (creditsString is null)
                return;

            var obj_End_Screen_Create_0_code = gmData.Code.ByName("gml_Object_obj_End_Screen_Create_0");
            var obj_End_Screen_Create_0 = Decompiler.Decompile(obj_End_Screen_Create_0_code, decompileContext);
            /*var init_credits = "Credits = [\n";
            foreach (var entry in creditsString)
            {
                init_credits += $$"""
                                    [
                                        "{{entry.Header}}"
                                """;
                if (entry.Description?.Count > 0)
                {
                    init_credits += """
                                ,
                                        [

                                """;
                    foreach (var desc in entry.Description)
                    {
                        init_credits += $$"""
                                                    "{{desc}}",
                                          
                                        """;
                    }
                    init_credits = init_credits.Substring(0, init_credits.LastIndexOf(',')) + "\n";
                    init_credits += """
                                        ]

                                """;
                }

                init_credits += """
                                ],
                                
                            """;
            }
            init_credits = init_credits.Substring(0, init_credits.LastIndexOf(',')) + "\n";
            init_credits += """
                            ]
                                
                            """;*/
            var init_credits = """
                               Credits = ds_map_create()
                               Credits_Categories = ds_list_create()

                               // Original Game Credits
                               var list = ds_list_create()
                               ds_list_add(list, "")
                               ds_map_add(Credits, "STAFF CREDITS", list)
                               ds_list_add(Credits_Categories, "STAFF CREDITS")
                               list = ds_list_create()
                               ds_list_add(list, "VACANTSHADE")
                               ds_list_add(list, "")
                               ds_map_add(Credits, "PROGRAMMING", list)
                               ds_list_add(Credits_Categories, "PROGRAMMING")
                               list = ds_list_create()
                               ds_list_add(list, "LOEDER - 8-BIT AUDIO")
                               ds_list_add(list, "MINIMACRO SOUND - 8-BIT AUDIO")
                               ds_list_add(list, "METROID RECON")
                               ds_list_add(list, "")
                               ds_map_add(Credits, "SOUND", list)
                               ds_list_add(Credits_Categories, "SOUND")
                               list = ds_list_create()
                               ds_list_add(list, "OMEGACHAINO - VARIOUS GRAPHICS")
                               ds_list_add(list, "METROID VIOLINIST - SHIP GRAPHICS")
                               ds_list_add(list, "SMITHY GCN - RIDLEY GRAPHICS")
                               ds_list_add(list, "")
                               ds_list_add(list, "NESMAPS.COM - RIPPED GRAPHICS")
                               ds_list_add(list, "SPRITERS-RESOURCE.COM - RIPPED GRAPHICS")
                               ds_list_add(list, "GUSSPRINT - RIPPED GRAPHICS")
                               ds_list_add(list, "")
                               ds_map_add(Credits, "GRAPHICS", list)
                               ds_list_add(Credits_Categories, "GRAPHICS")
                               list = ds_list_create()
                               ds_list_add(list, "FAMILY AND FRIENDS WHO TESTED THE GAME.")
                               ds_list_add(list, "STREAMERS AND ALL THOSE WHO SUPPORTED THE PROJECT.")
                               ds_list_add(list, "NINTENDO FOR CREATING THE METROID SERIES.")
                               ds_list_add(list, "")
                               ds_map_add(Credits, "SPECIAL THANKS", list)
                               ds_list_add(Credits_Categories, "SPECIAL THANKS")
                               list = ds_list_create()
                               ds_list_add(list, "THIS GAME IS A PURELY WORK OF FANDOM.")
                               ds_list_add(list, "IT IS COMPLETELY NONPROFIT AND NONCOMMERCIAL.")
                               ds_list_add(list, "")
                               ds_list_add(list, "")
                               ds_map_add(Credits, "DISCLAIMER", list)
                               ds_list_add(Credits_Categories, "DISCLAIMER")

                               """;

            foreach (var entry in creditsString)
            {
                init_credits += """
                                list = ds_list_create()

                                """;
                foreach (var desc in entry.Description)
                {
                    init_credits += $$"""
                                      ds_list_add(list, "{{desc.ToUpper()}}")

                                      """;
                }

                init_credits += $$"""
                                  ds_list_add(list, "")
                                  ds_map_add(Credits, "{{entry.Header.ToUpper()}}", list)
                                  ds_list_add(Credits_Categories, "{{entry.Header.ToUpper()}}")

                                  """;
            }
            init_credits += """
                            Credits_Translation_Speed = 1
                            Credits_Font = font_Metroid
                            Credits_Scroll = 0
                            Credits_Scroll_Start_Time = 20 * Credits_Translation_Speed
                            Credits_Displayed_Time = scr_Calculate_Credits_Length(Credits, Credits_Categories)
                            Credits_Scroll_End_Time = (Credits_Displayed_Time - 50) * Credits_Translation_Speed

                            """;

            obj_End_Screen_Create_0 = obj_End_Screen_Create_0.Replace(
                """
                Go_To_Room = 1
                """,
              $$"""
                Go_To_Room = 1
                {{init_credits}}
                """
            );
            obj_End_Screen_Create_0_code.ReplaceGML(obj_End_Screen_Create_0, gmData);

            var obj_End_Screen_Step_0_code = gmData.Code.ByName("gml_Object_obj_End_Screen_Step_0");
            var obj_End_Screen_Step_0 = Decompiler.Decompile(obj_End_Screen_Step_0_code, decompileContext);

            if (room == Room.rm_Zebeth)
            {
                obj_End_Screen_Step_0 = obj_End_Screen_Step_0.Replace(
                    """
                        var lay = layer_get_id("Tiles_Ground")
                        layer_set_visible(lay, 1)
                    """,
                    """
                        var lay = layer_get_id("Tiles_Ground")
                        layer_set_visible(lay, 1)
                        if (Timer < Credits_Scroll_End_Time)
                        {
                            if (Timer > Credits_Scroll_Start_Time)
                                Credits_Scroll += Credits_Translation_Speed
                            obj_Samus_Ending.Timer = 0
                        }
                        obj_Samus_Ending.Active = Timer > Credits_Scroll_End_Time
                        obj_Samus_Ending.Visible = Timer > Credits_Scroll_End_Time
                    """
                );

                obj_End_Screen_Step_0 = obj_End_Screen_Step_0.Replace(
                    "if (input == 1 && Timer > 600)",
                    "if (input == 1 && Timer > (Credits_Displayed_Time + 300))"
                );
            }

            obj_End_Screen_Step_0_code.ReplaceGML(obj_End_Screen_Step_0, gmData);

            var obj_End_Screen_Draw_0_code = gmData.Code.ByName("gml_Object_obj_End_Screen_Draw_0");
            var obj_End_Screen_Draw_0 = Decompiler.Decompile(obj_End_Screen_Draw_0_code, decompileContext);

            if (room == Room.rm_Zebeth)
            {
                obj_End_Screen_Draw_0 = obj_End_Screen_Draw_0.Replace(
                    """
                        draw_set_color(c_white)
                        draw_set_font(font_Metroid)
                        draw_text(146, 15, "GREAT !!")
                        draw_text(64, 40, "YOU FULFILED YOUR MISSION.")
                        draw_text(64, 55, "IT WILL REVIVE PEACE IN")
                        draw_text(56, 70, "SPACE.")
                        draw_text(64, 85, "BUT,IT MAY BE INVADED BY")
                        draw_text(56, 100, "THE OTHER METROID.")
                        draw_text(64, 115, "PRAY FOR A TRUE PEACE IN")
                        draw_text(56, 130, "SPACE!")
                    """,
                    """
                        if (Timer > Credits_Displayed_Time)
                        {
                            draw_set_color(c_white)
                            draw_set_font(font_Metroid)
                            draw_text(146, 15, "GREAT !!")
                            draw_text(64, 40, "YOU FULFILED YOUR MISSION.")
                            draw_text(64, 55, "IT WILL REVIVE PEACE IN")
                            draw_text(56, 70, "SPACE.")
                            draw_text(64, 85, "BUT,IT MAY BE INVADED BY")
                            draw_text(56, 100, "THE OTHER METROID.")
                            draw_text(64, 115, "PRAY FOR A TRUE PEACE IN")
                            draw_text(56, 130, "SPACE!")
                        }
                        else
                        {
                            var cx = camera_get_view_x(view_camera[0])
                            var cy = camera_get_view_y(view_camera[0])
                            var cw = camera_get_view_width(view_camera[0])
                            var ch = camera_get_view_height(view_camera[0])

                            var font_bak = draw_get_font()
                            var cat_count = ds_list_size(Credits_Categories)

                            if (Timer >= Credits_Scroll_End_Time && Timer <= Credits_Displayed_Time)
                                draw_set_alpha((1 - ((Timer - Credits_Scroll_End_Time) / (Credits_Displayed_Time - Credits_Scroll_End_Time))))

                            if (Timer <= Credits_Displayed_Time)
                            {
                                var c = c_black
                                draw_rectangle_color(cx, cy, cx + cw, cy + ch, c, c, c, c, 0)
                            }

                            if (Timer > Credits_Scroll_Start_Time)
                            {
                                var xx = 168
                                var yy = ch - Credits_Scroll
                                draw_set_font(Credits_Font)
                                var font_size = string_height("A")
                                draw_set_halign(fa_center)

                                for (var i = 0; i < cat_count; i++)
                                {
                                    var cat = ds_list_find_value(Credits_Categories, i)
                                    var entry_count = 0
                                    var entry = -1

                                    if (ds_map_exists(Credits, cat))
                                    {
                                        entry = ds_map_find_value(Credits, cat)
                                        entry_count = ds_list_size(entry)
                                    }

                                    draw_set_color(c_red)
                                    if (entry_count == 0 || (entry_count == 1 && ds_list_find_value(entry, 0) == ""))
                                        draw_text_transformed(xx, yy, cat, 2.5, 2.5, 0)
                                    else
                                        draw_text_transformed(xx, yy, cat, 1.5, 1.5, 0)

                                    yy += 1.5 * font_size
                                    if (entry_count == 1 && ds_list_find_value(entry, 0) == "")
                                        yy += 2 * font_size
                                    else
                                    {
                                        yy += 5
                                        for (var j = 0; j < entry_count; j++)
                                        {
                                            var sub_entry = ds_list_find_value(entry, j)
                                            draw_set_color(c_white)
                                            draw_text(xx, yy, sub_entry)
                                            yy += font_size + 5
                                        }
                                    }
                                }

                                draw_set_font(font_bak)
                                draw_set_halign(fa_left)
                                draw_set_color(c_white)
                            }
                            draw_set_alpha(1)
                        }
                    """
                );

                obj_End_Screen_Draw_0 = obj_End_Screen_Draw_0.Replace(
                    "var n = 300",
                    "var n = Credits_Displayed_Time + 200"
                );
            }

            obj_End_Screen_Draw_0_code.ReplaceGML(obj_End_Screen_Draw_0, gmData);
        }
    }
}
