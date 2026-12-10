using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using Puppy.Notifications;
using UnityEngine;
using static NotMonk_Client.Menu.Settings;

namespace Puppy.Patches
{
	[HarmonyPatch(typeof(MonoBehaviourPunCallbacks), "OnPlayerLeftRoom")]
	public class LeavePatch : MonoBehaviour
	{
		private static Player a;
		private static bool hasBeenNotified;

		private static void Prefix(Player otherPlayer)
		{
			if (otherPlayer == null)
				return;

			if (otherPlayer != PhotonNetwork.LocalPlayer &&
				otherPlayer != a)
			{
				NotifiLib.SendNotification(
					"<color=#B8B8B8>✦</color> " +
					"<color=#FF7C7C>LEFT</color> " +
					"<color=white>" + otherPlayer.NickName + "</color>"
				);

				if (NetworkSystem.Instance.IsMasterClient)
				{
					if (!hasBeenNotified)
					{
						NotifiLib.SendNotification("<b><color=yellow>YOU ARE MASTER CLIENT</color></b>");
						hasBeenNotified = true;
					}
				}
				else
				{
					hasBeenNotified = false;
				}

				a = otherPlayer;
			}
		}
	}
}