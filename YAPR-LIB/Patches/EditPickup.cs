using UndertaleModLib;
using UndertaleModLib.Models;
using YAPR_LIB.Extensions;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches
{
    public static class EditPickup
    {
        static int GetIndexFromObjectIndex(Room room, int obj_id)
        {
            if (room != Room.rm_Zebeth)
                throw new NotImplementedException();

            if (obj_id == 100018)
                return 0;
            else if (obj_id >= 100027 && obj_id <= 100063) // 1 to 37
                return obj_id - 100026;
            else if (obj_id >= 100083 && obj_id <= 100086) // 38 to 41
                return 38 + (obj_id - 100083);

            throw new NotImplementedException();
        }

        public static void Apply(UndertaleData gmData, Text lockedText, Room room, int obj_id, Pickup pickup)
        {
            if (lockedText is null || lockedText.Header is null || lockedText.Description is null)
                throw new ArgumentNullException();

            var original_object = pickup.Type is null ? PickupType.GetObjectFromName("Nothing") : pickup.Type.ObjectName;
            var display_name = pickup.Type is null ? "Nothing" : pickup.Type.DisplayName;
            var item_type = pickup.Type is null ? 20 : pickup.Type.Type;
            var acquired_message = pickup.Type is null ? PickupType.GetAcquiredSfxFromName("Nothing") : pickup.Type.AcquiredSoundName;
            var sprite = pickup.Model is null ? PickupType.GetSpriteNameFromName("Nothing") : pickup.Model.SpriteName;

            var idx = pickup.Index is not null ? pickup.Index : GetIndexFromObjectIndex(room, obj_id);
            var pickup_obj = gmData.Rooms[(int)room]
                                   .GameObjects
                                   .Select(obj => obj)
                                   .FirstOrDefault(obj => obj.InstanceID == obj_id);
            if (pickup_obj is null) return;

            var new_pickup_obj_type = gmData.GameObjects
                                            .Select(obj => obj)
                                            .FirstOrDefault(obj => obj.Name.Content == original_object);

            if (new_pickup_obj_type is null)
                return;

            new_pickup_obj_type = new_pickup_obj_type.Clone();

            if (new_pickup_obj_type is null) return;

            var new_pickup_obj_sprite = gmData.Sprites
                                              .Select(spr => spr)
                                              .FirstOrDefault(spr => spr.Name.Content == sprite);

            if (new_pickup_obj_sprite is null) return;

            // Events

            var obj_randomizerItem__Create_0_code_str = new UndertaleString($"gml_Object_obj_RandomizerItem_{idx}_Create_0");
            gmData.Strings.Add(obj_randomizerItem__Create_0_code_str);

            var obj_randomizerItem__Create_0_code = new UndertaleCode();
            obj_randomizerItem__Create_0_code.Name = obj_randomizerItem__Create_0_code_str;
            var code = $$"""
                         event_inherited()
                         Item_Name = "{{pickup.Type}}"
                         Item_ID = {{idx}}
                         Item_Type = {{item_type}}
                         Item_Quantity = {{pickup.Quantity}}
                         Item_Acquired_Sound = {{acquired_message}}
                         Item_Text_Header = "{{(pickup.Text?.Header ?? string.Empty).ToUpper()}}"
                         Item_Text_Description = "{{String.Join("\n", pickup.Text?.Description ?? new List<string>())}}"
                         Item_Text_Locked_Header = "{{lockedText.Header.ToUpper()}}"
                         Item_Text_Locked_Description = "{{String.Join("\n", lockedText.Description)}}"
                         Item_Is_Launcher = {{(display_name == "Missile Launcher" ? 1 : 0)}};
                         sprite_index = {{sprite}}

                         """;
            if (obj_id >= 100083 && obj_id <= 100086)
                code += "Active = 0";
            code += "\n";

            obj_randomizerItem__Create_0_code.ReplaceGML(code, gmData);
            gmData.Code.Add(obj_randomizerItem__Create_0_code);

            var obj_randomizerItem__PreCreate_0_code_str = new UndertaleString($"gml_Object_obj_RandomizerItem_{idx}_PreCreate_0");
            gmData.Strings.Add(obj_randomizerItem__PreCreate_0_code_str);

            var obj_randomizerItem__PreCreate_0_code = new UndertaleCode();
            obj_randomizerItem__PreCreate_0_code.Name = obj_randomizerItem__PreCreate_0_code_str;
            obj_randomizerItem__PreCreate_0_code.ReplaceGML("event_inherited()\n", gmData);

            gmData.Code.Add(obj_randomizerItem__PreCreate_0_code);

            var obj_randomizerItem__Step_0_code_str = new UndertaleString($"gml_Object_obj_RandomizerItem_{idx}_Step_0");
            gmData.Strings.Add(obj_randomizerItem__Step_0_code_str);

            var obj_randomizerItem__Step_0_code = new UndertaleCode();
            obj_randomizerItem__Step_0_code.Name = obj_randomizerItem__Step_0_code_str;
            obj_randomizerItem__Step_0_code.ReplaceGML(
              $$"""
                Item_ID = {{idx}}
                sprite_index = {{sprite}}

                if (global.Save_Data[global.GAME_WORLD, global.GAME_SAVE] > -1)
                {
                    var save_items_list = ds_map_find_value(global.Save_Data[global.GAME_WORLD, global.GAME_SAVE], "ITEMS")
                    if (save_items_list != undefined)
                    {
                        var item_data = ds_list_find_value(save_items_list, {{idx}})
                        if (item_data != undefined && Collect == 0)
                        {
                            if (room == rm_Zebeth)
                            {
                                if (id >= 100018 && id < 100083)
                                    Hidden = 0;
                                else if (id >= 100083 && id <= 100084)
                                    Hidden = instance_exists(obj_Boss_Kraid);
                                else if (id >= 100085 && id <= 100086)
                                    Hidden = instance_exists(obj_Boss_Ridley);

                                Active = (ds_map_find_value(item_data, "collected") == 1 || Hidden == 1) ? 0 : 1;
                            }
                        }
                    }
                }

                event_inherited();
                """,
                gmData
            );

            gmData.Code.Add(obj_randomizerItem__Step_0_code);

            // Game object creation

            var obj_randomizerItem__str = new UndertaleString($"obj_RandomizerItem_{idx}");
            gmData.Strings.Add(obj_randomizerItem__str);

            var pickup_obj_event_create_0 = new UndertaleGameObject.Event();
            pickup_obj_event_create_0.Actions.Add(new UndertaleGameObject.EventAction()
            {
                CodeId = obj_randomizerItem__Create_0_code
            });

            var pickup_obj_event_precreate_0 = new UndertaleGameObject.Event();
            pickup_obj_event_precreate_0.Actions.Add(new UndertaleGameObject.EventAction()
            {
                CodeId = obj_randomizerItem__PreCreate_0_code
            });

            var pickup_obj_event_step_0 = new UndertaleGameObject.Event();
            pickup_obj_event_step_0.Actions.Add(new UndertaleGameObject.EventAction()
            {
                CodeId = obj_randomizerItem__Step_0_code
            });

            pickup_obj.ObjectDefinition = new_pickup_obj_type;
            pickup_obj.ObjectDefinition.Events[(int)EventType.Create].Add(pickup_obj_event_create_0);
            pickup_obj.ObjectDefinition.Events[(int)EventType.PreCreate].Add(pickup_obj_event_precreate_0);
            pickup_obj.ObjectDefinition.Events[(int)EventType.Step].Add(pickup_obj_event_step_0);
            pickup_obj.ObjectDefinition.Name = obj_randomizerItem__str;

            gmData.GameObjects.Add(new_pickup_obj_type);
        }
    }
}
