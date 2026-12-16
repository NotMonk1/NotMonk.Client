/*
 * NotMonk Client - Debug.cs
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

using BepInEx.Logging;
using Photon.Pun;
using UnityEngine;
using static NotMonk_Client.Menu.Main;

namespace NotMonk_Client.Mods
{
	public class DebugMods
	{
		internal static ManualLogSource Logger;
		public static void CopyCoords()
		{
			Logger.Log($"Player Coords: X = {GorillaLocomotion.GTPlayer.Instance.transform.position.x.ToString()} , Y = {GorillaLocomotion.GTPlayer.Instance.transform.position.y.ToString()}, Z = {GorillaLocomotion.GTPlayer.Instance.transform.position.z.ToString()}");
		}
		
		public static void GetSelfID()
		{
			Debug.Log(Constants.Name + ".Debug: Player ID Got: " + PhotonNetwork.LocalPlayer.UserId);
			GUIUtility.systemCopyBuffer = PhotonNetwork.LocalPlayer.UserId;
			Debug.Log(Constants.Name + ".Debug: Copied ID");
		}

		/* example of how to use the gun lib.
         * took my stupid ass forever to figure this out so ima leave it here for future reference.
         *      ^^ Because of how much of a idiot i am T-T
         */
		public static void GunLibExample()
        {
            // 1. Only show the gun while holding right grip.
            if (!ControllerInputPoller.instance.rightGrab)
                return;

            // 2. Create the gun pointer.
            var gun = RenderGun();

            // 3. Get what the gun hit.
            RaycastHit hit = gun.Ray;

            // 4. Check if it hit something for testing.
            if (hit.collider != null)
            {
                Debug.Log("Hit: " + hit.collider.name);
            }
        }
	}
}
