using UndertaleModLib.Decompiler;
using UndertaleModLib;

namespace YAPR_LIB.Patches.Fixes
{
    internal static class FixBadRNG
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext)
        {
            var obj_Enemy_Spawner_Create_0_code = gmData.Code.ByName("gml_Object_obj_Enemy_Spawner_Create_0");
            var obj_Enemy_Spawner_Create_0 = Decompiler.Decompile(obj_Enemy_Spawner_Create_0_code, decompileContext);

            obj_Enemy_Spawner_Create_0 += """
                                          if (room == rm_Zebeth && x == 7608 && y == 664)
                                              y = 728
                                          """;

            obj_Enemy_Spawner_Create_0_code.ReplaceGML(obj_Enemy_Spawner_Create_0, gmData);

            var obj_Enemy_Spawner_Step_0_code = gmData.Code.ByName("gml_Object_obj_Enemy_Spawner_Step_0");
            var obj_Enemy_Spawner_Step_0 = Decompiler.Decompile(obj_Enemy_Spawner_Step_0_code, decompileContext);

            obj_Enemy_Spawner_Step_0 = obj_Enemy_Spawner_Step_0.Replace(
                """
                    var cam_x_mid = camera_get_view_x(view_camera[0]) + global.CAMERA_W / 2
                """,
                """
                    var screen_x = floor((x / global.GAME_SCREEN_W));
                    var screen_y = floor((y / global.GAME_SCREEN_H));
                    var cam_x_mid = camera_get_view_x(view_camera[0]) + global.CAMERA_W / 2;
                """
            );

            obj_Enemy_Spawner_Step_0 = obj_Enemy_Spawner_Step_0.Replace(
                """
                    if (scr_Outside_View(x, y, 10) == 1)
                """,
                """
                    if (room == rm_Zebeth)
                    {
                        if (screen_x == 29)
                        {
                            if (screen_y == 2 || screen_y == 3)
                            {
                                if ((x == 7512 && y == 904) ||
                                    (x == 7592 && y == 856) ||
                                    (x == 7464 && y == 792) ||
                                    (x == 7608 && y == 728))
                                {
                                    ID_Slot = -1
                                    Spawn_Type = 18
                                    Spawn_Level = 0
                                }
                                else
                                    return;
                            }
                            if (screen_y == 10 || screen_y == 11 || screen_y == 12)
                            {
                                if ((x == 7592 && y == 2872) ||
                                    (x == 7528 && y == 2808) ||
                                    (x == 7592 && y == 2632) ||
                                    (x == 7528 && y == 2568))
                                {
                                    ID_Slot = -1
                                    Spawn_Type = 12
                                    Spawn_Level = 0
                                }
                            }
                        }
                    }
                    if (scr_Outside_View(x, y, 10) == 1)
                """
            );

            obj_Enemy_Spawner_Step_0_code.ReplaceGML(obj_Enemy_Spawner_Step_0, gmData);
        }
    }
}
