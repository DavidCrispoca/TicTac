using UnityEngine;

namespace ElServicio.Presentation
{
    public static class PixelSpriteFactory
    {
        public static Sprite CreateSolidSquare(int size, Color fill, Color border, float pixelsPerUnit = 32f)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isBorder = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                    pixels[y * size + x] = isBorder ? border : fill;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        public static Sprite CreateIsometricDiamond(int width, int height, Color fill, Color border, float pixelsPerUnit = 32f)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            float halfW = width * 0.5f;
            float halfH = height * 0.5f;
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) - halfW) / halfW;
                    float dy = Mathf.Abs((y + 0.5f) - halfH) / halfH;
                    float dist = dx + dy;
                    if (dist <= 1f)
                    {
                        pixels[y * width + x] = dist >= 0.9f ? border : fill;
                    }
                    else
                    {
                        pixels[y * width + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        public static Sprite CreateIsometricBox(int size, Color top, Color left, Color right, float pixelsPerUnit = 32f)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            float half = size * 0.5f;
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f - half) / half;
                    float ny = (y + 0.5f - half) / half;

                    if (ny >= 0f && Mathf.Abs(nx) + Mathf.Abs(ny - 0.5f) * 2f <= 0.98f)
                    {
                        pixels[y * size + x] = top;
                    }
                    else if (nx < 0f && ny < 0.5f && ny >= -0.95f && nx >= -0.95f && ny <= 0.5f + nx * 0.5f + 0.45f && ny >= -0.95f - nx * 0.5f)
                    {
                        pixels[y * size + x] = left;
                    }
                    else if (nx >= 0f && ny < 0.5f && ny >= -0.95f && nx <= 0.95f && ny <= 0.5f - nx * 0.5f + 0.45f && ny >= -0.95f + nx * 0.5f)
                    {
                        pixels[y * size + x] = right;
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.25f), pixelsPerUnit);
        }

        public static Sprite CreateVisionCone(int size, Color color, float pixelsPerUnit = 32f)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size;
                    float v = (y + 0.5f) / size - 0.5f;
                    if (Mathf.Abs(v) <= u * 0.42f)
                    {
                        float alpha = Mathf.Lerp(color.a, color.a * 0.25f, u);
                        pixels[y * size + x] = new Color(color.r, color.g, color.b, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0f, 0.5f), pixelsPerUnit);
        }
    }
}
