/*
 * NotMonk Client - Settings.cs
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

using System;
using System.Collections.Generic;
using NotMonk_Client.Classes;
using UnityEngine;
using System.IO;
using BepInEx;

namespace NotMonk_Client.Menu;

public enum GradientAnimationMode
{
    Scroll,
    Pulse,
}

public class Settings
{
    /*
     * These are the settings for the menu.
     *
     * To change the colors, you need to modify the ExtGradient variables.
     * Here are some examples on how to use ExtGradient:
     *
     * Solid Color:
     *  new ExtGradient { colors = ExtGradient.GetSolidGradient(Color.black) }
     *
     * Simple Gradient:
     *  new ExtGradient { colors = ExtGradient.GetSimpleGradient(Color.black, Color.white) }
     *
     * Rainbow Color:
     *   new ExtGradient { rainbow = true }
     *
     * Epileptic Color (random color every frame):
     *   new ExtGradient { epileptic = true }
     *
     * Self Color:
     *   new ExtGradient { copyRigColor = true }
     *
     * To change the font, you may use the following code:
     *   Font.CreateDynamicFontFromOSFont("Comic Sans MS", 24)
     */

    [SavedSetting] public static bool dropMenu    = false;
    [SavedSetting] public static bool animateMenu = true;
    [SavedSetting] public static bool legacyAnimateMenu = false;

    public static bool MenuAnimationsEnabled => animateMenu || legacyAnimateMenu;

    [SavedSetting] public static float menuAnimationSpeed = 14f;

    [SavedSetting] public static GradientAnimationMode gradientAnimationMode =
            GradientAnimationMode.Scroll;

    public static ExtGradient backgroundColor;


    public static readonly ExtGradient[] buttonColors =
    {
            new(),
            new(),
    };

    public static ExtGradient outlineColor;

    public static readonly Color[] textColors =
    {
            Color.white,
            Color.white,
    };

    public static readonly MenuTheme[] themes =
    {
            new()
            {
                    name = "Purple",

                    backgroundPrimary   = new Color32(23, 16, 46, 255),
                    //backgroundSecondary = new Color32(38, 25, 73, 255),

                    disabledButtonPrimary   = new Color32(17, 13, 32, 255),
                    //disabledButtonSecondary = new Color32(31, 23, 54, 255),

                    enabledButtonPrimary   = new Color32(95,  75,  216, 255),
                    //enabledButtonSecondary = new Color32(139, 109, 255, 255),

                    outline = new Color32(9, 7, 18, 255),
            },

            new()
            {
                    name = "Blue",

                    backgroundPrimary   = new Color32(10, 24, 44, 255),
                    //backgroundSecondary = new Color32(17, 47, 78, 255),

                    disabledButtonPrimary   = new Color32(10, 19, 31, 255),
                    //disabledButtonSecondary = new Color32(16, 34, 55, 255),

                    enabledButtonPrimary   = new Color32(32, 105, 196, 255),
                    //enabledButtonSecondary = new Color32(74, 158, 255, 255),

                    outline = new Color32(5, 12, 22, 255),
            },

            new()
            {
                    name = "Red",

                    backgroundPrimary   = new Color32(42, 12, 17, 255),
                    //backgroundSecondary = new Color32(73, 19, 28, 255),

                    disabledButtonPrimary   = new Color32(28, 12, 15, 255),
                    //disabledButtonSecondary = new Color32(49, 19, 24, 255),

                    enabledButtonPrimary   = new Color32(184, 46, 65,  255),
                    //enabledButtonSecondary = new Color32(245, 85, 105, 255),

                    outline = new Color32(20, 5, 8, 255),
            },

            new()
            {
                    name = "Mint",

                    backgroundPrimary   = new Color32(9,  36, 33, 255),
                    //backgroundSecondary = new Color32(14, 61, 54, 255),

                    disabledButtonPrimary   = new Color32(8,  27, 25, 255),
                    //disabledButtonSecondary = new Color32(13, 45, 41, 255),

                    enabledButtonPrimary   = new Color32(31, 171, 140, 255),
                    //enabledButtonSecondary = new Color32(83, 226, 192, 255),

                    outline = new Color32(4, 18, 16, 255),
            },

            new()
            {
                    name = "Monochrome",

                    backgroundPrimary   = new Color32(18, 18, 18, 255),
                    //backgroundSecondary = new Color32(35, 35, 35, 255),

                    disabledButtonPrimary   = new Color32(24, 24, 24, 255),
                    //disabledButtonSecondary = new Color32(45, 45, 45, 255),

                    enabledButtonPrimary   = new Color32(100, 100, 100, 255),
                    //enabledButtonSecondary = new Color32(160, 160, 160, 255),

                    outline = new Color32(5, 5, 5, 255),
            },

			new()
            {
		            name = "Orange",

		            backgroundPrimary   = new Color32(43, 22, 8, 255),
                    //backgroundSecondary = new Color32(74, 38, 14, 255),

                    disabledButtonPrimary   = new Color32(29, 16, 7, 255),
                    //disabledButtonSecondary = new Color32(50, 27, 11, 255),

                    enabledButtonPrimary   = new Color32(214, 106, 33, 255),
                    //enabledButtonSecondary = new Color32(255, 149, 74, 255),

                    outline = new Color32(20, 10, 4, 255),
            },

            new()
            {
		            name = "Gold",

		            backgroundPrimary   = new Color32(41, 33, 8, 255),
                    //backgroundSecondary = new Color32(70, 57, 13, 255),

                    disabledButtonPrimary   = new Color32(28, 23, 7, 255),
                    //disabledButtonSecondary = new Color32(48, 39, 11, 255),

                    enabledButtonPrimary   = new Color32(196, 156, 32, 255),
                    //enabledButtonSecondary = new Color32(255, 209, 74, 255),

                    outline = new Color32(19, 15, 4, 255),
            },

            new()
            {
		            name = "Teal",

		            backgroundPrimary   = new Color32(8, 33, 39, 255),
                    //backgroundSecondary = new Color32(14, 57, 66, 255),

                    disabledButtonPrimary   = new Color32(7, 23, 27, 255),
                    //disabledButtonSecondary = new Color32(11, 40, 46, 255),

                    enabledButtonPrimary   = new Color32(32, 158, 184, 255),
                    //enabledButtonSecondary = new Color32(74, 213, 245, 255),

                    outline = new Color32(4, 17, 20, 255),
            },

            new()
            {
		            name = "Magenta",

		            backgroundPrimary   = new Color32(41, 10, 38, 255),
                    //backgroundSecondary = new Color32(70, 17, 65, 255),

                    disabledButtonPrimary   = new Color32(28, 8, 26, 255),
                    //disabledButtonSecondary = new Color32(48, 13, 45, 255),

                    enabledButtonPrimary   = new Color32(196, 42, 178, 255),
                    //enabledButtonSecondary = new Color32(255, 82, 230, 255),

                    outline = new Color32(19, 4, 18, 255),
            },

            new()
            {
		            name = "Indigo",

		            backgroundPrimary   = new Color32(17, 14, 46, 255),
                    //backgroundSecondary = new Color32(29, 23, 78, 255),

                    disabledButtonPrimary   = new Color32(12, 10, 32, 255),
                    //disabledButtonSecondary = new Color32(21, 17, 54, 255),

                    enabledButtonPrimary   = new Color32(75, 65, 216, 255),
                    //enabledButtonSecondary = new Color32(115, 102, 255, 255),

                    outline = new Color32(7, 6, 18, 255),
            },

            new()
            {
		            name = "Lime",

		            backgroundPrimary   = new Color32(24, 39, 8, 255),
                    //backgroundSecondary = new Color32(41, 67, 13, 255),

                    disabledButtonPrimary   = new Color32(17, 27, 7, 255),
                    //disabledButtonSecondary = new Color32(29, 47, 11, 255),

                    enabledButtonPrimary   = new Color32(120, 184, 32, 255),
                    //enabledButtonSecondary = new Color32(168, 245, 74, 255),

                    outline = new Color32(11, 19, 4, 255),
            },

            new()
            {
		            name = "Rose",

		            backgroundPrimary   = new Color32(43, 12, 24, 255),
                    //backgroundSecondary = new Color32(74, 19, 40, 255),

                    disabledButtonPrimary   = new Color32(29, 12, 20, 255),
                    //disabledButtonSecondary = new Color32(50, 19, 34, 255),

                    enabledButtonPrimary   = new Color32(214, 46, 105, 255),
                    //enabledButtonSecondary = new Color32(255, 91, 146, 255),

                    outline = new Color32(20, 5, 12, 255),
            },

            new()
            {
		            name = "Slate",

		            backgroundPrimary   = new Color32(19, 24, 30, 255),
                    //backgroundSecondary = new Color32(33, 42, 52, 255),

                    disabledButtonPrimary   = new Color32(15, 19, 24, 255),
                    //disabledButtonSecondary = new Color32(26, 33, 41, 255),

                    enabledButtonPrimary   = new Color32(85, 110, 140, 255),
                    //enabledButtonSecondary = new Color32(130, 160, 196, 255),

                    outline = new Color32(8, 11, 14, 255),
            },

            new()
            {
		            name = "Brown",

		            backgroundPrimary   = new Color32(35, 24, 16, 255),
                    //backgroundSecondary = new Color32(60, 41, 27, 255),

                    disabledButtonPrimary   = new Color32(24, 16, 11, 255),
                    //disabledButtonSecondary = new Color32(41, 28, 19, 255),

                    enabledButtonPrimary   = new Color32(155, 105, 65, 255),
                    //enabledButtonSecondary = new Color32(206, 148, 100, 255),

                    outline = new Color32(16, 10, 6, 255),
            },

			new()
            {
		            name = "Cyan",

		            backgroundPrimary   = new Color32(8, 38, 43, 255),
                    //backgroundSecondary = new Color32(14, 64, 73, 255),

                    disabledButtonPrimary   = new Color32(7, 26, 29, 255),
                    //disabledButtonSecondary = new Color32(12, 44, 49, 255),

                    enabledButtonPrimary   = new Color32(32, 175, 196, 255),
                    //enabledButtonSecondary = new Color32(74, 230, 255, 255),

                    outline = new Color32(4, 19, 21, 255),
            },

            new()
            {
		            name = "Yellow",

		            backgroundPrimary   = new Color32(43, 40, 8, 255),
                    //backgroundSecondary = new Color32(74, 68, 14, 255),

                    disabledButtonPrimary   = new Color32(29, 27, 7, 255),
                    //disabledButtonSecondary = new Color32(50, 46, 12, 255),

                    enabledButtonPrimary   = new Color32(214, 196, 33, 255),
                    //enabledButtonSecondary = new Color32(255, 240, 74, 255),

                    outline = new Color32(20, 18, 4, 255),
            },

            new()
            {
		            name = "Violet",

		            backgroundPrimary   = new Color32(32, 12, 46, 255),
                    //backgroundSecondary = new Color32(55, 19, 78, 255),

                    disabledButtonPrimary   = new Color32(22, 9, 32, 255),
                    //disabledButtonSecondary = new Color32(38, 15, 54, 255),

                    enabledButtonPrimary   = new Color32(158, 46, 216, 255),
                    //enabledButtonSecondary = new Color32(197, 91, 255, 255),

                    outline = new Color32(14, 5, 20, 255),
            },

            new()
            {
		            name = "Maroon",

		            backgroundPrimary   = new Color32(35, 10, 15, 255),
                    //backgroundSecondary = new Color32(60, 17, 24, 255),

                    disabledButtonPrimary   = new Color32(24, 8, 11, 255),
                    //disabledButtonSecondary = new Color32(41, 14, 19, 255),

                    enabledButtonPrimary   = new Color32(140, 32, 44, 255),
                    //enabledButtonSecondary = new Color32(190, 60, 74, 255),

                    outline = new Color32(16, 4, 7, 255),
            },

            new()
            {
		            name = "Forest",

		            backgroundPrimary   = new Color32(13, 33, 12, 255),
                    //backgroundSecondary = new Color32(22, 57, 20, 255),

                    disabledButtonPrimary   = new Color32(10, 23, 9, 255),
                    //disabledButtonSecondary = new Color32(17, 39, 15, 255),

                    enabledButtonPrimary   = new Color32(56, 158, 48, 255),
                    //enabledButtonSecondary = new Color32(101, 213, 90, 255),

                    outline = new Color32(6, 17, 5, 255),
            },

            new()
            {
		            name = "Navy",

		            backgroundPrimary   = new Color32(8, 14, 35, 255),
                    //backgroundSecondary = new Color32(14, 24, 60, 255),

                    disabledButtonPrimary   = new Color32(7, 10, 24, 255),
                    //disabledButtonSecondary = new Color32(12, 18, 41, 255),

                    enabledButtonPrimary   = new Color32(38, 68, 184, 255),
                    //enabledButtonSecondary = new Color32(80, 112, 245, 255),

                    outline = new Color32(4, 7, 16, 255),
            },

            new()
            {
		            name = "Coral",

		            backgroundPrimary   = new Color32(43, 20, 14, 255),
                    //backgroundSecondary = new Color32(74, 34, 24, 255),

                    disabledButtonPrimary   = new Color32(29, 14, 10, 255),
                    //disabledButtonSecondary = new Color32(50, 24, 17, 255),

                    enabledButtonPrimary   = new Color32(214, 90, 66, 255),
                    //enabledButtonSecondary = new Color32(255, 130, 104, 255),

                    outline = new Color32(20, 9, 6, 255),
            },

            new()
            {
		            name = "Steel",

		            backgroundPrimary   = new Color32(15, 21, 27, 255),
                    //backgroundSecondary = new Color32(26, 37, 47, 255),

                    disabledButtonPrimary   = new Color32(12, 16, 21, 255),
                    //disabledButtonSecondary = new Color32(21, 29, 37, 255),

                    enabledButtonPrimary   = new Color32(64, 130, 158, 255),
                    //enabledButtonSecondary = new Color32(105, 178, 206, 255),

                    outline = new Color32(6, 9, 12, 255),
            },
            new()
            {
                    name = "34 Green",
                    backgroundPrimary   = new Color32(170, 229, 164, 255),

                    disabledButtonPrimary   = new Color32(140, 191, 136, 255),

                    enabledButtonPrimary   = new Color32(111, 168, 106, 255),

                    outline = new Color32(81, 117, 77, 255),
			},
            new()
            {
                    name = "PHub",
                    backgroundPrimary   = new Color32(27,27,27, 255),

                    disabledButtonPrimary   = new Color32(41,41,41, 255),

                    enabledButtonPrimary   = new Color32(255, 140, 26, 255),

                    outline = new Color32(255, 163, 26, 255),
			},
            new()
            {
                    name = "Sunset",

                    backgroundPrimary   = new Color32(40, 18, 30, 255),

                    disabledButtonPrimary   = new Color32(27, 13, 21, 255),

                    enabledButtonPrimary   = new Color32(225, 95, 80, 255),

                    outline = new Color32(18, 7, 12, 255),
            },
            new()
            {
                    name = "Ocean",

                    backgroundPrimary   = new Color32(7, 25, 40, 255),

                    disabledButtonPrimary   = new Color32(6, 18, 30, 255),

                    enabledButtonPrimary   = new Color32(30, 130, 190, 255),

                    outline = new Color32(3, 11, 18, 255),
            },
            new()
            {
                    name = "Cherry",

                    backgroundPrimary   = new Color32(42, 10, 20, 255),

                    disabledButtonPrimary   = new Color32(28, 8, 15, 255),

                    enabledButtonPrimary   = new Color32(210, 40, 75, 255),

                    outline = new Color32(18, 4, 9, 255),
            },
            new()
            {
                    name = "Midnight",

                    backgroundPrimary   = new Color32(10, 12, 26, 255),

                    disabledButtonPrimary   = new Color32(14, 16, 30, 255),

                    enabledButtonPrimary   = new Color32(72, 82, 190, 255),

                    outline = new Color32(4, 5, 12, 255),
            },
            new()
            {
                    name = "Sand",

                    backgroundPrimary   = new Color32(42, 36, 24, 255),

                    disabledButtonPrimary   = new Color32(30, 26, 17, 255),

                    enabledButtonPrimary   = new Color32(198, 168, 102, 255),

                    outline = new Color32(18, 14, 8, 255),
            },
            new()
            {
                    name = "Neon",

                    backgroundPrimary   = new Color32(8, 10, 10, 255),

                    disabledButtonPrimary   = new Color32(20, 24, 22, 255),

                    enabledButtonPrimary   = new Color32(46, 230, 110, 255),

                    outline = new Color32(18, 120, 55, 255),
            },
            new()
            {
                    name = "Bubblegum",

                    backgroundPrimary   = new Color32(44, 18, 36, 255),

                    disabledButtonPrimary   = new Color32(30, 13, 25, 255),

                    enabledButtonPrimary   = new Color32(235, 100, 175, 255),

                    outline = new Color32(18, 6, 14, 255),
            },
            new()
            {
                    name = "Copper",

                    backgroundPrimary   = new Color32(38, 24, 16, 255),

                    disabledButtonPrimary   = new Color32(26, 16, 10, 255),

                    enabledButtonPrimary   = new Color32(190, 110, 55, 255),

                    outline = new Color32(16, 9, 5, 255),
            },
            new()
            {
                    name = "Toxic",

                    backgroundPrimary   = new Color32(18, 30, 10, 255),

                    disabledButtonPrimary   = new Color32(14, 24, 8, 255),

                    enabledButtonPrimary   = new Color32(150, 215, 45, 255),

                    outline = new Color32(8, 14, 4, 255),
            },
            new()
            {
                    name = "Galaxy",

                    backgroundPrimary   = new Color32(16, 12, 34, 255),

                    disabledButtonPrimary   = new Color32(12, 9, 26, 255),

                    enabledButtonPrimary   = new Color32(112, 72, 220, 255),

                    outline = new Color32(6, 4, 16, 255),
            },
            new()
            {
                    name = "Paper",
                    backgroundPrimary       = new Color32(244, 241, 232, 255),
                    backgroundSecondary     = new Color32(228, 222, 204, 255),
                    disabledButtonPrimary   = new Color32(255, 255, 255, 255),
                    disabledButtonSecondary = new Color32(237, 232, 218, 255),
                    enabledButtonPrimary    = new Color32(43, 43, 43, 255),
                    enabledButtonSecondary  = new Color32(74, 74, 74, 255),
                    disabledText            = new Color32(26, 26, 26, 255),
                    enabledText             = new Color32(255, 255, 255, 255),
                    outline                 = new Color32(43, 43, 43, 255),
            },

            new()
            {
                    name = "Terminal",
                    backgroundPrimary       = new Color32(0, 0, 0, 255),
                    backgroundSecondary     = new Color32(0, 26, 0, 255),
                    disabledButtonPrimary   = new Color32(5, 15, 5, 255),
                    disabledButtonSecondary = new Color32(10, 31, 10, 255),
                    enabledButtonPrimary    = new Color32(0, 255, 65, 255),
                    enabledButtonSecondary  = new Color32(0, 184, 46, 255),
                    disabledText            = new Color32(0, 255, 65, 255),
                    enabledText             = new Color32(0, 0, 0, 255),
                    outline                 = new Color32(0, 255, 65, 255),
            },

            new()
            {
                    name = "Synthwave",
                    backgroundPrimary       = new Color32(45, 11, 89, 255),
                    backgroundSecondary     = new Color32(255, 46, 136, 255),
                    disabledButtonPrimary   = new Color32(26, 6, 53, 255),
                    disabledButtonSecondary = new Color32(61, 15, 107, 255),
                    enabledButtonPrimary    = new Color32(255, 110, 199, 255),
                    enabledButtonSecondary  = new Color32(0, 229, 255, 255),
                    disabledText            = new Color32(255, 255, 255, 255),
                    enabledText             = new Color32(26, 6, 53, 255),
                    outline                 = new Color32(0, 229, 255, 255),
            },

            new()
            {
                    name = "Gameboy",
                    backgroundPrimary       = new Color32(155, 188, 15, 255),
                    backgroundSecondary     = new Color32(139, 172, 15, 255),
                    disabledButtonPrimary   = new Color32(139, 172, 15, 255),
                    disabledButtonSecondary = new Color32(122, 154, 15, 255),
                    enabledButtonPrimary    = new Color32(15, 56, 15, 255),
                    enabledButtonSecondary  = new Color32(48, 98, 48, 255),
                    disabledText            = new Color32(15, 56, 15, 255),
                    enabledText             = new Color32(155, 188, 15, 255),
                    outline                 = new Color32(15, 56, 15, 255),
            },

            new()
            {
                    name = "Bubblegum",
                    backgroundPrimary       = new Color32(255, 179, 217, 255),
                    backgroundSecondary     = new Color32(179, 229, 255, 255),
                    disabledButtonPrimary   = new Color32(255, 240, 248, 255),
                    disabledButtonSecondary = new Color32(255, 214, 236, 255),
                    enabledButtonPrimary    = new Color32(255, 79, 163, 255),
                    enabledButtonSecondary  = new Color32(110, 198, 255, 255),
                    disabledText            = new Color32(90, 26, 69, 255),
                    enabledText             = new Color32(255, 255, 255, 255),
                    outline                 = new Color32(255, 255, 255, 255),
            },

            new()
            {
                    name = "Hazard",
                    backgroundPrimary       = new Color32(255, 208, 0, 255),
                    backgroundSecondary     = new Color32(255, 176, 0, 255),
                    disabledButtonPrimary   = new Color32(255, 230, 110, 255),
                    disabledButtonSecondary = new Color32(255, 220, 70, 255),
                    enabledButtonPrimary    = new Color32(28, 28, 28, 255),
                    enabledButtonSecondary  = new Color32(46, 46, 46, 255),
                    disabledText            = new Color32(17, 17, 17, 255),
                    enabledText             = new Color32(255, 208, 0, 255),
                    outline                 = new Color32(17, 17, 17, 255),
            },

            new()
            {
                    name = "Blueprint",
                    backgroundPrimary       = new Color32(31, 78, 158, 255),
                    backgroundSecondary     = new Color32(23, 64, 127, 255),
                    disabledButtonPrimary   = new Color32(43, 99, 189, 255),
                    disabledButtonSecondary = new Color32(36, 86, 168, 255),
                    enabledButtonPrimary    = new Color32(255, 255, 255, 255),
                    enabledButtonSecondary  = new Color32(220, 233, 255, 255),
                    disabledText            = new Color32(255, 255, 255, 255),
                    enabledText             = new Color32(31, 78, 158, 255),
                    outline                 = new Color32(255, 255, 255, 255),
            },

            new()
            {
                    name = "Lava",
                    backgroundPrimary       = new Color32(18, 3, 0, 255),
                    backgroundSecondary     = new Color32(138, 21, 0, 255),
                    disabledButtonPrimary   = new Color32(38, 8, 0, 255),
                    disabledButtonSecondary = new Color32(74, 16, 0, 255),
                    enabledButtonPrimary    = new Color32(255, 90, 0, 255),
                    enabledButtonSecondary  = new Color32(255, 196, 0, 255),
                    disabledText            = new Color32(255, 217, 176, 255),
                    enabledText             = new Color32(26, 5, 0, 255),
                    outline                 = new Color32(255, 90, 0, 255),
            },
            new()
            {
                    name = "Hatsune Miku",
                    backgroundPrimary       = new Color32(55, 59, 62, 255),
                    backgroundSecondary     = new Color32(31, 95, 91, 255),
                    disabledButtonPrimary   = new Color32(74, 80, 84, 255),
                    disabledButtonSecondary = new Color32(58, 63, 66, 255),
                    enabledButtonPrimary    = new Color32(57, 197, 187, 255),
                    enabledButtonSecondary  = new Color32(134, 206, 203, 255),
                    disabledText            = new Color32(255, 255, 255, 255),
                    enabledText             = new Color32(16, 39, 42, 255),
                    outline                 = new Color32(225, 40, 133, 255),
            },

	};


    [SavedSetting(OnLoaded = nameof(ApplyTheme))]
    public static int themeIndex;

    [SavedSetting(OnLoaded = nameof(ApplyTheme))]
    public static bool rainbowColors = false;
    [SavedSetting] public static bool outlines;

    public static float menuCornerRadius = 0.02f;
    public static float outlineThickness = 0.018f;

    public static Font currentFont = FontFixer.LoadFont();

    [SavedSetting(OnLoaded = nameof(ApplyFont))] public static string fontName = "";

    public static void SetFont(string name)
    {
        fontName = name;
        ApplyFont();
    }

    public static void ApplyFont()
    {
        Font font = null;

        if (fontName == "Utopium")
                font = FontFixer.LoadUtopium();
        
        else if (!string.IsNullOrEmpty(fontName))
            font = Font.CreateDynamicFontFromOSFont(fontName, 24);

        currentFont = font != null ? font : FontFixer.LoadFont();
    }

    [SavedSetting] public static bool fpsCounter       = true;
    [SavedSetting] public static bool disconnectButton = true;
    [SavedSetting] public static List<string> favoriteMods = new List<string>();
    [SavedSetting] public static int menuLayoutIndex = 0;
    [SavedSetting] public static bool rightHanded;
    [SavedSetting] public static bool disableNotifications;
    [SavedSetting] public static bool disableMenuSound;

    [SavedSetting] public static bool RPChideRoomCode = false;
    [SavedSetting] public static bool noSplashText = false;

	[SavedSetting] public static KeyCode keyboardButton = KeyCode.X;

    [SavedSetting] public static Vector3 menuSize       = new(0.1f, 1f, 1f); // Depth, width, height
    [SavedSetting] public static int     buttonsPerPage = 8;

    [SavedSetting] public static bool incrementalButtons      = true;
    [SavedSetting] public static bool buttonGradients         = false;
    [SavedSetting] public static bool roundedButtons          = true;
    [SavedSetting] public static bool verticalButtonGradients = false;

    [SavedSetting] public static bool pageButtonsAtTop;

    [SavedSetting] public static bool disableCustomBoards;

    [SavedSetting] public static float searchKeyboardFollowSpeed = 5f;

    [SavedSetting] public static Vector3 buttonSize = new(0.09f, 0.9f, 0.08f);

    [SavedSetting] public static float buttonSpacing      = 0.1f;
    [SavedSetting] public static float buttonCornerRadius = 0.01f;

    [SavedSetting] public static int buttonCornerSegments = 5;

    [SavedSetting] public static float gradientSpeed = 0.5f; // Speed of colors

    [SavedSetting] public static GunSettings gunSettings = new();

    static Settings() =>
            ApplyTheme();

    public static string GradientAnimationName =>
            gradientAnimationMode.ToString();

    public static string ThemeName => themes[themeIndex].name;

    public static string MenuLayoutName => menuLayoutIndex switch
    {
        1 => "Compact",
        2 => "Large",
        3 => "Larp",
        _ => "Default"
    };

    public static void ChangeMenuLayout(bool increment)
    {
        menuLayoutIndex += increment ? 1 : -1;
        if (menuLayoutIndex > 3) menuLayoutIndex = 0;
        if (menuLayoutIndex < 0) menuLayoutIndex = 3;
    }

    public static void ChangeGradientAnimation(bool increment)
    {
        int count = Enum.GetValues(typeof(GradientAnimationMode)).Length;

        int index =
                (int)gradientAnimationMode +
                (increment ? 1 : -1);

        if (index >= count)
            index = 0;
        else if (index < 0)
            index = count - 1;

        gradientAnimationMode =
                (GradientAnimationMode)index;

        ColorChanger.ClearGradientCache();
    }

	public static void ChangeTheme(bool increment)
    {
        themeIndex += increment ? 1 : -1;

        if (themeIndex >= themes.Length)
            themeIndex = 0;
        else if (themeIndex < 0)
            themeIndex = themes.Length - 1;

        ApplyTheme();
    }
	public static float oldgradientSpeed = gradientSpeed;

	public static void SetRainbowColors(bool enabled)
	{
		if (enabled)
		{
			oldgradientSpeed = gradientSpeed;
			gradientSpeed = 0.5f;
		}
		else
		{
			gradientSpeed = oldgradientSpeed;
		}

		rainbowColors = enabled;

        ApplyTheme();
    }

	public static void ApplyTheme()
    {
        if (themes.Length == 0)
            return;

        themeIndex = Mathf.Clamp(
                themeIndex,
                0,
                themes.Length - 1);

        MenuTheme theme = themes[themeIndex];

        backgroundColor = rainbowColors
                                  ? new ExtGradient
                                  {
                                          rainbow = true,
                                  }
                                  : CreateGradient(
                                          theme.backgroundPrimary,
                                          theme.backgroundSecondary);

        buttonColors[0] = CreateGradient(
                theme.disabledButtonPrimary,
                theme.disabledButtonSecondary);

        buttonColors[1] = rainbowColors
                                  ? new ExtGradient
                                  {
                                          rainbow = true,
                                  }
                                  : CreateGradient(
                                          theme.enabledButtonPrimary,
                                          theme.enabledButtonSecondary);

        outlineColor = new ExtGradient
        {
                colors = ExtGradient.GetSolidGradient(theme.outline),
        };

        textColors[0] = theme.disabledText;
        textColors[1] = theme.enabledText;

        ColorChanger.ClearGradientCache();
    }


    private static ExtGradient CreateGradient(Color first, Color second) =>
            new()
            {
                    colors = ExtGradient.GetSimpleGradient(first, second),
            };
}