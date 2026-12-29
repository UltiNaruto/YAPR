using UndertaleModLib;
using UndertaleModLib.Decompiler;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches
{
    internal static class CustomElevatorHandling
    {
        internal static void Apply(UndertaleData gmData, GlobalDecompileContext decompileContext, Dictionary<int, Elevator> Elevators)
        {
            if (Elevators is null || Elevators.Count == 0)
                return;

            var global_ELEVATORS = new Dictionary<int, Dictionary<string, int>>();
            foreach ((int idx, Elevator elv) in Elevators)
            {
                global_ELEVATORS.Add(idx, new Dictionary<string, int>()
                {
                    { "destination_x", elv.DestinationX },
                    { "destination_y", elv.DestinationY },
                    { "end_game", elv.EndGame ? 1 : 0 }
                });
            }

            CodeUtils.AddGlobalVariables(gmData, decompileContext, new Dictionary<String, Object>()
            {
                {
                    "ELEVATORS", global_ELEVATORS
                }
            });

            // obj_Elevator_Step_0
            var obj_Elevator_Step_0_code = gmData.Code.ByName("gml_Object_obj_Elevator_Step_0");
            var obj_Elevator_Step_0 = Decompiler.Decompile(obj_Elevator_Step_0_code, decompileContext);

            var insertIndex = obj_Elevator_Step_0.IndexOf("\n        if (stop == 1)");

            var customCode = """

                                     else
                                     {
                                         var starting_screen_x = floor((Starting_X / global.GAME_SCREEN_W))
                                         var starting_screen_y = floor((Starting_Y / global.GAME_SCREEN_H))
                                         screen_x = floor((x / global.GAME_SCREEN_W))
                                         screen_y = floor((y / global.GAME_SCREEN_H))
                                         if (starting_screen_x != screen_x || starting_screen_y != screen_y)
                                         {
                                             if (scr_Warp_From(id) == 1)
                                                 stop = 1
                                         }
                                     }
                             """;

            obj_Elevator_Step_0 = obj_Elevator_Step_0.Insert(insertIndex, customCode);

            obj_Elevator_Step_0_code.ReplaceGML(obj_Elevator_Step_0, gmData);
        }
    }
}
