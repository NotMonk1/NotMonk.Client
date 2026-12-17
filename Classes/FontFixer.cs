/*
 * NotMonk Client - FontFixer.cs
 *
 * Copyright (C) 2026 NotMonk
 *
 * This program is free software, you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see:
 * https://www.gnu.org/licenses/
 *
 * GPL v3.0:
 * https://www.gnu.org/licenses/gpl-3.0.en.html
 *
 * SOCIALS:
 * Discord: @notmonk.idi0t
 * YouTube: @notmonk1
 * GitHub: @notmonk
 * TikTok: @notmonk_the_idiot
 */

using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace NotMonk_Client.Classes
{
    public static class FontFixer
    {
        private const string VcrResource = "NotMonk_Client.Assets.Fonts.VCR";
        private const string UtopiumResource = "NotMonk_Client.Assets.Fonts.Utopium";

        private static Font vcr;
        private static Font utopium;

        public static Font LoadFont()
        {
            if (vcr == null)
                vcr = LoadFromBundle(VcrResource);

            return vcr != null ? vcr : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public static Font LoadUtopium()
        {
            if (utopium == null)
                utopium = LoadFromBundle(UtopiumResource);

            return utopium != null ? utopium : LoadFont();
        }

        private static Font LoadFromBundle(string resource)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource))
            {
                if (stream == null)
                {
                    Debug.LogError("[NotMonk] Font resource not found: " + resource);
                    return null;
                }

                MemoryStream memory = new MemoryStream();
                stream.CopyTo(memory);

                AssetBundle bundle = AssetBundle.LoadFromMemory(memory.ToArray());
                if (bundle == null)
                {
                    Debug.LogError("[NotMonk] Could not load font bundle: " + resource);
                    return null;
                }

                Font font = bundle.LoadAllAssets<Font>().FirstOrDefault();
                bundle.Unload(false);

                if (font != null)
                    font.hideFlags = HideFlags.HideAndDontSave;
                else
                    Debug.LogError("[NotMonk] No font inside bundle: " + resource);

                return font;
            }
        }
    }
}