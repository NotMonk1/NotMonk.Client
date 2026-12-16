/*
 * NotMonk Client - Buttons.cs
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
using BepInEx;
using GorillaNetworking;
using NotMonk_Client.Other;
using NotMonk_Client.Other.DiscordRPC;
using NotMonk_Client.Mods;
using Puppy.Notifications;
using NotMonk_Client.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static NotMonk_Client.Menu.Main;
using static NotMonk_Client.Menu.Settings;
using Application = UnityEngine.Application;
using Debug = UnityEngine.Debug;
using Movement = NotMonk_Client.Mods.Settings.Movement;
using VisualSettings = NotMonk_Client.Mods.Settings.Visual;

namespace NotMonk_Client.Menu;

public abstract class Buttons
{

	private static ButtonInfo[] MainButtons =
	{
		new(){buttonText = "Join Our Discord!", method = () => Application.OpenURL("https://discord.gg/qAW5Py7p4f"), mode = ButtonMode.Action, toolTip = "Opens the discord invite"},
		new(){buttonText = "Favorites", method = () => SetCategory("Favorites"), mode = ButtonMode.Action, toolTip = "Your favorite mods. Hold grip (or R on PC) while pressing a button to add or remove it."},
		new(){buttonText = "Settings", method = () => SetCategory("Settings"), mode = ButtonMode.Action, toolTip = "Opens the main settings page for the menu."},
		new(){buttonText = "Room Mods", method = () => SetCategory("Room Mods"), mode = ButtonMode.Action, toolTip = "Opens the room mods tab."},
		new(){buttonText = "Movement Mods", method = () => SetCategory("Movement Mods"), mode = ButtonMode.Action, toolTip = "Opens the movement mods tab."},
		new(){buttonText = "Safety Mods", method = () => SetCategory("Safety Mods"), mode = ButtonMode.Action, toolTip = "Opens the safety mods tab."},
		new(){buttonText = "Visual Mods", method = () => SetCategory("Visual Mods"), mode = ButtonMode.Action, toolTip = "Opens visual mods"},
		new(){buttonText = "Fun Mods", method = () => SetCategory("Fun Mods"), mode = ButtonMode.Action, toolTip = "Opens the fun mods tab."},
		new(){buttonText = "Advantage Mods", method = () => SetCategory("Advantage Mods"), mode = ButtonMode.Action, toolTip = "Opens the advantage mods tab."},
		new(){buttonText = "Overpowered Mods", method = () => SetCategory("Overpowered Mods"), mode = ButtonMode.Action, toolTip = "Opens the overpowered mods tab."},
		new(){buttonText = "<color=red><b>MASTER Mods</b></color>", method = () => SetCategory("Master Mods"), mode = ButtonMode.Action, toolTip = "Opens the master mods tab."},
		new(){buttonText = "Debug", method = () => SetCategory("Debug"), mode = ButtonMode.Action, toolTip = "Opens the debug tab."},
		new(){buttonText = "Credits", method = () => SetCategory("Credits"), mode = ButtonMode.Action, toolTip = "Opens the credits tab."},
	};

	private static readonly ButtonInfo[] SettingsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu."},
		new(){buttonText = "Menu", method = () => SetCategory("Menu Settings"), mode = ButtonMode.Action, toolTip = "Opens the settings for the menu."},
		new(){buttonText = "Movement", method = () => SetCategory("Movement Settings"), mode = ButtonMode.Action, toolTip = "Opens the movement settings for the menu."},
		new(){buttonText = "Visual", method = () => SetCategory("Visual Settings"), mode = ButtonMode.Action, toolTip = "Opens the visual settings for the menu."},
		new(){buttonText = "Discord RPC", method = () => SetCategory("RPC Settings"), mode = ButtonMode.Action, toolTip = "Opens the rpc settings for the discord presance."},
	};

	private static readonly ButtonInfo[] DRPCSettingsButtons =
	{
		new(){buttonText = "Return to Settings", method = () => SetCategory("Settings"), mode = ButtonMode.Action, toolTip = "Returns to the main settings page for the menu."},
		new(){buttonText = "Hide Room Code in RPC", enableMethod = () => { RPChideRoomCode = true; DiscordRPCManager.Refresh(); }, disableMethod = () => { RPChideRoomCode = false; DiscordRPCManager.Refresh(); }, enabled = RPChideRoomCode, toolTip = "Hides the room you're in on the Discord RPC"},
		new(){buttonText = "Disable RPC Splash", enableMethod = () => { noSplashText = true; DiscordRPCManager.Refresh(); }, disableMethod = () => { noSplashText = false; DiscordRPCManager.Refresh(); }, enabled = noSplashText, toolTip = "Toggles the splash text on the Discord RPC"}
	};

	private static readonly ButtonInfo[] MenuSettingsButtons =
	{
		new(){buttonText = "Return to Settings", method = () => SetCategory("Settings"), mode = ButtonMode.Action, toolTip = "Returns to the main settings page for the menu."},
		new(){buttonText = "Right Hand", enableMethod = () => rightHanded = true, disableMethod = () => rightHanded = false, enabled = rightHanded, toolTip = "Puts the menu on your right hand."},
		new(){buttonText = "Notifications", enableMethod = () => disableNotifications = false, disableMethod = () => disableNotifications = true, enabled = !disableNotifications, toolTip = "Toggles the notifications."},
		new(){buttonText = "Clear Notifications", method = NotifiLib.ClearAllNotifications, mode = ButtonMode.Action, toolTip = "Clears all menu notifications"},
		new(){buttonText = "FPS Counter", enableMethod = () => fpsCounter = true, disableMethod = () => fpsCounter = false, enabled = fpsCounter, toolTip = "Toggles the FPS counter."},
		new(){buttonText = "Discord RPC", enableMethod = DiscordRPCManager.Enable, disableMethod = DiscordRPCManager.Disable, enabled = true, toolTip = "Toggles the menu's rich presence on Discord."},
		new(){buttonText = "Disconnect Button", enableMethod = () => disconnectButton = true, disableMethod = () => disconnectButton = false, enabled = disconnectButton, toolTip = "Toggles the disconnect button."},
		new(){buttonText = "Change Menu Font", method = () => SetCategory("MenuFonts"), mode = ButtonMode.Action, toolTip = "Opens the font changer page"},
		new(){buttonText = "Disable Menu Sounds", enableMethod = () => disableMenuSound = true, disableMethod = () => disableMenuSound = false, enabled = disableMenuSound, toolTip = "Toggles the menus open/close sound."},
		new(){buttonText = "Layout", mode = ButtonMode.Incremental, incrementMethod = ChangeMenuLayout, displayText = () => $"Layout [{MenuLayoutName}]", toolTip = "Changes the menu between Default, Compact, Large, and Skid layouts."},
		new(){buttonText = "Incremental Buttons", enableMethod = () => incrementalButtons = true, disableMethod = () => incrementalButtons = false, enabled = incrementalButtons, toolTip = "Shows separate minus and plus controls for incremental settings."},
		new(){buttonText = "Rounded Menu", enableMethod = () => roundedButtons = true, disableMethod = () => roundedButtons = false, enabled = roundedButtons, toolTip = "Rounds the menu, buttons, search keyboard, and other menu objects."},
		new(){buttonText = "Drop Menu", enableMethod = () => dropMenu = true, disableMethod = () => dropMenu = false, enabled = dropMenu, toolTip = "Makes the menu open while held and drop when released."},
		new(){buttonText = "Animated Menu", enableMethod = () => SetMenuAnimationMode(false), disableMethod = () => DisableMenuAnimation(false), enabled = animateMenu, toolTip = "Makes the menu buttons slide up smoothly when the menu opens."},
		new(){buttonText = "Legacy Animated Menu", enableMethod = () => SetMenuAnimationMode(true), disableMethod = () => DisableMenuAnimation(true), enabled = legacyAnimateMenu, toolTip = "Uses the original grow and shrink animation for the menu."},
		new(){buttonText = "Gradient Animation", mode = ButtonMode.Incremental, incrementMethod = ChangeGradientAnimation, displayText = () => $"Gradient Animation [{GradientAnimationName}]", toolTip = "Changes how animated gradients move."},
		new(){buttonText = "Color Scheme", mode = ButtonMode.Incremental, incrementMethod = ChangeTheme, displayText = () => $"Color Scheme [{ThemeName}]", toolTip = "Changes the color scheme used by the menu."},
		new(){buttonText = "Rainbow Colors", enableMethod =() => SetRainbowColors(true), disableMethod =() => SetRainbowColors(false), enabled = rainbowColors, toolTip = "Uses animated rainbow colors instead of the selected color scheme."},
		new(){buttonText = "<color=red><b>Epileptic Colors</b></color>", enableMethod =() => new ExtGradient { epileptic = true }, disableMethod =() => new ExtGradient { epileptic = false }, toolTip = "Makes the menu color flash" },
		new(){buttonText = "Rig Colors", enableMethod =() => new ExtGradient { copyRigColor = true }, disableMethod =() => new ExtGradient { copyRigColor = false }, toolTip = "Sets the menus colors to your color code"},
		new(){buttonText = "Disable Gradient", enableMethod = () => gradientSpeed = 0f, disableMethod = () => gradientSpeed = 0.5f, toolTip = "Disables the menu gradient", enabled = true},
		new(){buttonText = "Outlines", enableMethod = () => outlines = true, disableMethod = () => outlines = false, enabled = outlines, toolTip = "Adds outlines around the menu and its buttons."},
		new(){buttonText = "Button Gradients", enableMethod = () => buttonGradients = true, disableMethod = () => buttonGradients = false, enabled = buttonGradients, toolTip = "Toggles spatial gradients on buttons."},
		new(){buttonText = "Vertical Gradients", enableMethod = () => verticalButtonGradients = true, disableMethod = () => verticalButtonGradients = false, enabled = verticalButtonGradients, toolTip = "Changes button gradients between horizontal and vertical."},
		new(){buttonText = "Top Page Buttons", enableMethod = () => pageButtonsAtTop = true, disableMethod = () => pageButtonsAtTop = false, enabled = pageButtonsAtTop, toolTip = "Moves the page buttons into the first two normal button slots."},
	};

	private static readonly ButtonInfo[] FontButtons =
	{
		new(){buttonText = "Return To Settings", method = () => SetCategory("Settings"), mode = ButtonMode.Action, toolTip = "Returns to the main settings page for the menu."},
		new(){buttonText = "These Save Now!", mode = ButtonMode.Label},
		new(){buttonText = "Reset Font", method = () => SetFont(""), mode = ButtonMode.Action},
		new(){buttonText = "Comic Sans", method = () => SetFont("Comic Sans MS"), mode = ButtonMode.Action},
		new(){buttonText = "Verdana", method = () => SetFont("Verdana"), mode = ButtonMode.Action},
		new(){buttonText = "Times New Roman", method = () => SetFont("Times New Roman"), mode = ButtonMode.Action},
		new(){buttonText = "Ink Free", method = () => SetFont("Ink Free"), mode = ButtonMode.Action},
		new(){buttonText = "GTag Font (Utopium)", method = () => SetFont("Utopium"), mode = ButtonMode.Action},
	};

	private static readonly ButtonInfo[] MovementSettingsButtons =
	{
		new(){buttonText = "Return to Settings", method = () => SetCategory("Settings"), mode = ButtonMode.Action, toolTip = "Returns to the main settings page for the menu."},
		new(){buttonText = "Change Fly Speed", mode = ButtonMode.Incremental, incrementMethod = Movement.ChangeFlySpeed, displayText = () => $"Change Fly Speed [{Movement.FlySpeedName}]", toolTip = "Changes the speed of the fly mod."},
		new(){buttonText = "Change Speedboost Speed", mode = ButtonMode.Incremental, incrementMethod = Movement.ChangeSpeedBoost, displayText = () => $"Change Speedboost Speed [{Movement.SpeedBoostName}]", toolTip = "Changes the speed of the speedboost mod"},
	};

	private static readonly ButtonInfo[] VisualSettingsButtons =
	{
		new(){buttonText = "Return to Settings", method = () => SetCategory("Settings"), mode = ButtonMode.Action, toolTip = "Returns to the main settings page for the menu."},
		new(){buttonText = "Change FOV", mode = ButtonMode.Incremental, incrementMethod = VisualSettings.ChangeFOV, displayText = () => $"Change FOV [{VisualSettings.FOVName}]", toolTip = "Changes the field of view used by the FOV mod."},
	};

	private static readonly ButtonInfo[] RoomModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu."},
		new(){buttonText = "Disconnect", method = () => NetworkSystem.Instance.ReturnToSinglePlayer(), mode = ButtonMode.Action, toolTip = "Disconnects you from the room."},
		new(){buttonText = "Lobby Hop", method = () => RoomMods.LobbyHop(), mode = ButtonMode.Action, toolTip = "Join new lobby"},
		new(){buttonText = "Join Menu Code", method = () => PhotonNetworkController.Instance.AttemptToAutoJoinSpecificRoom("!-NotMonk Client-!", JoinType.Solo), mode = ButtonMode.Action, toolTip = "Attempts to join the menus code"},
		new(){buttonText = "AntiAFK", method = () => PhotonNetworkController.Instance.disableAFKKick = true, mode = ButtonMode.Toggle, toolTip = "Disabled kicking if AFK"},
		new(){buttonText = "Room HUD", method = RoomMods.RoomHud, disableMethod = RoomMods.DisableRoomHud, toolTip = "Shows the room code, player count and gamemode on your left hand."},
		new(){buttonText = "Log Room", method = RoomMods.RoomFile, mode = ButtonMode.Action, toolTip = "Logs the room info and players to a file [<b>INSPO POISON</b>"},
	};

	private static readonly ButtonInfo[] MovementModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu."},
		new(){buttonText = "Platforms", method = Mods.Movement.Platforms, toolTip = "Spawns platforms on your hands when pressing grip."},
		new(){buttonText = "Sticky Plats", method = Mods.Movement.StickyPlatforms, toolTip = "Spawns platforms on your hands when pressing grip, but now you stick!"},
		new(){buttonText = "Trigger Platforms", method = Mods.Movement.TriggerPlatforms, toolTip = "Spawns platforms on your hands when pressing your triggers."},
		new(){buttonText = "Speedboost", enableMethod = () => Mods.Movement.SpeedBoostClahhh.SpeedBoost(), disableMethod = () => Mods.Movement.SpeedBoostClahhh.Disable(), toolTip = "Makes you faster"},
		new(){buttonText = "Fly", method = Mods.Movement.Fly, toolTip = "Sends you forward when holding A."},
		new(){buttonText = "Trigger Fly", method = Mods.Movement.TriggerFly, toolTip = "Sends you forward when holding right trigger."},
		new(){buttonText = "Teleport Gun", method = Mods.Movement.TeleportGun, toolTip = "Teleports you to wherever your pointer is when pressing trigger."},
		new(){buttonText = "No-Clip", method = Mods.Movement.Noclip, toolTip = "Makes your gravity like the moon"},
		//new(){buttonText = "Long arms <color=green><b>[</b></color> STICK <color=green><b>]</b></color>", enableMethod = Mods.Movement.StickArms, disableMethod = Mods.Movement.DisableLongArms, toolTip = "Makes your arms longer"},
		new(){buttonText = "Long arms <color=green><b>[</b></color> STEAM <color=green><b>]</b></color>", enableMethod = Mods.Movement.LongArms, disableMethod = Mods.Movement.DisableLongArms, toolTip = "Makes your arms longer"},

		new(){buttonText = "Checkpoints", method = Mods.Movement.Checkpoints, toolTip = "Saves your current position as a checkpoint. Left Trigger - Save Left Grip - TP"},
		new(){buttonText = "WASD Fly", method = Mods.Movement.WASDFly, toolTip = "Makes you fly with W A S D"},
		new(){buttonText = "Air Jump", method = Mods.Movement.AirJump, toolTip = "Lets you jump one extra time in mid air."},
		new(){buttonText = "Low Gravity", enableMethod = Mods.Movement.EnableLowGravity, disableMethod = Mods.Movement.DisableLowGravity, toolTip = "Lowers gravity so you float more."},
		new(){buttonText = "Wall Climb", method = Mods.Movement.WallClimb, toolTip = "Hold grip near a wall to climb it."},
		new(){buttonText = "Platform Gun", method = Mods.Movement.PlatformGun, toolTip = "Spawns a platform where your pointer is when you press trigger."},
		new(){buttonText = "Clear Gun Platforms", method = Mods.Movement.ClearGunPlatforms, mode = ButtonMode.Action, toolTip = "Removes all platforms spawned by the platform gun."},
	};

	private static readonly ButtonInfo[] SafetyModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu."},
		new(){buttonText = "Anti Report", method = Safety.AntiReportDisconnect, toolTip = "Disconnects you when someone tries to report you."},
	};

	private static readonly ButtonInfo[] WhatsNewButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
	};

	private static readonly ButtonInfo[] FunModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "Set Name \"NMClientOnTop\"", method = () => Important.ChangeName("NMClientOnTop"), mode = ButtonMode.Action, toolTip = "Sets name to \"NMClientOnTop\""},
		new(){buttonText = "Set Name \"Sub2NotMonk\"", method = () => Important.ChangeName("Sub2NotMonk"), mode = ButtonMode.Action, toolTip = "Sets name to \"Sub2NotMonk\""},
		new(){buttonText = "Set Name \"NMClientUser\"", method = () => Important.ChangeName("NMClientUser"), mode = ButtonMode.Action, toolTip = "Sets name to \"NMClientUser\""},
		new(){buttonText = "Change Name Color", incrementMethod = Movement.ChangeNameTagColor, mode = ButtonMode.Incremental, displayText = () => $"NameTag Color [{Movement.NameTagColorName}]", toolTip = "Changes your nametag color"},
		new(){buttonText = "Rig Nametag Color", enableMethod = () => Important.SetColor(RigManager.GetPlayerColor(VRRig.LocalRig)), disableMethod = () => Important.SetColor(Mods.Settings.Movement.nameTagColor), toolTip = "Makes your nametag your color code"},
		new(){buttonText = "Rainbow Color", enableMethod = () => { Fun.randomizerEnabled = false; Fun.rainbowSpeed = 0.15f; Fun.rainbowEnabled = true; }, disableMethod = () => Fun.rainbowEnabled = false, toolTip = "Makes your color slowly cycle through a soft rainbow"},
		new(){buttonText = "Rainbow Color [<color=red><b>FAST</b></color>]", enableMethod = () => { Fun.randomizerEnabled = false; Fun.rainbowSpeed = 3f; Fun.rainbowEnabled = true; }, disableMethod = () => { Fun.rainbowEnabled = false; Fun.rainbowSpeed = 0.15f; }, toolTip = "Makes your color rainbow but fast"},
		new(){buttonText = "Strobe Color [<color=red><b>FAST</b></color>]", enableMethod = () => { Fun.rainbowEnabled = false; Fun.randomInterval = 0.1f; Fun.randomizerEnabled = true; }, disableMethod = () => { Fun.randomizerEnabled = false; Fun.randomInterval = 1f; }, toolTip = "Makes your color random but FAST"},
		new(){buttonText = "Unlock All Cosmetics", method = Fun.UnlockCosmetics, mode = ButtonMode.Action, toolTip = "Attempts to unlock cosmetics"},
		new(){buttonText = "Head Spin", method = Fun.HeadSpin, enableMethod = Fun.EnableHeadSpin, disableMethod = Fun.DisableHeadSpin, toolTip = "Makes your head spin around."},
		new(){buttonText = "Copy Player Color", method = Fun.CopyClosestColor, mode = ButtonMode.Action, toolTip = "Copies the color of the closest player."},
		new(){buttonText = "Size Changer", incrementMethod = Fun.ChangeSize, mode = ButtonMode.Incremental, displayText = () => $"Size Changer [{Fun.SizeName}]", toolTip = "Changes your visible size."},
	};

	private static readonly ButtonInfo[] OPModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "Party Kick Modded Code", method = OPMods.PartyKick, mode = ButtonMode.Action, toolTip = "Kicks your party to a modded code"},
	};

	private static readonly ButtonInfo[] MasterModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "You're Not Master", mode = ButtonMode.Label, overlapText = "babybomb"},
		//new(){buttonText = "Spawn Lucy", method = OPMods.SpawnLucy, mode = ButtonMode.Action, toolTip = "Spawns a blue lucy [<b>INSPIRED</b> BY POISON]"},
		//new(){buttonText = "Spawn Red Lucy", method = OPMods.SpawnRedLucy, mode = ButtonMode.Action, toolTip = "Spawns a red lucy [<b>INSPIRED</b> BY POISON]"},
		//new(){buttonText = "Despawn Lucy", method = OPMods.DespawnLucy, mode = ButtonMode.Action, toolTip = "Despawns lucy [<b>INSPIRED</b> BY POISON]"},
	};

	private static readonly ButtonInfo[] AdvantageModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "Tag All", method =	Mods.Advantage.TagAll, mode = ButtonMode.Action, toolTip = "Tags everyone"},
		new(){buttonText = "Tag Self", method =	Mods.Advantage.TagSelf, mode = ButtonMode.Action, toolTip = "Tags you"},
		new(){buttonText = "Tag Gun", method = Mods.Advantage.TagGun, toolTip = "Tags the player your pointer is closest to."},
	};

	private static readonly ButtonInfo[] VisualModsButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu" },
		new(){buttonText = "BoxESP", method = Mods.Visual.BoxESP, disableMethod = Mods.Visual.DisableBoxESP, toolTip = "Shows where people are with a box"},
		new(){buttonText = "Tracers", method = Mods.Visual.Tracers, disableMethod = Mods.Visual.DisableTracers, toolTip = "Draws a line from your hand to every player."},
		new(){buttonText = "Name ESP", method = Mods.Visual.NameESP, disableMethod = Mods.Visual.DisableNameESP, toolTip = "Shows player names and distances above their heads."},
		new(){buttonText = "Fullbright", method = Mods.Visual.EnableFullbright, enableMethod = Mods.Visual.EnableFullbright, disableMethod = Mods.Visual.DisableFullbright, toolTip = "Makes the map fully lit."},
		new(){buttonText = "FOV", method = Mods.Visual.FOV, enableMethod = Mods.Visual.ApplyFOV, disableMethod = Mods.Visual.RestoreFOV, toolTip = "Applies the FOV selected in Settings > Visual."},
		new(){buttonText = "Performance Mode", enableMethod = Mods.Visual.EnablePerformanceMode, disableMethod = Mods.Visual.DisablePerformanceMode, toolTip = "Turns off shadows, fog and anti-aliasing for more FPS."},
		new(){buttonText = "Sky Tint", incrementMethod = Mods.Visual.ChangeSkyTint, mode = ButtonMode.Incremental, displayText = () => $"Sky Tint [{Mods.Visual.SkyTintName}]", toolTip = "Changes the sky and fog color."},
		new(){buttonText = "Morning Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(1), mode = ButtonMode.Action, toolTip = "Sets your time of day to morning"},
		new(){buttonText = "Day Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(3), mode = ButtonMode.Action, toolTip = "Sets your time of day to daytime"},
		new(){buttonText = "Evening Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(7), mode = ButtonMode.Action, toolTip = "Sets your time of day to evening"},
		new(){buttonText = "Night Time", method =() => BetterDayNightManager.instance.SetTimeOfDay(0), mode = ButtonMode.Action, toolTip = "Sets your time of day to night",},
		// Fullbright, Sky Tint, FOV, and Performance Mode are fucked....
	};

	private static readonly ButtonInfo[] DebugButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "Get Player ID Self", method = () => DebugMods.GetSelfID(), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"}
	};

	private static readonly ButtonInfo[] CreditButtons =
	{
		new(){buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "<color=cyan><b>NotMonk</b></color>", method = () => SetCategory("NMLinks"), mode = ButtonMode.Action, toolTip = "Owner and main/only dev of NotMonk Client"},
		new(){buttonText = "<color=#f5b5ff><b>SKYE</b></color>", method = () => SetCategory("SKYELinks"), mode = ButtonMode.Action, toolTip = "Let me skid his modified notification lib [insert sob emoji]"},
		new(){buttonText = "<color=#3DB612><b>Poison</b></color>", method = () => Application.OpenURL("https://github.com/heycanihavethis/Poison"), mode = ButtonMode.Action, toolTip = "Used some of their code as inspo :D"},
	};

	private static readonly ButtonInfo[] NMLinksBTNS =
	{
		new(){buttonText = "Return to Credits", method = () => SetCategory("Credits"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = "Project NMV Discord", method = () => Application.OpenURL("https://nmv.skyehub.org"), mode = ButtonMode.Action, toolTip = "NotMonk's main server"},
		new(){buttonText = "GTAG.LOL", method = () => Application.OpenURL("https://gtag.lol/notmonk"), mode = ButtonMode.Action, toolTip = "Social links"},
	};

	private static readonly ButtonInfo[] SKYELinksBTNS =
	{
		new(){buttonText = "Return to Credits", method = () => SetCategory("Credits"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu"},
		new(){buttonText = $"Skyes Main Server", method = () => Application.OpenURL("https://discord.gg/vqTr7gTBrx"), mode = ButtonMode.Action, toolTip = "Skye's main server"},
		new(){buttonText = "GitHub", method = () => Application.OpenURL("https://github.com/skyedotnet"), mode = ButtonMode.Action, toolTip = "GitHub for Skye"},
	};

	private static void SetMenuAnimationMode(bool legacy)
	{
		animateMenu = !legacy;
		legacyAnimateMenu = legacy;

		SyncMenuAnimationButtons();
	}

	private static void DisableMenuAnimation(bool legacy)
	{
		if (legacy)
			legacyAnimateMenu = false;
		else
			animateMenu = false;

		SyncMenuAnimationButtons();
	}

	private static void SyncMenuAnimationButtons()
	{
		foreach (ButtonInfo button in MenuSettingsButtons)
		{
			if (button.buttonText == "Animated Menu")
				button.enabled = animateMenu;
			else if (button.buttonText == "Legacy Animated Menu")
				button.enabled = legacyAnimateMenu;
		}
	}
	private static ButtonInfo[] AdminBS()
	{
		if (!IsAdmin())
			return Array.Empty<ButtonInfo>();

		return new[]
		{
			new ButtonInfo{buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu."},
		};
	}

	private static bool IsAdmin()
	{
		if (PlayerIdAfterLogin.Instance == null)
			return false;

		if (!PlayerIdAfterLogin.Instance.IsReady)
			return false;

		string playerId = PlayerIdAfterLogin.Instance.PlayerId;

		if (string.IsNullOrEmpty(playerId))
			return false;

		return GetAdmins.AdminIDs.Contains(playerId);
	}
	private static ButtonInfo[] AdminCategoryButton()
	{
		if (!IsAdmin())
			return Array.Empty<ButtonInfo>();

		return new[]
		{
			new ButtonInfo{buttonText = "Admin", method = () => SetCategory("Admin"), mode = ButtonMode.Action, toolTip = "Opens the admin tab."},
		};
	}

	public static void RefreshAdminButtons()
{
    bool isAdmin = IsAdmin();

    Debug.Log(
        $"[NotMonk] Refreshing admin buttons. " +
        $"IsAdmin={isAdmin}, " +
        $"PlayerId={PlayerIdAfterLogin.Instance?.PlayerId ?? "NULL"}"
    );

    for (int i = 0; i < Categories.Length; i++)
    {
        switch (Categories[i].name)
        {
            case "Main":
                Categories[i].buttons = GetMainButtons();

                Debug.Log(
                    $"[NotMonk] Main buttons refreshed: " +
                    $"{Categories[i].buttons.Length} buttons."
                );
                break;

            case "Admin":
                Categories[i].buttons = AdminBS();

                Debug.Log(
                    $"[NotMonk] Admin buttons refreshed: " +
                    $"{Categories[i].buttons.Length} buttons."
                );
                break;
        }
    }

    RebuildButtonLookups();

    AllButtons = BuildButtonArray();

    Debug.Log(
        $"[NotMonk] AllButtons rebuilt: {AllButtons.Length} total buttons."
    );
}

	private static void RebuildButtonLookups()
	{
		CategoryLookup.Clear();
		ButtonLookup.Clear();
		SavedToggleButtonLookup.Clear();

		foreach (ButtonCategory category in Categories)
		{
			if (!string.IsNullOrWhiteSpace(category.name))
			{
				CategoryLookup[category.name] = category;
			}

			foreach (ButtonInfo button in category.buttons)
			{
				if (string.IsNullOrWhiteSpace(button.buttonText))
					continue;

				ButtonLookup.TryAdd(button.buttonText, button);

				if (button.mode == ButtonMode.Toggle)
				{
					string key = $"{category.name}/{button.buttonText}";
					SavedToggleButtonLookup.TryAdd(key, button);
				}
			}
		}
	}

	private static ButtonInfo[] GetMainButtons()
	{
		List<ButtonInfo> buttons = new(MainButtons);

		ButtonInfo[] adminButtons = AdminCategoryButton();

		if (adminButtons.Length > 0)
		{
			buttons.InsertRange(2, adminButtons);
		}

		return buttons.ToArray();
	}

	private static ButtonInfo[] AdminButtons =
		AdminBS();

	// The order here does not matter, setting categories is done by name rather than position in the array
	private static ButtonCategory[] Categories =
	{
		new(){name = "Main", buttons = GetMainButtons()},
		new(){name = "Favorites", buttons = []},
		new(){name = "Settings", buttons = SettingsButtons},
		new(){name = "MenuFonts", buttons = FontButtons},
		new(){name = "Menu Settings", buttons = MenuSettingsButtons},
		new(){name = "RPC Settings", buttons = DRPCSettingsButtons},
		new(){name = "Movement Settings", buttons = MovementSettingsButtons},
		new(){name = "Visual Settings", buttons = VisualSettingsButtons},
		new(){name = "What's New?", buttons = WhatsNewButtons},
		new(){name = "Room Mods", buttons = RoomModsButtons},
		new(){name = "Movement Mods", buttons = MovementModsButtons},
		new(){name = "Safety Mods", buttons = SafetyModsButtons},
		new(){name = "Fun Mods", buttons = FunModsButtons},
		new(){name = "Advantage Mods", buttons = AdvantageModsButtons},
		new(){name = "Visual Mods", buttons = VisualModsButtons},
		new(){name = "Overpowered Mods", buttons = OPModsButtons},
		new(){name = "Master Mods", buttons = MasterModsButtons},
		new(){name = "Debug", buttons = DebugButtons},
		new(){name = "Admin", buttons = AdminButtons},
		new(){name = "Credits", buttons = CreditButtons},
		new(){name = "NMLinks", buttons = NMLinksBTNS},
		new(){name = "SKYELinks", buttons = SKYELinksBTNS},
	};

	private static readonly Dictionary<string, ButtonCategory> CategoryLookup =
		BuildCategoryLookup();

	private static readonly Dictionary<string, ButtonInfo> ButtonLookup =
		BuildButtonLookup();

	private static readonly Dictionary<string, ButtonInfo> SavedToggleButtonLookup =
		BuildSavedToggleButtonLookup();

	public static IReadOnlyDictionary<string, ButtonInfo> SavedToggleButtons =>
		SavedToggleButtonLookup;

	public static ButtonInfo[] AllButtons { get; private set; } =
		BuildButtonArray();

	// Set whenever the list changes, so the Favorites tab rebuilds.
	private static bool favoritesChanged = true;

	public static bool IsFavorite(ButtonInfo button) =>
		favoriteMods != null && favoriteMods.Contains(button.buttonText);

	// Hold grip with the pressing hand in VR, or hold R on PC.
	public static bool FavoriteHeld(bool rightHand) =>
		UnityInput.Current.GetKey(KeyCode.R) ||
		(rightHand ? ControllerInputPoller.instance.rightGrab : ControllerInputPoller.instance.leftGrab);

	// Returns false for buttons that can't be favorited, so they act normally.
	public static bool ToggleFavorite(ButtonInfo button)
	{
		if (GetIndex(button.buttonText) == null ||
			button.mode == ButtonMode.Label ||
			button.buttonText.StartsWith("Return") ||
			button.buttonText == "Favorites")
			return false;

		favoriteMods ??= new List<string>();

		bool added = !favoriteMods.Remove(button.buttonText);
		if (added)
			favoriteMods.Add(button.buttonText);

		favoritesChanged = true;
		Preferences.Save();

		NotifiLib.SendNotification((added ? "Favorited " : "Unfavorited ") + button.buttonText);
		RecreateMenu();
		return true;
	}

	public static ButtonCategory GetCategory(string categoryName)
	{
		if (string.IsNullOrWhiteSpace(categoryName))
			return null;

		CategoryLookup.TryGetValue(
			categoryName,
			out ButtonCategory category
		);

		if (category != null && category.name == "Favorites" && favoritesChanged)
		{
			favoritesChanged = false;
			category.buttons = AllButtons
				.Where(IsFavorite)
				.Distinct()
				.Prepend(new ButtonInfo { buttonText = "Return to Main", method = () => SetCategory("Main"), mode = ButtonMode.Action, toolTip = "Returns to the main page of the menu." })
				.ToArray();
		}


		return category;
	}

	public static ButtonInfo GetIndex(string buttonText)
	{
		if (string.IsNullOrWhiteSpace(buttonText))
			return null;

		ButtonLookup.TryGetValue(
			buttonText,
			out ButtonInfo button
		);

		return button;
	}

	private static Dictionary<string, ButtonCategory> BuildCategoryLookup()
	{
		Dictionary<string, ButtonCategory> lookup =
			new(StringComparer.OrdinalIgnoreCase);

		foreach (ButtonCategory category in Categories)
		{
			if (string.IsNullOrWhiteSpace(category.name))
				throw new InvalidOperationException(
					"A button category does not have a name."
				);

			if (!lookup.TryAdd(category.name, category))
				throw new InvalidOperationException(
					$"Duplicate button category named {category.name}."
				);
		}

		return lookup;
	}

	private static Dictionary<string, ButtonInfo> BuildButtonLookup()
	{
		Dictionary<string, ButtonInfo> lookup =
			new(StringComparer.OrdinalIgnoreCase);

		foreach (ButtonCategory category in Categories)
		{
			foreach (ButtonInfo button in category.buttons)
			{
				if (string.IsNullOrWhiteSpace(button.buttonText))
					continue;

				lookup.TryAdd(
					button.buttonText,
					button
				);
			}
		}

		return lookup;
	}

	private static ButtonInfo[] BuildButtonArray()
	{
		int buttonCount =
			Categories.Sum(
				category => category.buttons.Length
			);

		ButtonInfo[] result =
			new ButtonInfo[buttonCount];

		int index = 0;

		foreach (ButtonCategory category in Categories)
		{
			foreach (ButtonInfo button in category.buttons)
			{
				result[index] = button;
				index++;
			}
		}

		return result;
	}

	private static Dictionary<string, ButtonInfo> BuildSavedToggleButtonLookup()
	{
		Dictionary<string, ButtonInfo> result =
			new(StringComparer.Ordinal);

		foreach (ButtonCategory category in Categories)
		{
			foreach (ButtonInfo button in category.buttons)
			{
				if (button.mode != ButtonMode.Toggle)
					continue;

				string key =
					category.name +
					"/" +
					button.buttonText;

				if (!result.TryAdd(key, button))
				{
					throw new InvalidOperationException(
						$"Duplicate saved toggle button key {key}."
					);
				}
			}
		}

		return result;
	}
}