using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public static class HighResPixelArtFactory
    {
        public static Sprite CreateDetailedIsoFloorTile(ApartmentTier tier, bool alternate)
        {
            const int width = 64;
            const int height = 32;
            Texture2D tex = NewPointTexture(width, height);

            Color baseColor = tier switch
            {
                ApartmentTier.SharedRoomChapinero => alternate ? Hex("#524136") : Hex("#49392F"),
                ApartmentTier.StudioTeusaquillo => alternate ? Hex("#595A5E") : Hex("#505156"),
                ApartmentTier.LoftUsaquen => alternate ? Hex("#3A4049") : Hex("#343942"),
                ApartmentTier.PenthouseRosales => alternate ? Hex("#707680") : Hex("#656B75"),
                _ => Hex("#48484E")
            };

            Color grainColor = Scale(baseColor, 0.88f);
            Color highlightColor = Scale(baseColor, 1.12f);
            Color borderColor = new Color(0.08f, 0.08f, 0.11f, 0.55f);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) - width * 0.5f) / (width * 0.5f);
                    float dy = Mathf.Abs((y + 0.5f) - height * 0.5f) / (height * 0.5f);
                    float d = dx + dy;
                    if (d > 1f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    if (d > 0.945f)
                    {
                        tex.SetPixel(x, y, borderColor);
                        continue;
                    }

                    Color c = baseColor;
                    if (tier == ApartmentTier.SharedRoomChapinero || tier == ApartmentTier.StudioTeusaquillo)
                    {
                        // Modern wood plank grain running diagonally
                        int plank = ((x + y * 2) / 8) % 2;
                        int seam = (x + y * 2) % 8;
                        if (seam == 0)
                        {
                            c = Scale(baseColor, 0.78f);
                        }
                        else if (plank == 0 && ((x * 3 + y) % 11 == 0))
                        {
                            c = grainColor;
                        }
                        else if (y > height * 0.55f && seam == 1)
                        {
                            c = highlightColor;
                        }
                    }
                    else
                    {
                        // Polished concrete or dark marble subtle veining
                        int vein = (x * 5 - y * 3) % 29;
                        if (vein == 0 || vein == 1)
                        {
                            c = tier == ApartmentTier.PenthouseRosales ? highlightColor : grainColor;
                        }
                        else if ((x + y) % 13 == 0 && tier == ApartmentTier.PenthouseRosales)
                        {
                            c = Scale(baseColor, 1.07f);
                        }
                    }

                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 64f);
        }

        public static Sprite CreateIsoWallSegment(ApartmentTier tier, bool isRightWall, bool hasWindow)
        {
            const int width = 34;
            const int height = 106;
            Texture2D tex = NewPointTexture(width, height);

            Color wallBase = tier switch
            {
                ApartmentTier.SharedRoomChapinero => Hex("#6F6156"),
                ApartmentTier.StudioTeusaquillo => Hex("#6B727B"),
                ApartmentTier.LoftUsaquen => Hex("#3D4552"),
                ApartmentTier.PenthouseRosales => Hex("#8D939E"),
                _ => Hex("#585D66")
            };

            if (isRightWall)
            {
                wallBase = Scale(wallBase, 0.80f);
            }

            Color baseboard = Hex("#22242B");
            Color trimTop = Scale(wallBase, 1.18f);
            Color shadeLow = Scale(wallBase, 0.86f);
            Color plasterSpeck = Scale(wallBase, 0.94f);
            Color outline = Hex("#15161B");

            int wallHeight = 86;
            for (int x = 0; x < width; x++)
            {
                float t = x / (float)(width - 1);
                // Match isometric slope: bottom rises 16px across 32px width
                int yBottom = isRightWall
                    ? Mathf.RoundToInt((1f - t) * 16f)
                    : Mathf.RoundToInt(t * 16f);
                int yTop = yBottom + wallHeight;

                for (int y = 0; y < height; y++)
                {
                    if (y < yBottom || y > yTop)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    int localY = y - yBottom;
                    if (x == 0 || x == width - 1 || localY == 0 || localY == wallHeight)
                    {
                        tex.SetPixel(x, y, outline);
                    }
                    else if (localY >= wallHeight - 3)
                    {
                        tex.SetPixel(x, y, trimTop);
                    }
                    else if (localY <= 7)
                    {
                        tex.SetPixel(x, y, localY == 7 ? Scale(baseboard, 1.3f) : baseboard);
                    }
                    else if (localY < 16)
                    {
                        tex.SetPixel(x, y, shadeLow);
                    }
                    else
                    {
                        Color c = wallBase;
                        if (tier == ApartmentTier.SharedRoomChapinero && ((x + localY) % 12 == 0 || localY % 14 == 0))
                        {
                            c = plasterSpeck;
                        }
                        else if (tier == ApartmentTier.LoftUsaquen && localY % 8 == 0)
                        {
                            c = Scale(wallBase, 0.90f);
                        }

                        // Subtle recessed wall texture
                        if ((x * 7 + localY * 11) % 23 == 0)
                        {
                            c = Scale(c, 0.96f);
                        }

                        tex.SetPixel(x, y, c);
                    }
                }
            }

            if (hasWindow)
            {
                DrawNightWindowOverlay(tex, isRightWall, width);
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.08f), 64f);
        }

        private static void DrawNightWindowOverlay(Texture2D tex, bool isRightWall, int width)
        {
            Color frame = Hex("#1F232B");
            Color frameInner = Hex("#3A414F");
            Color skyTop = Hex("#0E1830");
            Color skyMid = Hex("#172747");
            Color cityDark = Hex("#0B111E");
            Color warmLight = Hex("#F5C76B");
            Color coolLight = Hex("#7BC8F6");
            Color glassGlare = new Color(0.75f, 0.88f, 1f, 0.30f);

            for (int x = 5; x < width - 5; x++)
            {
                float t = x / (float)(width - 1);
                int yBottom = isRightWall
                    ? Mathf.RoundToInt((1f - t) * 16f)
                    : Mathf.RoundToInt(t * 16f);

                for (int localY = 30; localY <= 72; localY++)
                {
                    int y = yBottom + localY;
                    bool isOuter = x == 5 || x == width - 6 || localY == 30 || localY == 72;
                    bool isMullion = x == width / 2 || localY == 51;
                    if (isOuter)
                    {
                        tex.SetPixel(x, y, frame);
                    }
                    else if (isMullion)
                    {
                        tex.SetPixel(x, y, frameInner);
                    }
                    else
                    {
                        float skyT = (localY - 30f) / 42f;
                        Color c = Color.Lerp(skyMid, skyTop, skyT);

                        // Distant Bogota skyline silhouette + tiny warm lights
                        int buildingHeight = 35 + ((x * 5) % 9);
                        if (localY < buildingHeight)
                        {
                            c = cityDark;
                            if ((x % 3 == 0) && (localY % 4 == 1) && ((x + localY) % 5 == 0))
                            {
                                c = (x % 2 == 0) ? warmLight : coolLight;
                            }
                        }
                        else if ((x + localY) % 15 == 0)
                        {
                            c = Color.Lerp(c, glassGlare, 0.5f);
                        }

                        tex.SetPixel(x, y, c);
                    }
                }
            }
        }

        public static Sprite CreateBunkBedSprite()
        {
            const int width = 128;
            const int height = 148;
            Texture2D tex = NewPointTexture(width, height);

            // Soft ground contact shadow
            FillIsoDiamond(tex, 64, 24, 52, 22, new Color(0f, 0f, 0f, 0.34f));

            Color metal = Hex("#242830");
            Color metalLit = Hex("#3F4654");
            Color frameDark = Hex("#16191F");
            Color mattressSide = Hex("#B9BEC9");
            Color sheetLower = Hex("#2D4A6B");
            Color sheetLowerLit = Hex("#3F638C");
            Color sheetUpper = Hex("#354C63");
            Color sheetUpperLit = Hex("#4B6885");
            Color pillow = Hex("#E8ECEF");
            Color pillowShade = Hex("#C6CDD8");

            // Four corner metal posts
            DrawRect(tex, 20, 22, 6, 112, metal, frameDark);
            DrawRect(tex, 21, 23, 2, 110, metalLit, metalLit);
            DrawRect(tex, 102, 22, 6, 112, metal, frameDark);
            DrawRect(tex, 60, 44, 6, 98, metal, frameDark);
            DrawRect(tex, 60, 8, 6, 96, metal, frameDark);

            // Lower bunk base & mattress
            DrawIsoBlock(tex, 64, 34, 42, 20, 14, mattressSide, Hex("#8E95A3"), Hex("#767D8A"));
            DrawIsoBlock(tex, 68, 42, 34, 16, 6, sheetLowerLit, sheetLower, Scale(sheetLower, 0.78f));
            // Lower pillow
            DrawIsoBlock(tex, 42, 48, 12, 7, 5, pillow, pillowShade, Scale(pillowShade, 0.85f));

            // Middle ladder rungs (front-right side)
            for (int r = 0; r < 5; r++)
            {
                int ry = 30 + r * 16;
                DrawRect(tex, 80, ry, 22, 4, metalLit, frameDark);
            }
            DrawRect(tex, 78, 22, 4, 86, metal, frameDark);
            DrawRect(tex, 100, 22, 4, 86, metal, frameDark);

            // Upper bunk base & mattress
            DrawIsoBlock(tex, 64, 86, 42, 20, 14, mattressSide, Hex("#8E95A3"), Hex("#767D8A"));
            DrawIsoBlock(tex, 68, 94, 34, 16, 6, sheetUpperLit, sheetUpper, Scale(sheetUpper, 0.78f));
            // Upper pillow
            DrawIsoBlock(tex, 42, 100, 12, 7, 5, pillow, pillowShade, Scale(pillowShade, 0.85f));

            // Upper safety guardrail
            DrawLine(tex, 24, 114, 62, 132, metalLit, 3);
            DrawLine(tex, 24, 104, 62, 122, metal, 2);
            DrawLine(tex, 24, 114, 64, 96, metalLit, 3);
            DrawLine(tex, 64, 96, 104, 114, metal, 3);

            // Headboard accents
            DrawRect(tex, 24, 112, 36, 4, metalLit, frameDark);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.14f), 64f);
        }

        public static Sprite CreateLaptopDeskSprite()
        {
            const int width = 116;
            const int height = 112;
            Texture2D tex = NewPointTexture(width, height);

            // Contact shadow
            FillIsoDiamond(tex, 58, 22, 46, 20, new Color(0f, 0f, 0f, 0.34f));

            Color woodTop = Hex("#5D4838");
            Color woodLeft = Hex("#463529");
            Color woodRight = Hex("#35281F");
            Color legMetal = Hex("#22252C");
            Color chairSeat = Hex("#272B35");
            Color chairBack = Hex("#1D2028");
            Color laptopBody = Hex("#323845");
            Color laptopKey = Hex("#181B22");
            Color screenGlow = Hex("#56D0FF");
            Color screenInner = Hex("#1B4362");

            // Desk legs
            DrawRect(tex, 20, 18, 5, 34, legMetal, Hex("#101216"));
            DrawRect(tex, 90, 18, 5, 34, legMetal, Hex("#101216"));
            DrawRect(tex, 54, 8, 5, 30, legMetal, Hex("#101216"));
            DrawRect(tex, 54, 34, 5, 28, legMetal, Hex("#101216"));

            // Desk surface
            DrawIsoBlock(tex, 58, 48, 42, 20, 7, woodTop, woodLeft, woodRight);

            // Modern notebook + pen on side
            DrawIsoBlock(tex, 78, 55, 8, 5, 2, Hex("#D9D4C8"), Hex("#B0AAA0"), Hex("#948E84"));

            // Laptop base & keyboard
            DrawIsoBlock(tex, 52, 56, 16, 8, 2, laptopBody, laptopKey, laptopKey);
            DrawLine(tex, 42, 57, 58, 53, laptopKey, 2);

            // Laptop open screen tilted upward with cyan glow
            for (int x = 38; x <= 60; x++)
            {
                float t = (x - 38f) / 22f;
                int baseY = 58 + Mathf.RoundToInt(t * 9f);
                for (int dy = 0; dy < 18; dy++)
                {
                    bool border = x == 38 || x == 60 || dy == 0 || dy == 17;
                    Color c = border
                        ? laptopBody
                        : (dy > 3 && dy < 14 && x > 41 && x < 57
                            ? ((dy % 3 == 0) ? screenGlow : screenInner)
                            : Hex("#27688C"));
                    tex.SetPixel(x, baseY + dy, c);
                }
            }

            // Soft glow halo on desk surface near screen
            FillIsoDiamond(tex, 53, 56, 20, 9, new Color(0.32f, 0.78f, 1f, 0.16f));

            // Compact desk chair positioned in front-left
            DrawRect(tex, 31, 12, 4, 18, legMetal, Hex("#101216"));
            DrawIsoBlock(tex, 33, 28, 12, 6, 4, chairSeat, chairBack, chairBack);
            DrawRect(tex, 20, 30, 8, 22, chairBack, Hex("#111318"));
            DrawRect(tex, 22, 32, 4, 18, chairSeat, chairSeat);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.16f), 64f);
        }

        public static Sprite CreateKitchenetteSprite()
        {
            const int width = 148;
            const int height = 132;
            Texture2D tex = NewPointTexture(width, height);

            FillIsoDiamond(tex, 74, 24, 62, 24, new Color(0f, 0f, 0f, 0.34f));

            Color counterTop = Hex("#C6CBD4");
            Color cabinetLeft = Hex("#2F3640");
            Color cabinetRight = Hex("#232830");
            Color fridgeTop = Hex("#8C96A6");
            Color fridgeLeft = Hex("#6C7685");
            Color fridgeRight = Hex("#525A66");
            Color sinkMetal = Hex("#8A94A3");
            Color stoveDark = Hex("#191C22");
            Color burnerRed = Hex("#D1543A");

            // Upper wall cabinet shelf
            DrawIsoBlock(tex, 88, 92, 28, 12, 18, Hex("#464F5C"), Hex("#343B46"), Hex("#282E37"));
            DrawLine(tex, 74, 82, 74, 96, Hex("#1D2129"), 2);

            // Base kitchen counter (left half: stove, right half: sink)
            DrawIsoBlock(tex, 74, 28, 46, 20, 34, counterTop, cabinetLeft, cabinetRight);
            // Cabinet door seams & handles
            DrawLine(tex, 54, 18, 54, 42, Hex("#1A1E24"), 2);
            DrawLine(tex, 74, 10, 74, 34, Hex("#1A1E24"), 2);
            DrawRect(tex, 62, 34, 3, 2, Hex("#A8B2C2"), Hex("#A8B2C2"));
            DrawRect(tex, 84, 26, 3, 2, Hex("#A8B2C2"), Hex("#A8B2C2"));

            // Two-burner stove & small coffee pot on counter
            FillIsoDiamond(tex, 60, 59, 14, 7, stoveDark);
            FillIsoDiamond(tex, 56, 61, 4, 2, burnerRed);
            FillIsoDiamond(tex, 64, 57, 4, 2, Hex("#444A54"));
            DrawRect(tex, 54, 62, 6, 9, Hex("#9BA4B3"), Hex("#2B3038")); // Moka/coffee pot

            // Stainless sink & faucet
            FillIsoDiamond(tex, 86, 48, 11, 5, sinkMetal);
            FillIsoDiamond(tex, 86, 48, 8, 3, Hex("#4C5461"));
            DrawLine(tex, 91, 50, 91, 61, Hex("#D0D7E2"), 2);
            DrawLine(tex, 88, 60, 91, 60, Hex("#D0D7E2"), 2);

            // Compact dark fridge on the right end
            DrawIsoBlock(tex, 110, 26, 20, 12, 68, fridgeTop, fridgeLeft, fridgeRight);
            DrawLine(tex, 96, 64, 112, 56, Hex("#2C323B"), 2); // Freezer divider
            DrawRect(tex, 102, 48, 2, 10, Hex("#DCE2ED"), Hex("#4E5563"));
            DrawRect(tex, 102, 69, 2, 7, Hex("#DCE2ED"), Hex("#4E5563"));

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.14f), 64f);
        }

        public static Sprite CreateYoungManDarkSprite(int walkFrame)
        {
            const int width = 48;
            const int height = 76;
            Texture2D tex = NewPointTexture(width, height);

            // Soft contact shadow under boots
            FillEllipse(tex, 24, 6, 13, 4, new Color(0f, 0f, 0f, 0.36f));

            Color outline = Hex("#0E1015");
            Color hair = Hex("#191A21");
            Color hairLit = Hex("#2F3240");
            Color skin = Hex("#D8AC8A");
            Color skinShade = Hex("#B78868");
            Color eye = Hex("#181A22");
            Color jacket = Hex("#1D212B");
            Color jacketLit = Hex("#303645");
            Color shirt = Hex("#3D434F");
            Color pants = Hex("#14171E");
            Color pantsLit = Hex("#242934");
            Color boot = Hex("#0F1116");
            Color bootLit = Hex("#2A2E38");

            int stride = walkFrame == 1 ? 3 : 0;

            // Boots & legs (tailored dark pants)
            DrawRect(tex, 17 - stride, 6, 6, 7, boot, outline);
            DrawRect(tex, 18 - stride, 8, 4, 2, bootLit, bootLit);
            DrawRect(tex, 25 + stride, 6, 6, 7, boot, outline);
            DrawRect(tex, 26 + stride, 8, 4, 2, bootLit, bootLit);

            DrawRect(tex, 18 - stride / 2, 12, 6, 19, pants, outline);
            DrawRect(tex, 19 - stride / 2, 13, 2, 17, pantsLit, pantsLit);
            DrawRect(tex, 24 + stride / 2, 12, 6, 19, pants, outline);

            // Belt / waist detail
            DrawRect(tex, 17, 29, 14, 3, Hex("#101116"), outline);
            DrawRect(tex, 23, 29, 2, 3, Hex("#7D8596"), Hex("#7D8596"));

            // Torso — dark modern jacket over graphite shirt
            DrawRect(tex, 14, 31, 20, 22, jacket, outline);
            DrawRect(tex, 15, 32, 4, 20, jacketLit, jacketLit);
            DrawRect(tex, 21, 32, 6, 20, shirt, shirt);
            DrawRect(tex, 20, 48, 8, 4, jacketLit, jacketLit); // Collar line

            // Arms with subtle walk swing
            DrawRect(tex, 10, 31 + stride, 5, 20, jacket, outline);
            DrawRect(tex, 11, 43 + stride, 2, 6, jacketLit, jacketLit);
            DrawRect(tex, 10, 28 + stride, 5, 4, skinShade, outline);

            DrawRect(tex, 33, 31 - stride, 5, 20, jacket, outline);
            DrawRect(tex, 33, 28 - stride, 5, 4, skin, outline);

            // Neck & young man's head
            DrawRect(tex, 21, 51, 6, 4, skinShade, outline);
            DrawRect(tex, 16, 54, 16, 15, skin, outline);
            DrawRect(tex, 17, 55, 3, 12, skinShade, skinShade);

            // Eyes & subtle brow
            DrawRect(tex, 20, 60, 2, 2, eye, eye);
            DrawRect(tex, 26, 60, 2, 2, eye, eye);
            DrawRect(tex, 19, 63, 4, 1, hair, hair);
            DrawRect(tex, 25, 63, 4, 1, hair, hair);

            // Short modern dark hair with top volume
            DrawRect(tex, 15, 65, 18, 7, hair, outline);
            DrawRect(tex, 16, 68, 10, 3, hairLit, hairLit);
            DrawRect(tex, 15, 60, 2, 6, hair, outline);
            DrawRect(tex, 31, 61, 2, 5, hair, outline);
            DrawRect(tex, 20, 65, 4, 2, hair, hair); // Slight fringe

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.08f), 56f);
        }

        public static Sprite CreateModernRugSprite()
        {
            const int width = 96;
            const int height = 48;
            Texture2D tex = NewPointTexture(width, height);
            FillIsoDiamond(tex, 48, 24, 46, 22, Hex("#2E3542"));
            FillIsoDiamond(tex, 48, 24, 41, 19, Hex("#3C4657"));
            FillIsoDiamond(tex, 48, 24, 30, 14, Hex("#2A303C"));
            FillIsoDiamond(tex, 48, 24, 14, 7, Hex("#525E73"));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 64f);
        }

        public static Sprite CreateIndoorPlantSprite()
        {
            const int width = 48;
            const int height = 80;
            Texture2D tex = NewPointTexture(width, height);
            FillEllipse(tex, 24, 10, 14, 5, new Color(0f, 0f, 0f, 0.30f));
            // Ceramic modern pot
            DrawRect(tex, 16, 10, 16, 18, Hex("#8E949E"), Hex("#20232A"));
            DrawRect(tex, 14, 25, 20, 5, Hex("#B4BAC4"), Hex("#20232A"));
            // Leaves
            FillEllipse(tex, 24, 48, 12, 16, Hex("#2E5E3E"));
            FillEllipse(tex, 15, 44, 9, 10, Hex("#3D7A51"));
            FillEllipse(tex, 33, 46, 9, 10, Hex("#3D7A51"));
            FillEllipse(tex, 24, 60, 8, 10, Hex("#4C9463"));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.12f), 64f);
        }

        public static Sprite CreateBogotaPosterSprite()
        {
            const int width = 48;
            const int height = 64;
            Texture2D tex = NewPointTexture(width, height);
            DrawRect(tex, 10, 14, 28, 38, Hex("#1A1C24"), Hex("#0D0E12"));
            DrawRect(tex, 13, 17, 22, 32, Hex("#17233B"), Hex("#2B3447"));
            // Distant mountain silhouette (Monserrate) + tiny yellow lights
            for (int x = 14; x < 34; x++)
            {
                int peak = 28 + Mathf.RoundToInt(Mathf.Sin((x - 14) * 0.25f) * 8f);
                for (int y = 18; y < peak; y++)
                {
                    tex.SetPixel(x, y, Hex("#0D121D"));
                }
            }
            tex.SetPixel(23, 35, Hex("#F5D376"));
            tex.SetPixel(24, 35, Hex("#F5D376"));
            for (int x = 15; x < 33; x += 3)
            {
                tex.SetPixel(x, 20 + (x % 4), Hex("#E8C468"));
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 64f);
        }

        public static Sprite CreateWarmLampSprite()
        {
            const int width = 36;
            const int height = 64;
            Texture2D tex = NewPointTexture(width, height);
            FillEllipse(tex, 18, 12, 10, 4, new Color(0f, 0f, 0f, 0.28f));
            DrawRect(tex, 15, 11, 6, 4, Hex("#2C3038"), Hex("#14161A"));
            DrawRect(tex, 17, 14, 2, 26, Hex("#525866"), Hex("#2C3038"));
            DrawRect(tex, 10, 38, 16, 12, Hex("#F2D28B"), Hex("#9B7A3B"));
            FillEllipse(tex, 18, 44, 15, 14, new Color(1f, 0.82f, 0.42f, 0.16f));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.16f), 64f);
        }

        public static Sprite CreateSafeBoxSprite()
        {
            const int width = 56;
            const int height = 64;
            Texture2D tex = NewPointTexture(width, height);
            FillIsoDiamond(tex, 28, 14, 22, 10, new Color(0f, 0f, 0f, 0.34f));
            DrawIsoBlock(tex, 28, 22, 18, 10, 26, Hex("#5A6270"), Hex("#3E444F"), Hex("#2D323B"));
            // Dial lock
            FillEllipse(tex, 20, 30, 4, 4, Hex("#C8CFD9"));
            FillEllipse(tex, 20, 30, 2, 2, Hex("#1A1E24"));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.18f), 64f);
        }

        public static Sprite CreateEventNpcSprite(Color coatColor, Color hairColor, bool isGuard)
        {
            const int width = 40;
            const int height = 60;
            Texture2D tex = NewPointTexture(width, height);
            FillEllipse(tex, 20, 5, 11, 3, new Color(0f, 0f, 0f, 0.34f));

            Color outline = Hex("#0D0F14");
            Color skin = Hex("#D6AE8E");
            Color pants = isGuard ? Hex("#141821") : Hex("#252933");

            DrawRect(tex, 15, 6, 5, 18, pants, outline);
            DrawRect(tex, 21, 6, 5, 18, pants, outline);
            DrawRect(tex, 12, 23, 16, 18, coatColor, outline);
            DrawRect(tex, 13, 24, 3, 16, Scale(coatColor, 1.18f), Scale(coatColor, 1.18f));
            if (isGuard)
            {
                DrawRect(tex, 14, 35, 4, 3, Hex("#E3B44C"), outline); // Badge
            }

            DrawRect(tex, 14, 41, 12, 12, skin, outline);
            DrawRect(tex, 17, 46, 2, 2, outline, outline);
            DrawRect(tex, 21, 46, 2, 2, outline, outline);
            DrawRect(tex, 13, 50, 14, 5, hairColor, outline);

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.10f), 50f);
        }

        public static Sprite CreateEventLootSprite()
        {
            const int width = 32;
            const int height = 32;
            Texture2D tex = NewPointTexture(width, height);
            FillEllipse(tex, 16, 16, 11, 11, new Color(0.98f, 0.82f, 0.32f, 0.25f));
            DrawIsoBlock(tex, 16, 12, 9, 5, 8, Hex("#FFE07A"), Hex("#D6A633"), Hex("#A87E1E"));
            tex.SetPixel(16, 22, Color.white);
            tex.SetPixel(15, 21, Color.white);
            tex.SetPixel(17, 21, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 42f);
        }

        public static Sprite CreateBackpackPropSprite()
        {
            const int width = 36;
            const int height = 40;
            Texture2D tex = NewPointTexture(width, height);
            FillEllipse(tex, 18, 8, 12, 4, new Color(0f, 0f, 0f, 0.35f));
            DrawRect(tex, 10, 8, 16, 22, Hex("#2C6E49"), Hex("#0E2619"));
            DrawRect(tex, 12, 12, 12, 8, Hex("#3A875B"), Hex("#163D27"));
            DrawRect(tex, 14, 29, 8, 5, Hex("#1C472F"), Hex("#0E2619"));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.2f), 44f);
        }

        private static Texture2D NewPointTexture(int width, int height)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            Color[] clear = new Color[width * height];
            tex.SetPixels(clear);
            return tex;
        }

        private static void DrawRect(Texture2D tex, int x0, int y0, int w, int h, Color fill, Color border)
        {
            for (int y = y0; y < y0 + h; y++)
            {
                for (int x = x0; x < x0 + w; x++)
                {
                    if (x < 0 || y < 0 || x >= tex.width || y >= tex.height)
                    {
                        continue;
                    }

                    bool isEdge = x == x0 || y == y0 || x == x0 + w - 1 || y == y0 + h - 1;
                    tex.SetPixel(x, y, isEdge ? border : fill);
                }
            }
        }

        private static void FillEllipse(Texture2D tex, int cx, int cy, int rx, int ry, Color color)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
            {
                for (int x = cx - rx; x <= cx + rx; x++)
                {
                    if (x < 0 || y < 0 || x >= tex.width || y >= tex.height)
                    {
                        continue;
                    }

                    float nx = (x - cx) / (float)Mathf.Max(1, rx);
                    float ny = (y - cy) / (float)Mathf.Max(1, ry);
                    if (nx * nx + ny * ny <= 1f)
                    {
                        Color existing = tex.GetPixel(x, y);
                        tex.SetPixel(x, y, Color.Lerp(existing, color, color.a));
                    }
                }
            }
        }

        private static void FillIsoDiamond(Texture2D tex, int cx, int cy, int halfW, int halfH, Color color)
        {
            for (int y = cy - halfH; y <= cy + halfH; y++)
            {
                for (int x = cx - halfW; x <= cx + halfW; x++)
                {
                    if (x < 0 || y < 0 || x >= tex.width || y >= tex.height)
                    {
                        continue;
                    }

                    float d = Mathf.Abs(x - cx) / (float)Mathf.Max(1, halfW) +
                              Mathf.Abs(y - cy) / (float)Mathf.Max(1, halfH);
                    if (d <= 1f)
                    {
                        Color existing = tex.GetPixel(x, y);
                        tex.SetPixel(x, y, Color.Lerp(existing, color, color.a));
                    }
                }
            }
        }

        private static void DrawIsoBlock(Texture2D tex, int cx, int baseY, int halfW, int halfH, int extrudeH, Color top, Color left, Color right)
        {
            // Left and right extruded faces
            for (int x = cx - halfW; x <= cx + halfW; x++)
            {
                float nx = (x - cx) / (float)Mathf.Max(1, halfW);
                int bottomOffset = Mathf.RoundToInt(Mathf.Abs(nx) * halfH);
                int yStart = baseY - halfH + bottomOffset;
                int yEnd = yStart + extrudeH;

                Color faceColor = x <= cx ? left : right;
                for (int y = yStart; y <= yEnd; y++)
                {
                    if (x < 0 || y < 0 || x >= tex.width || y >= tex.height)
                    {
                        continue;
                    }

                    bool isEdge = y == yStart || x == cx - halfW || x == cx + halfW || x == cx;
                    tex.SetPixel(x, y, isEdge ? Scale(faceColor, 0.72f) : faceColor);
                }
            }

            // Top diamond face
            int topCy = baseY + extrudeH;
            for (int y = topCy - halfH; y <= topCy + halfH; y++)
            {
                for (int x = cx - halfW; x <= cx + halfW; x++)
                {
                    if (x < 0 || y < 0 || x >= tex.width || y >= tex.height)
                    {
                        continue;
                    }

                    float d = Mathf.Abs(x - cx) / (float)Mathf.Max(1, halfW) +
                              Mathf.Abs(y - topCy) / (float)Mathf.Max(1, halfH);
                    if (d <= 1f)
                    {
                        tex.SetPixel(x, y, d > 0.90f ? Scale(top, 0.80f) : top);
                    }
                }
            }
        }

        private static void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, Color color, int thickness)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            if (steps == 0)
            {
                return;
            }

            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                int px = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                int py = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                for (int dy = 0; dy < thickness; dy++)
                {
                    for (int dx = 0; dx < thickness; dx++)
                    {
                        int tx = px + dx;
                        int ty = py + dy;
                        if (tx >= 0 && ty >= 0 && tx < tex.width && ty < tex.height)
                        {
                            tex.SetPixel(tx, ty, color);
                        }
                    }
                }
            }
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;
        }

        private static Color Scale(Color c, float factor)
        {
            return new Color(
                Mathf.Clamp01(c.r * factor),
                Mathf.Clamp01(c.g * factor),
                Mathf.Clamp01(c.b * factor),
                c.a);
        }
    }
}
