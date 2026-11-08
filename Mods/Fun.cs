using GorillaNetworking;
using NotMonk_Client.Classes;
using Puppy.Notifications;
using System;
using System.Reflection;
using UnityEngine;

namespace NotMonk_Client.Mods
{
	abstract class Fun
	{
		private static int r;
		private static int g;
		private static int b;

		public static bool randomizerEnabled = false;
		public static float randomInterval = 1f;

		private float randomTimer = 0f;

		public static bool rainbowEnabled = false;
		public static float rainbowSpeed = 0.15f;

		private float rainbowHue = 0f;

		private static MethodInfo _unlockItem;

		private static MethodInfo UnlockItemMethod =>
			_unlockItem ??= typeof(CosmeticsController).GetMethod(
				"UnlockItem",
				BindingFlags.Instance |
				BindingFlags.Public |
				BindingFlags.NonPublic
			);

		[SavedSetting] public static bool unlockCosmetics = false;
		// ^^ [SavedSetting] here and not Settings.cs so it's semi neat

		public void UpdateFun()
		{
			if (rainbowEnabled)
			{
				Rainbow();
			}
			else if (randomizerEnabled)
			{
				UpdateRandomizer();
			}
			else
			{
				randomTimer = 0f;
			}
		}

		private static bool CanUpdateColor()
		{
			return GorillaTagger.Instance != null &&
				   GorillaTagger.Instance.myVRRig != null;
		}

		private void Rainbow()
		{
			if (!CanUpdateColor())
				return;

			rainbowHue += Time.deltaTime * rainbowSpeed;
			rainbowHue %= 1f;

			Color rainbow = Color.HSVToRGB(
				rainbowHue,
				0.45f,
				1f
			);

			ApplyColor(rainbow);
		}

		private void UpdateRandomizer()
		{
			if (!randomizerEnabled)
			{
				randomTimer = 0f;
				return;
			}

			randomTimer += Time.deltaTime;

			if (randomTimer >= Mathf.Max(0.01f, randomInterval))
			{
				randomTimer = 0f;

				r = UnityEngine.Random.Range(0, 256);
				g = UnityEngine.Random.Range(0, 256);
				b = UnityEngine.Random.Range(0, 256);
			}

			if (!CanUpdateColor())
				return;

			Color randomColor = new Color(
				r / 255f,
				g / 255f,
				b / 255f
			);

			ApplyColor(randomColor);
		}

		public static void Strobe()
		{
			if (!CanUpdateColor())
				return;

			Color color = new Color(
				r / 255f,
				g / 255f,
				b / 255f
			);

			ApplyColor(color);
		}

		private static void ApplyColor(Color color)
		{
			if (!CanUpdateColor())
				return;

			GorillaTagger.Instance.UpdateColor(
				color.r,
				color.g,
				color.b
			);

			GorillaTagger.Instance.myVRRig.SendRPC(
				"RPC_InitializeNoobMaterial",
				Photon.Pun.RpcTarget.All,
				color.r,
				color.g,
				color.b
			);
		}

		public static void UnlockCosmetics()
		{
			if (CosmeticsController.instance == null ||
				UnlockItemMethod == null ||
				CosmeticsController.instance.allCosmetics == null ||
				CosmeticsController.instance.concatStringCosmeticsAllowed == null)
			{
				return;
			}
			foreach (var item in CosmeticsController.instance.allCosmetics)
			{
				if (CosmeticsController.instance.concatStringCosmeticsAllowed
					.Contains(item.itemName))
				{
					continue;
				}

				try
				{
					UnlockItemMethod.Invoke(
						CosmeticsController.instance,
						new object[] { item.itemName, false }
					);
				}
				catch (Exception e)
				{
					Debug.LogWarning(
						$"[NotMonk Client] Failed to unlock {item.itemName}: {e.Message}"
					);
				}
				NotifiLib.SendNotification("Cosmetics unlocked!");
			}

			CosmeticsController.instance.OnCosmeticsUpdated?.Invoke();
		}

		public static void DisableCosmetics()
		{
			unlockCosmetics = false;
			NotifiLib.SendNotification("Cosmetics will not be unlocked on load on restart.");
		}
	}
}
