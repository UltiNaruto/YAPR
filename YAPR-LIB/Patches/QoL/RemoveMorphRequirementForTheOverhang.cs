using UndertaleModLib;
using YAPR_LIB.Utils;

namespace YAPR_LIB.Patches.QoL
{
    internal static class RemoveMorphRequirementForTheOverhang
    {
        internal static void Apply(UndertaleData gmData, Room room)
        {
            if (room != Room.rm_Zebeth)
                return;

            // Remove all the blocks that require morph ball to get through The Overhang in Zebeth
            for (var i = 0; i < 8; i++)
            {
                gmData.Rooms[(int)room].Layers[2].TilesData.TileData[206][132 + i] = 0;
            }
        }
    }
}
