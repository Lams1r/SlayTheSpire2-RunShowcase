using System;
using System.IO;
using UnityEngine;

namespace STS2_RunShowcase.Utils
{
    public static class ImageUtils
    {
        public static Texture2D LoadTextureFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Plugin.Log.LogError($"Image file not found: {filePath}");
                    return null;
                }

                byte[] fileData = File.ReadAllBytes(filePath);
                Texture2D texture = new Texture2D(2, 2);

                if (texture.LoadImage(fileData))
                {
                    return texture;
                }
                else
                {
                    Plugin.Log.LogError($"Failed to load image: {filePath}");
                    UnityEngine.Object.Destroy(texture);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Error loading image: {ex.Message}");
                return null;
            }
        }

        public static Sprite TextureToSprite(Texture2D texture)
        {
            if (texture == null) return null;

            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));
        }

        public static Texture2D ResizeTexture(Texture2D source, int targetWidth, int targetHeight)
        {
            if (source == null) return null;

            RenderTexture rt = RenderTexture.GetTemporary(targetWidth, targetHeight);
            RenderTexture.active = rt;

            Graphics.Blit(source, rt);

            Texture2D result = new Texture2D(targetWidth, targetHeight);
            result.ReadPixels(new Rect(0, 0, targetWidth, targetHeight), 0, 0);
            result.Apply();

            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);

            return result;
        }

        public static Texture2D CropTexture(Texture2D source, Rect cropRect)
        {
            if (source == null) return null;

            int x = Mathf.Clamp((int)cropRect.x, 0, source.width);
            int y = Mathf.Clamp((int)cropRect.y, 0, source.height);
            int width = Mathf.Clamp((int)cropRect.width, 0, source.width - x);
            int height = Mathf.Clamp((int)cropRect.height, 0, source.height - y);

            Color[] pixels = source.GetPixels(x, y, width, height);
            Texture2D result = new Texture2D(width, height);
            result.SetPixels(pixels);
            result.Apply();

            return result;
        }

        public static void SaveTextureAsPNG(Texture2D texture, string filePath)
        {
            try
            {
                byte[] bytes = texture.EncodeToPNG();
                string directory = Path.GetDirectoryName(filePath);

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllBytes(filePath, bytes);
                Plugin.Log.LogInfo($"Image saved to: {filePath}");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to save image: {ex.Message}");
            }
        }

        public static Texture2D CombineTextures(Texture2D background, Texture2D overlay, Vector2 position)
        {
            if (background == null || overlay == null) return null;

            int bgWidth = background.width;
            int bgHeight = background.height;

            Texture2D result = new Texture2D(bgWidth, bgHeight);

            // 复制背景
            Color[] bgPixels = background.GetPixels();
            result.SetPixels(bgPixels);

            // 覆盖前景
            int startX = (int)position.x;
            int startY = (int)position.y;

            for (int x = 0; x < overlay.width; x++)
            {
                for (int y = 0; y < overlay.height; y++)
                {
                    int targetX = startX + x;
                    int targetY = startY + y;

                    if (targetX >= 0 && targetX < bgWidth && targetY >= 0 && targetY < bgHeight)
                    {
                        Color overlayColor = overlay.GetPixel(x, y);
                        Color bgColor = result.GetPixel(targetX, targetY);

                        // Alpha混合
                        Color blendedColor = Color.Lerp(bgColor, overlayColor, overlayColor.a);
                        result.SetPixel(targetX, targetY, blendedColor);
                    }
                }
            }

            result.Apply();
            return result;
        }

        public static Texture2D AddBorder(Texture2D source, int borderWidth, Color borderColor)
        {
            if (source == null) return null;

            int newWidth = source.width + borderWidth * 2;
            int newHeight = source.height + borderWidth * 2;

            Texture2D result = new Texture2D(newWidth, newHeight);

            // 填充边框颜色
            Color[] borderPixels = new Color[newWidth * newHeight];
            for (int i = 0; i < borderPixels.Length; i++)
            {
                borderPixels[i] = borderColor;
            }
            result.SetPixels(borderPixels);

            // 复制原图
            for (int x = 0; x < source.width; x++)
            {
                for (int y = 0; y < source.height; y++)
                {
                    result.SetPixel(x + borderWidth, y + borderWidth, source.GetPixel(x, y));
                }
            }

            result.Apply();
            return result;
        }
    }
}
