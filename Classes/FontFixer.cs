/*
 * NotMonk Client - FontLoader.cs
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

using UnityEngine;
using System.IO;
using Puppy.Notifications;

namespace NotMonk_Client.Classes
{
    public static class FontFixer
    {
        public static Font LoadFont(string path)
        {
            if (!File.Exists(path))
            {
                Debug.LogError($"Font not found at: {path}");
                NotifiLib.SendNotification("Failed to get font. Setting font to arial");
                return Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            
            if (bundle == null)
            {
                Debug.LogError("[NotMonk] Failed to load font AssetBundle.");
                return Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            
            Font font = bundle.LoadAsset<Font>("FixFont");
            
            if (font == null)
            {
                Debug.LogError("[NotMonk] Failed to load font.");
                bundle.Unload(false);
                return Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }
    }
}
