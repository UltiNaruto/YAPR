using UndertaleModLib;

namespace YAPR_LIB.Patches.Fixes
{
    internal static class MakeAllItemsSpriteCollisionTheSame
    {
        internal static void Apply(UndertaleData gmData)
        {
            foreach(var spr in gmData.Sprites)
            {
                if (spr.Name.Content.StartsWith("spr_ITEM_"))
                {
                    spr.BBoxMode = 2;
                    spr.MarginLeft = 0;
                    spr.MarginRight = (ushort)(spr.Width - 1);
                    spr.MarginBottom = (ushort)spr.Height;
                    spr.MarginTop = 0;

                    foreach(var maskEntry in spr.CollisionMasks)
                        for (var i = 0; i < maskEntry.Data.Length; i++)
                            maskEntry.Data[i] = 0xff;
                }
            }
        }
    }
}
