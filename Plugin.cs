/*
 * NotMonk Client - Plugin.cs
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
using BepInEx.Logging;
using NotMonk_Client.Other;
using NotMonk_Client.Other.DiscordRPC;
using Puppy.Notifications;
using NotMonk_Client.Classes;
using NotMonk_Client.Patches;
using System.ComponentModel;
using UnityEngine;

namespace NotMonk_Client;

[Description(Constants.Description)]
[BepInPlugin(
		Constants.Guid,
		Constants.Name,
		Constants.Version)]
public class Plugin : BaseUnityPlugin
{
	public static bool isInDebug = false;
	public static string debugType = "";
	internal static new ManualLogSource Logger;
	private void Awake()
	{
		Preferences.Load();

		gameObject.AddComponent<CoroutineManager>();
		gameObject.AddComponent<NotMonk_Client.Menu.GUI>();

		GorillaTagger.OnPlayerSpawned(
				OnPlayerSpawned);

		Debug.Log(@$"

█▄  █        █   █▄ ▄█             ▀█         ▄▀▀▀▄ ▀█   ▀               █  
█ ▀▄█ ▄▀▀▀▄ ▀█▀▀ █ ▀ █ ▄▀▀▀▄ █▄▀▀▄  █ ▄▀      █      █  ▀█  ▄▀▀▀▄ █▄▀▀▄ ▀█▀▀
█   █ █   █  █ ▄ █   █ █   █ █   █  █▀▄       █   ▄  █   █  █▀▀▀▀ █   █  █ ▄
▀   ▀  ▀▀▀    ▀  ▀   ▀  ▀▀▀  ▀   ▀ ▀▀  ▀       ▀▀▀  ▀▀▀ ▀▀▀  ▀▀▀  ▀   ▀   ▀ 
Made by NotMonk (@notmonk.idi0t) <3
                                                     https://nmv.skyehub.org
                      The Worst Menu Ever - {Constants.Version}

"
			);
		GetLatest.Load();
		CustomBoards.Refresh();

		Logger.LogInfo("Creating PlayerIdAfterLogin watcher.");

		GameObject loginWatcher = new GameObject("NotMonk Player ID Watcher");
		DontDestroyOnLoad(loginWatcher);

		loginWatcher.AddComponent<PlayerIdAfterLogin>();

		Logger.LogInfo("PlayerIdAfterLogin watcher created.");

		DiscordRPCManager.Enable();
	}

	private void OnApplicationQuit() => Preferences.Save();

	private void OnPlayerSpawned()
	{
		PatchHandler.PatchAll();

		Preferences.ApplyButtonStates();

		NotMonk_Client.Classes.Fineh.GetNick();
	}

	public static void LogConstants()
	{
		Logger.Log($"\n" +
			$"------------------------\n" +
			$"NotMonk Client Constants:\n" +
			$"Name: {Constants.Name}\n" +
			$"GUID: {Constants.Guid}\n" +
			$"Discription: {Constants.Description}\n" +
			$"Version: {Constants.Version}\n" +
			$"------------------------");
		NotifiLib.SendNotification("Constants logged, check BepInEx console");
	}

	private void Update()
	{
		DiscordRPCManager.Update();
		NotMonk_Client.Mods.Visual.Tick();
	}

	private void OnDestroy()
	{
		DiscordRPCManager.Disable();
	}
}