using GorillaGameModes;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using UnityEngine;

namespace NotMonk_Client.Other.DiscordRPC
{
	public static class DiscordRPCManager
	{
		private const string ClientId = "1557965770103849051";
		private const string DefaultSplash = "Using NotMonk Client";
		private const float UpdateInterval = 4f;
		private const int RetryDelayMs = 1500;
		private const int MaxFrameBytes = 1024 * 1024;

		private enum Opcode
		{
			Handshake = 0,
			Frame = 1,
			Close = 2,
			Ping = 3,
			Pong = 4,
		}

		public static readonly List<string> stateSplash = new List<string>
		{
			"Holy Crap. IM AN RPC!!!",
			"Sub 2 NotMonk?",
			"nmv.skyehub.org!! (skyehub.org peak)",
			"Wifiskeleton Is Peak",
			"Overtonight Is Top 1 Human",
			"ミク、ミク、ミク、ゴー！",
			"AAAAAAAAAAAAAAAAAAAAH",
		};

		private static readonly object stateLock = new object();
		private static readonly object writeLock = new object();

		private static NamedPipeClientStream pipe;
		private static bool ready;
		private static string currentActivity;

		private static volatile int generation;

		private static int pid;
		private static long startTimestamp;
		private static string privatePartyId;
		private static string splash = DefaultSplash;
		private static float nextUpdate;
		private static float lastSendTime;

		public static bool Enabled { get; private set; }

		public static void Enable()
		{
			if (Enabled)
				return;

			Enabled = true;
			pid = System.Diagnostics.Process.GetCurrentProcess().Id;
			startTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			privatePartyId = "notmonk-" + Guid.NewGuid().ToString("N");
			splash = stateSplash.Count > 0
				? stateSplash[UnityEngine.Random.Range(0, stateSplash.Count)]
				: DefaultSplash;
			nextUpdate = 0f;
			lastSendTime = float.NegativeInfinity;

			int myGeneration = Interlocked.Increment(ref generation);
			new Thread(() => WorkerLoop(myGeneration))
			{
				IsBackground = true,
				Name = "NotMonk Discord RPC",
			}.Start();

			RoomEventWatcher.Create();
			Update();

			Log("Discord RPC enabled.");
		}

		public static void Disable()
		{
			if (!Enabled)
				return;

			Enabled = false;
			Interlocked.Increment(ref generation);
			RoomEventWatcher.Remove();

			NamedPipeClientStream oldPipe;
			bool wasReady;
			lock (stateLock)
			{
				oldPipe = pipe;
				wasReady = ready;
				pipe = null;
				ready = false;
				currentActivity = null;
			}

			if (oldPipe != null)
			{
				ThreadPool.QueueUserWorkItem(_ =>
				{
					try
					{
						if (wasReady && oldPipe.IsConnected)
							WriteFrame(oldPipe, Opcode.Frame, BuildRequest("null"));
					}
					catch (Exception ex)
					{
						Warn("Couldn't clear presence: " + ex.Message);
					}
					finally
					{
						oldPipe.Dispose();
					}
				});
			}

			Log("Discord RPC disabled.");
		}

		public static void Toggle()
		{
			if (Enabled)
				Disable();
			else
				Enable();
		}

		public static void Refresh()
		{
			if (!Enabled)
				return;

			nextUpdate = lastSendTime + UpdateInterval;
			Update();
		}

		public static void Update()
		{
			if (!Enabled || Time.unscaledTime < nextUpdate)
				return;

			nextUpdate = Time.unscaledTime + UpdateInterval;
			string activity = BuildActivity();

			lock (stateLock)
			{
				if (activity == currentActivity)
					return;

				currentActivity = activity;
			}

			lastSendTime = Time.unscaledTime;
			ThreadPool.QueueUserWorkItem(_ => SendCurrentActivity());
		}

		private static string BuildActivity()
		{
			bool hideSplash = NotMonk_Client.Menu.Settings.noSplashText;
			bool hideCode = NotMonk_Client.Menu.Settings.RPChideRoomCode;

			string details = "In the menu";
			string state = hideSplash ? "Not in a room" : splash;
			string smallText = "Gorilla Tag";
			string party = "";

			try
			{
				if (NetworkSystem.Instance != null && NetworkSystem.Instance.InRoom)
				{
					string room = NetworkSystem.Instance.RoomName;
					bool showCode = !hideCode && !string.IsNullOrEmpty(room);
					int players = PhotonNetwork.PlayerList?.Length ?? 0;
					int maxPlayers = PhotonNetwork.CurrentRoom?.MaxPlayers ?? 0;
					string gamemode = GameMode.ActiveGameMode != null && GorillaGameManager.instance != null
						? GorillaGameManager.instance.GameType().ToString()
						: "Unknown";

					string count = maxPlayers > 0 ? players + "/" + maxPlayers : players.ToString();
					details = (showCode ? "Room " + room : "In a room") + " • " + count + " players";
					state = hideSplash ? gamemode : gamemode + " • " + splash;

					if (players > 0)
					{
						smallText = "Gorilla Tag • " + gamemode;
						string partyId = showCode ? "notmonk-" + room : privatePartyId;
						party = "\"party\":{\"id\":" + Json(partyId) +
							",\"size\":[" + players + "," + Math.Max(players, maxPlayers) + "]},";
					}
				}
			}
			catch (Exception ex)
			{
				Warn("Couldn't read room info: " + ex.Message);
			}

			return "{" +
				"\"details\":" + Json(details) + "," +
				"\"state\":" + Json(state) + "," +
				party +
				"\"assets\":{" +
					"\"large_image\":\"image\"," +
					"\"large_text\":\"NotMonk Client\"," +
					"\"small_image\":\"gtaglogo\"," +
					"\"small_text\":" + Json(smallText) +
				"}," +
				"\"timestamps\":{\"start\":" + startTimestamp + "}," +
				"\"buttons\":[" +
					"{\"label\":\"Join our Discord\",\"url\":\"https://discord.gg/qAW5Py7p4f\"}," +
					"{\"label\":\"Get NotMonk Client\",\"url\":\"https://nmv.skyehub.org\"}" +
				"]" +
			"}";
		}

		private static bool IsCurrent(int myGeneration) => myGeneration == generation;

		private static void WorkerLoop(int myGeneration)
		{
			while (IsCurrent(myGeneration))
			{
				NamedPipeClientStream stream = null;

				try
				{
					stream = Connect(myGeneration);

					if (stream != null)
						RunSession(stream, myGeneration);
				}
				catch (Exception ex)
				{
					if (IsCurrent(myGeneration))
						Warn("Discord IPC: " + ex.Message);
				}
				finally
				{
					lock (stateLock)
					{
						if (stream != null && pipe == stream)
						{
							pipe = null;
							ready = false;
						}
					}

					stream?.Dispose();
				}

				if (IsCurrent(myGeneration))
					Thread.Sleep(RetryDelayMs);
			}
		}

		private static NamedPipeClientStream Connect(int myGeneration)
		{
			for (int i = 0; i < 10 && IsCurrent(myGeneration); i++)
			{
				var stream = new NamedPipeClientStream(".", "discord-ipc-" + i, PipeDirection.InOut, PipeOptions.Asynchronous);

				try
				{
					stream.Connect(500);
					return stream;
				}
				catch (Exception ex) when (ex is TimeoutException || ex is IOException || ex is UnauthorizedAccessException)
				{
					stream.Dispose();
				}
			}

			return null;
		}

		private static void RunSession(NamedPipeClientStream stream, int myGeneration)
		{
			WriteFrame(stream, Opcode.Handshake, "{\"v\":1,\"client_id\":\"" + ClientId + "\"}");

			lock (stateLock)
			{
				if (!IsCurrent(myGeneration))
					return;

				pipe = stream;
				ready = false;
			}

			while (IsCurrent(myGeneration) && ReadFrame(stream, out Opcode opcode, out string message))
			{
				if (opcode == Opcode.Ping)
				{
					WriteFrame(stream, Opcode.Pong, message);
				}
				else if (opcode == Opcode.Close)
				{
					Warn("Discord closed the connection: " + message);
					return;
				}
				else if (opcode == Opcode.Frame)
				{
					if (message.Contains("\"ERROR\""))
					{
						Warn("Discord error: " + message);
					}
					else if (message.Contains("\"READY\""))
					{
						lock (stateLock)
						{
							if (pipe != stream)
								return;

							ready = true;
						}

						Log("Discord IPC ready.");

						SendCurrentActivity();
					}
				}
			}
		}

		private static void SendCurrentActivity()
		{
			lock (writeLock)
			{
				NamedPipeClientStream target;
				string activity;

				lock (stateLock)
				{
					if (!ready || currentActivity == null)
						return;

					target = pipe;
					activity = currentActivity;
				}

				try
				{
					WriteFrame(target, Opcode.Frame, BuildRequest(activity));
				}
				catch (Exception ex)
				{
					Warn("Couldn't send presence: " + ex.Message);
				}
			}
		}

		private static string BuildRequest(string activity)
		{
			return "{\"cmd\":\"SET_ACTIVITY\"," +
				"\"args\":{\"pid\":" + pid + ",\"activity\":" + activity + "}," +
				"\"nonce\":\"" + Guid.NewGuid() + "\"}";
		}

		private static void WriteFrame(Stream stream, Opcode opcode, string json)
		{
			byte[] payload = Encoding.UTF8.GetBytes(json);
			byte[] frame = new byte[8 + payload.Length];

			BitConverter.GetBytes((int)opcode).CopyTo(frame, 0);
			BitConverter.GetBytes(payload.Length).CopyTo(frame, 4);
			payload.CopyTo(frame, 8);

			lock (writeLock)
			{
				stream.Write(frame, 0, frame.Length);
				stream.Flush();
			}
		}

		private static bool ReadFrame(Stream stream, out Opcode opcode, out string message)
		{
			opcode = default(Opcode);
			message = null;

			byte[] header = new byte[8];
			if (!ReadExact(stream, header))
				return false;

			opcode = (Opcode)BitConverter.ToInt32(header, 0);
			int length = BitConverter.ToInt32(header, 4);
			if (length < 0 || length > MaxFrameBytes)
				return false;

			byte[] payload = new byte[length];
			if (!ReadExact(stream, payload))
				return false;

			message = Encoding.UTF8.GetString(payload);
			return true;
		}

		private static bool ReadExact(Stream stream, byte[] buffer)
		{
			int offset = 0;

			while (offset < buffer.Length)
			{
				int read = stream.Read(buffer, offset, buffer.Length - offset);
				if (read <= 0)
					return false;

				offset += read;
			}

			return true;
		}

		private static string Json(string value)
		{
			value = value ?? "";

			if (value.Length > 128)
				value = value.Substring(0, 125) + "...";

			var sb = new StringBuilder("\"", value.Length + 8);

			foreach (char c in value)
			{
				if (c == '"' || c == '\\')
					sb.Append('\\').Append(c);
				else if (c < ' ')
					sb.Append("\\u").Append(((int)c).ToString("x4"));
				else
					sb.Append(c);
			}

			return sb.Append('"').ToString();
		}

		private static void Log(string message) => Debug.Log("[NotMonk Client] " + message);

		private static void Warn(string message) => Debug.LogWarning("[NotMonk Client] " + message);
	}
}