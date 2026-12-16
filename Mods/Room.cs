/*
 * NotMonk Client - Room.cs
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
using GorillaGameModes;
using GorillaNetworking;
using Photon.Pun;
using Photon.Realtime;
using Puppy.Notifications;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace NotMonk_Client.Mods
{
	public class RoomMods
	{
		private static GameObject roomHudObject;
		private static TextMesh roomHudText;
		private static float nextRoomHudUpdate;

		public static void RoomHud()
		{
			if (GorillaTagger.Instance == null ||
				GorillaTagger.Instance.leftHandTransform == null)
				return;

			EnsureRoomHud();

			if (roomHudObject == null ||
				roomHudText == null)
				return;

			if (Time.unscaledTime >= nextRoomHudUpdate)
			{
				nextRoomHudUpdate =
					Time.unscaledTime + 0.25f;

				roomHudText.text = BuildRoomHudText();
			}

			Camera camera = Camera.main;

			if (camera != null)
			{
				roomHudObject.transform.rotation =
					Quaternion.LookRotation(
						roomHudObject.transform.position -
						camera.transform.position);
			}
		}

		private static void EnsureRoomHud()
		{
			if (roomHudObject != null)
				return;

			roomHudObject =
				new GameObject("NotMonk Room HUD");

			roomHudObject.transform.SetParent(
				GorillaTagger.Instance.leftHandTransform,
				false);

			roomHudObject.transform.localPosition =
				new Vector3(0f, 0.1f, 0f);

			roomHudObject.transform.localRotation =
				Quaternion.identity;

			roomHudObject.transform.localScale =
				Vector3.one;

			roomHudText =
				roomHudObject.AddComponent<TextMesh>();

			roomHudText.fontSize = 64;
			roomHudText.characterSize = 0.05f;
			roomHudText.anchor = TextAnchor.MiddleCenter;
			roomHudText.alignment = TextAlignment.Center;
			roomHudText.color = Color.white;

			Font font =
				Resources.GetBuiltinResource(
					typeof(Font),
					"LegacyRuntime.ttf") as Font;

			if (font != null)
				roomHudText.font = font;
		}

		private static string BuildRoomHudText()
		{
			if (NetworkSystem.Instance == null ||
				!NetworkSystem.Instance.InRoom)
				return "Not in a room";

			string roomName =
				NetworkSystem.Instance.RoomName;

			int players =
				PhotonNetwork.PlayerList != null
					? PhotonNetwork.PlayerList.Length
					: 0;

			int maxPlayers =
				PhotonNetwork.CurrentRoom != null
					? PhotonNetwork.CurrentRoom.MaxPlayers
					: players;

			string gamemode = "Unknown";

			try
			{
				if (GorillaGameManager.instance != null)
				{
					gamemode =
						GorillaGameManager.instance
									   .GameType()
									   .ToString();
				}
			}
			catch
			{
			}

			return
				"Room " +
				roomName +
				"\n" +
				gamemode +
				" • " +
				players +
				"/" +
				Mathf.Max(maxPlayers, players);
		}

		public static void DisableRoomHud()
		{
			if (roomHudObject != null)
				UnityEngine.Object.Destroy(roomHudObject);

			roomHudObject = null;
			roomHudText = null;
		}

		public static void LobbyHop()
		{
			NetworkSystem.Instance.ReturnToSinglePlayer();
			GorillaNetworkJoinTrigger trigger = PhotonNetworkController.Instance.currentJoinTrigger ?? GorillaComputer.instance.GetJoinTriggerForZone("forest");
			PhotonNetworkController.Instance.AttemptToJoinPublicRoom(trigger);
		}

		public static void RoomFile()
		{
			if (!PhotonNetwork.InRoom)
			{
				Debug.Log("Not in a room, nothing to log");
				NotifiLib.SendNotification("<color=red>Not in a room, nothing to log</color>");
				return;
			}

			string roomName = PhotonNetwork.CurrentRoom.Name;
			string fileContents = GenerateRoomFile(roomName);

			try
			{
				string directory = Path.Combine(Paths.PluginPath, "Player Info");
				Directory.CreateDirectory(directory);

				string fileName = SanitizeFileName(roomName) + ".txt";
				string filePath = Path.Combine(directory, fileName);

				File.WriteAllText(filePath, fileContents);

				Process.Start(new ProcessStartInfo
				{
					FileName = filePath,
					UseShellExecute = true
				});
			}
			catch (Exception exception)
			{
				Debug.Log("Failed to save player info: " + exception.Message);
			}
		}

		private static string GenerateRoomFile(string roomName)
		{
			const string divider = "\n";

			StringBuilder builder = new StringBuilder();

			builder.AppendLine("Room Info Grabbed By NotMonk Client");
			builder.AppendLine(".gg/qAW5Py7p4f");
			builder.AppendLine(divider);

			builder.AppendLine($"Room: {roomName}");

			foreach (Player player in PhotonNetwork.PlayerList)
			{
				AppendPlayerInfo(builder, player, divider);
			}

			builder.AppendLine("---------------------------------");

			return builder.ToString();
		}

		private static void AppendPlayerInfo(
			StringBuilder builder,
			Player player,
			string divider)
		{
			try
			{
				(int r, int g, int b) = GetPlayerColor(player);

				builder.AppendLine(divider);
				if (player.UserId == PhotonNetwork.LocalPlayer.UserId)
				{
					builder.AppendLine(
					$"[YOU] >> Player Name: \"{player.NickName}\", " +
					$"Player ID: \"{player.UserId}\", " +
					$"Player Color: (R: {r}, G: {g}, B: {b})");
				}
			}
			catch (Exception exception)
			{
				Debug.Log("Failed to log player: " + exception.Message);
			}
		}

		private static (int r, int g, int b) GetPlayerColor(Player player)
		{
			try
			{
				VRRig rig =
					NotMonk_Client.Other.RigUtils.GetVRRigFromPlayer(player);

				if (rig == null)
				{
					throw new Exception("Player rig does not exist");
				}

				Color color = rig.playerColor;

				return (
					Mathf.RoundToInt(color.r * 255f),
					Mathf.RoundToInt(color.g * 255f),
					Mathf.RoundToInt(color.b * 255f)
				);
			}
			catch
			{
				Debug.Log("Failed to log colors, rig most likely nonexistent");
				return (0, 0, 0);
			}
		}

		private static string SanitizeFileName(string fileName)
		{
			char[] invalidCharacters = Path.GetInvalidFileNameChars();

			return new string(
				fileName.Select(character =>
					invalidCharacters.Contains(character) ? '_' : character
				).ToArray()
			);
		}
	}
}