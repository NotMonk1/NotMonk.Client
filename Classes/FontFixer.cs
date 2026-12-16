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
using System.Reflection;
using UnityEngine;

namespace NotMonk_Client.Classes
{
    public static class FontFixer
    {
        // AssetBundle holding VCR OSD Mono as a dynamic font named "FixFont".
        private const string BundleResource = "NotMonk_Client.Assets.nmcfont";

        private static Font cached;

        public static Font LoadFont()
        {
            if (cached != null)
                return cached;

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(BundleResource))
            {
                if (stream != null)
                {
                    MemoryStream memory = new MemoryStream();
                    stream.CopyTo(memory);

                    AssetBundle bundle = AssetBundle.LoadFromMemory(memory.ToArray());
                    if (bundle != null)
                    {
                        cached = bundle.LoadAsset<Font>("FixFont");
                        bundle.Unload(false);
                    }
                }
            }

            if (cached == null)
            {
                Debug.LogError("[NotMonk] Could not load the bundled font, using the built-in one.");
                return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            cached.hideFlags = HideFlags.HideAndDontSave;
            return cached;
        }
    }
}