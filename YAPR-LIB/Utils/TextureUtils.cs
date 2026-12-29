using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using UndertaleModLib;
using UndertaleModLib.Models;

namespace YAPR_LIB.Utils
{
    internal static class TextureUtils
    {
        static readonly int TextureMinX = 42;
        //static readonly int TextureMinY = 1092;
        static readonly int TextureMaxX = 1024;
        static readonly int TextureMaxY = 2048;
        internal static UndertaleSprite CreateSprite(UndertaleData gmData, string spriteName, ref int srcX, ref int srcY, int targetW, int targetH, params Image[] images)
        {
            if (images is null || images.Length == 0)
                throw new Exception($"Cannot create sprite {spriteName} with no image!");
            var tex = default(UndertaleTexturePageItem);
            var spr = new UndertaleSprite();
            var maskEntry = default(UndertaleSprite.MaskEntry);

            foreach (var img in images)
            {
                if (TextureMaxX - srcX < img.Width)
                {
                    srcY += img.Height;
                    srcX = TextureMinX;
                }
                if (TextureMaxY - srcY < img.Height)
                    throw new Exception("Cannot add newer sprites! Texture page is full!");

                tex = new UndertaleTexturePageItem();
                tex.Name = gmData.Strings.MakeString($"PageItem {gmData.TexturePageItems.Count}", true);
                tex.BoundingWidth = (ushort)targetW;
                tex.BoundingHeight = (ushort)targetH;
                tex.SourceX = (ushort)(srcX + targetW / 2);
                tex.SourceY = (ushort)(srcY + targetH / 2);
                tex.SourceWidth = (ushort)img.Width;
                tex.SourceHeight = (ushort)img.Height;
                tex.TexturePage = gmData.EmbeddedTextures[0];
                tex.ReplaceTexture(img);
                tex.TargetWidth = (ushort)targetW;
                tex.TargetHeight = (ushort)targetH;

                gmData.TexturePageItems.Add(tex);
                spr.Textures.Add(new UndertaleSprite.TextureEntry()
                {
                    Texture = tex
                });

                srcX += tex.SourceWidth;
            }

            spr.Name = gmData.Strings.MakeString(spriteName, true);
            spr.Transparent = false;
            spr.Preload = false;
            spr.Smooth = false;
            spr.BBoxMode = 2;
            spr.MarginLeft = 0;
            spr.MarginRight = targetH - 1;
            spr.MarginBottom = targetH;
            spr.MarginTop = 0;
            spr.OriginX = (ushort)(targetW / 2);
            spr.OriginY = (ushort)(targetH / 2);
            spr.Width = (ushort)targetW;
            spr.Height = (ushort)targetH;
            spr.SepMasks = UndertaleSprite.SepMaskType.AxisAlignedRect;
            spr.IsSpecialType = true;
            spr.SVersion = 1;
            spr.GMS2PlaybackSpeed = 10;

            maskEntry = spr.NewMaskEntry();
            for (var i = 0; i < maskEntry.Data.Length; i++)
                maskEntry.Data[i] = 0xff;
            spr.CollisionMasks.Add(maskEntry);

            return spr;
        }

        internal static UndertaleSprite GetSprite(UndertaleData gmData, string spriteName, int targetW, int targetH, params Rectangle[] src)
        {
            if (src is null || src.Length == 0)
                throw new Exception($"Cannot get sprite {spriteName} with no source coordinates!");
            var tex = default(UndertaleTexturePageItem);
            var spr = new UndertaleSprite();
            var maskEntry = default(UndertaleSprite.MaskEntry);

            foreach (var s in src)
            {
                tex = new UndertaleTexturePageItem();
                tex.Name = gmData.Strings.MakeString($"PageItem {gmData.TexturePageItems.Count}", true);
                tex.BoundingWidth = (ushort)targetW;
                tex.BoundingHeight = (ushort)targetH;
                tex.SourceX = (ushort)s.X;
                tex.SourceY = (ushort)s.Y;
                tex.SourceWidth = (ushort)s.Width;
                tex.SourceHeight = (ushort)s.Height;
                tex.TexturePage = gmData.EmbeddedTextures[0];
                tex.TargetWidth = (ushort)targetW;
                tex.TargetHeight = (ushort)targetH;

                gmData.TexturePageItems.Add(tex);
                spr.Textures.Add(new UndertaleSprite.TextureEntry()
                {
                    Texture = tex
                });
            }

            spr.Name = gmData.Strings.MakeString(spriteName, true);
            spr.Transparent = false;
            spr.Preload = false;
            spr.Smooth = false;
            spr.BBoxMode = 2;
            spr.MarginLeft = 0;
            spr.MarginRight = targetH - 1;
            spr.MarginBottom = targetH;
            spr.MarginTop = 0;
            spr.OriginX = (ushort)(targetW / 2);
            spr.OriginY = (ushort)(targetH / 2);
            spr.Width = (ushort)targetW;
            spr.Height = (ushort)targetH;
            spr.SepMasks = UndertaleSprite.SepMaskType.AxisAlignedRect;
            spr.IsSpecialType = true;
            spr.SVersion = 1;
            spr.GMS2PlaybackSpeed = 10;

            maskEntry = spr.NewMaskEntry();
            for (var i = 0; i < maskEntry.Data.Length; i++)
                maskEntry.Data[i] = 0xff;
            spr.CollisionMasks.Add(maskEntry);

            return spr;
        }

        internal static void ReplaceTexture(this UndertaleTexturePageItem __instance, Image replaceImage, bool disposeImage = true)
        {
            Image finalImage = replaceImage.Clone(x => x.Resize(__instance.SourceWidth, __instance.SourceHeight, KnownResamplers.Lanczos3));

            // Apply the image to the TexturePage.
            lock (__instance.TexturePage.TextureData)
            {
                var texturePageImg = Image.Load(__instance.TexturePage.TextureData.TextureBlob);
                texturePageImg.Mutate(x => x.DrawImage(finalImage, new Point(__instance.SourceX, __instance.SourceY), 1.0f));
                using (var ms = new MemoryStream())
                {
                    texturePageImg.SaveAsPng(ms);
                    __instance.TexturePage.TextureData.TextureBlob = ms.ToArray();
                }
            }

            __instance.TargetWidth = (ushort)replaceImage.Width;
            __instance.TargetHeight = (ushort)replaceImage.Height;

            // Cleanup.
            finalImage.Dispose();
            if (disposeImage)
                replaceImage.Dispose();
        }
    }
}
