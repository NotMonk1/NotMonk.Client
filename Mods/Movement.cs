/*
 * NotMonk Client - Movement.cs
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
using GorillaLocomotion;
using NotMonk_Client.Classes;
using Puppy.Notifications;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using static NotMonk_Client.Menu.Main;

namespace NotMonk_Client.Mods
{
	public abstract class Movement
	{
		private static GameObject platl;
		private static GameObject platr;

		// ignore ts this is js so my vs isn't cluttered asf
		#region Variables
		public static float armlength { get; private set; }
		public static bool previousTeleportTrigger;
		public static float startX = -1f;
		public static float startY = -1f;
		public static Vector3 lastPosition = Vector3.zero;

		private static readonly List<MeshCollider> meshColliders =
			new List<MeshCollider>();

		private static readonly Dictionary<MeshCollider, bool> originalColliderStates =
			new Dictionary<MeshCollider, bool>();

		private static bool cached;
		private static bool noclipWasOn;

		public static Vector3 position = Vector3.zero;
		public static Quaternion rotation = Quaternion.identity;

		private static readonly List<GameObject> gunPlatforms =
			new List<GameObject>();

		private static bool airJumpWasPressed;
		private static int airJumpsLeft;

		private static bool gravityCaptured;
		private static Vector3 defaultGravity =
			new Vector3(0f, -9.81f, 0f);

		private static bool platformGunWasPressed;

		private static bool hasSetCheckpoint = false;
		#endregion

		public static void StickyPlatforms()
		{
			if (ControllerInputPoller.instance == null)
				return;
			bool leftGrip = ControllerInputPoller.instance.leftGrab;
			bool rightGrip = ControllerInputPoller.instance.rightGrab;
			if (leftGrip && platl != null)
			{
				platl.transform.position =
					TrueLeftHand().position + TrueLeftHand().right * 0.05f;
				platl.transform.rotation = TrueLeftHand().rotation;
			}
			if (rightGrip && platr != null)
			{
				platr.transform.position =
					TrueRightHand().position - TrueRightHand().right * 0.05f;
				platr.transform.rotation = TrueRightHand().rotation;
			}
		}

		public static void Checkpoints()
		{
			if (ControllerInputPoller.instance == null)
				return;

			if (ControllerInputPoller.instance.leftControllerTriggerButton)
			{
				if (GTPlayer.Instance == null)
					return;

				if (!hasSetCheckpoint)
				{
					position = GTPlayer.Instance.transform.position;
					rotation = GTPlayer.Instance.transform.rotation;
					NotifiLib.SendNotification("Checkpoint saved!");
					hasSetCheckpoint = true;
				}
				else
				{
					NotifiLib.SendNotification("Checkpoint already set. Reset with trigger + grip.");
				}
			}

			if (ControllerInputPoller.instance.leftGrab)
			{
				if (GTPlayer.Instance == null)
					return;
				if (hasSetCheckpoint)
				{
					GTPlayer.Instance.TeleportTo(position, rotation);
					GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				}
			}

			if (ControllerInputPoller.instance.leftControllerTriggerButton &&
				ControllerInputPoller.instance.leftGrab)
			{
				if (hasSetCheckpoint)
				{
					hasSetCheckpoint = false;
					NotifiLib.SendNotification("Checkpoint cleared.");
					return;
				}
			}
		}

		public static void CacheMeshColliders()
		{
			if (cached)
				return;

			meshColliders.Clear();

			foreach (MeshCollider collider in
					 Resources.FindObjectsOfTypeAll<MeshCollider>())
			{
				if (collider == null)
					continue;

				if (!collider.gameObject.scene.isLoaded)
					continue;

				meshColliders.Add(collider);
			}

			cached = true;
		}

		public static void Fly()
		{
			if (GTPlayer.Instance == null ||
				GorillaTagger.Instance == null ||
				ControllerInputPoller.instance == null)
				return;

			if (!ControllerInputPoller.instance.rightControllerPrimaryButton)
				return;

			GTPlayer.Instance.transform.position +=
				GorillaTagger.Instance.headCollider.transform.forward *
				Time.deltaTime * Settings.Movement.flySpeed;

			GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
		}

		public static void TriggerFly()
		{
			if (GTPlayer.Instance == null ||
				GorillaTagger.Instance == null ||
				ControllerInputPoller.instance == null)
				return;

			if (!ControllerInputPoller.instance.rightControllerTriggerButton)
				return;

			GTPlayer.Instance.transform.position +=
				GorillaTagger.Instance.headCollider.transform.forward *
				Time.deltaTime * Settings.Movement.flySpeed;

			GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
		}

		public static void Platforms()
		{
			if (ControllerInputPoller.instance == null)
				return;

			bool leftGrip = ControllerInputPoller.instance.leftGrab;
			bool rightGrip = ControllerInputPoller.instance.rightGrab;

			if (leftGrip)
			{
				if (platl == null)
				{
					platl = GameObject.CreatePrimitive(PrimitiveType.Cube);
					platl.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
					platl.transform.position =
						TrueLeftHand().position + TrueLeftHand().right * 0.05f;
					platl.transform.rotation = TrueLeftHand().rotation;

					FixStickyColliders(platl);

					ColorChanger changer = platl.AddComponent<ColorChanger>();
					changer.colors = Menu.Settings.backgroundColor;
				}
			}
			else if (platl != null)
			{
				Object.Destroy(platl);
				platl = null;
			}

			if (rightGrip)
			{
				if (platr == null)
				{
					platr = GameObject.CreatePrimitive(PrimitiveType.Cube);
					platr.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
					platr.transform.position =
						TrueRightHand().position - TrueRightHand().right * 0.05f;
					platr.transform.rotation = TrueRightHand().rotation;

					FixStickyColliders(platr);

					ColorChanger changer = platr.AddComponent<ColorChanger>();
					changer.colors = Menu.Settings.backgroundColor;
				}
			}
			else if (platr != null)
			{
				Object.Destroy(platr);
				platr = null;
			}
		}

		public static void TriggerPlatforms()
		{
			if (ControllerInputPoller.instance == null)
				return;

			bool leftTrigger =
				ControllerInputPoller.instance.leftControllerTriggerButton;

			bool rightTrigger =
				ControllerInputPoller.instance.rightControllerTriggerButton;

			if (leftTrigger)
			{
				if (platl == null)
				{
					platl = GameObject.CreatePrimitive(PrimitiveType.Cube);
					platl.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
					platl.transform.position =
						TrueLeftHand().position + TrueLeftHand().right * 0.05f;
					platl.transform.rotation = TrueLeftHand().rotation;

					FixStickyColliders(platl);

					ColorChanger changer = platl.AddComponent<ColorChanger>();
					changer.colors = Menu.Settings.backgroundColor;
				}
			}
			else if (platl != null)
			{
				Object.Destroy(platl);
				platl = null;
			}

			if (rightTrigger)
			{
				if (platr == null)
				{
					platr = GameObject.CreatePrimitive(PrimitiveType.Cube);
					platr.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
					platr.transform.position =
						TrueRightHand().position - TrueRightHand().right * 0.05f;
					platr.transform.rotation = TrueRightHand().rotation;

					FixStickyColliders(platr);

					ColorChanger changer = platr.AddComponent<ColorChanger>();
					changer.colors = Menu.Settings.backgroundColor;
				}
			}
			else if (platr != null)
			{
				Object.Destroy(platr);
				platr = null;
			}
		}

		public static void TeleportGun()
		{
			if (GTPlayer.Instance == null ||
				GorillaTagger.Instance == null ||
				ControllerInputPoller.instance == null)
				return;

			if (!ControllerInputPoller.instance.rightGrab)
			{
				previousTeleportTrigger = false;
				return;
			}

			var gunData = RenderGun();
			GameObject pointer = gunData.NewPointer;

			if (pointer == null)
				return;

			bool triggerPressed =
				ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;

			if (triggerPressed && !previousTeleportTrigger)
			{
				GTPlayer.Instance.TeleportTo(
					pointer.transform.position + Vector3.up,
					GTPlayer.Instance.transform.rotation);

				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}

			previousTeleportTrigger = triggerPressed;
		}

		// just. fucked... - maybe fixed??
		internal class SpeedBoostClahhh
		{
			public static float previousJumpMultiplier;
			public static float previousMaxJumpSpeed;

			private static bool isEnabled;
			private static GTPlayer cachedPlayer;

			public static void SpeedBoost()
			{
				GTPlayer player = GTPlayer.Instance;

				if (player == null)
					return;

				if (!isEnabled || cachedPlayer != player)
				{
					cachedPlayer = player;

					previousMaxJumpSpeed = player.maxJumpSpeed;
					previousJumpMultiplier = player.jumpMultiplier;

					isEnabled = true;
				}

				player.maxJumpSpeed = Settings.Movement.speedBoost;
				player.jumpMultiplier = 9f;
			}

			public static void Disable()
			{
				if (!isEnabled)
					return;

				if (cachedPlayer != null)
				{
					cachedPlayer.maxJumpSpeed = previousMaxJumpSpeed;
					cachedPlayer.jumpMultiplier = previousJumpMultiplier;
				}

				cachedPlayer = null;
				isEnabled = false;
			}
		}


		public static void DefGrav()
		{
			Physics.gravity = new Vector3(0f, -9.81f, 0f);
		}

		public static void LongArms()
		{
			if (GTPlayer.Instance == null)
				return;

			GTPlayer.Instance.transform.localScale =
				new Vector3(1.2f, 1.2f, 1.2f);
		}

		public static void StickArms()
		{
			if (GTPlayer.Instance == null || GorillaTagger.Instance == null)
				return;

			GTPlayer.Instance.GetControllerTransform(true).position =
				GorillaTagger.Instance.leftHandTransform.position +
				GorillaTagger.Instance.leftHandTransform.forward *
				((armlength - 0.917f) * GTPlayer.Instance.scale);

			GTPlayer.Instance.GetControllerTransform(false).position =
				GorillaTagger.Instance.rightHandTransform.position +
				GorillaTagger.Instance.rightHandTransform.forward *
				((armlength - 0.917f) * GTPlayer.Instance.scale);
		}

		public static void DisableLongArms()
		{
			if (GTPlayer.Instance == null)
				return;

			GTPlayer.Instance.transform.localScale = Vector3.one;
		}

		// issue: WASD has gravity - this means that the rig
		// will fall to the ground if not holding space.  - may have fixed??
		public static void WASDFly()
		{
			var player = GTPlayer.Instance;
			var tagger = GorillaTagger.Instance;

			if (player == null || tagger == null)
				return;

			var controller = player.GetControllerTransform(false);

			if (controller == null || controller.parent == null)
				return;

			Transform parentTransform = controller.parent;

			bool W = UnityInput.Current.GetKey(KeyCode.W);
			bool A = UnityInput.Current.GetKey(KeyCode.A);
			bool S = UnityInput.Current.GetKey(KeyCode.S);
			bool D = UnityInput.Current.GetKey(KeyCode.D);
			bool Space = UnityInput.Current.GetKey(KeyCode.Space);
			bool Ctrl = UnityInput.Current.GetKey(KeyCode.LeftControl);
			bool Shift = UnityInput.Current.GetKey(KeyCode.LeftShift);
			bool Alt = UnityInput.Current.GetKey(KeyCode.LeftAlt);

			var mouse = Mouse.current;

			if (mouse != null && mouse.rightButton.isPressed)
			{
				const float mouseLookSensitivity = 0.2f;

				Vector2 delta = mouse.delta.ReadValue();
				Vector3 euler = parentTransform.eulerAngles;

				float pitch = euler.x > 180f ? euler.x - 360f : euler.x;
				float yaw = euler.y;

				yaw += delta.x * mouseLookSensitivity;
				pitch -= delta.y * mouseLookSensitivity;
				pitch = Mathf.Clamp(pitch, -90f, 90f);

				parentTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);
			}

			float speed = Settings.Movement.flySpeed;

			if (Shift) speed *= 2f;
			if (Alt) speed *= 0.5f;

			Vector3 movement = Vector3.zero;

			if (W) movement += parentTransform.forward;
			if (S) movement -= parentTransform.forward;
			if (A) movement -= parentTransform.right;
			if (D) movement += parentTransform.right;
			if (Space) movement += Vector3.up;
			if (Ctrl) movement -= Vector3.up;

			var body = tagger.rigidbody;

			if (body != null && movement.sqrMagnitude > 0f)
			{
				movement.Normalize();
				body.MovePosition(body.position + movement * speed * Time.deltaTime);

			}

			var rig = VRRig.LocalRig;

			if (rig != null &&
				rig.head != null &&
				rig.head.rigTarget != null &&
				tagger.headCollider != null)
			{
				rig.head.rigTarget.transform.rotation =
					tagger.headCollider.transform.rotation;
			}
		}


		public static void Noclip()
		{
			CacheMeshColliders();

			bool vrNoclip =
				ControllerInputPoller.instance != null &&
				ControllerInputPoller.instance.rightControllerPrimaryButton;

			bool pcNoclip = Keyboard.current?.fKey.isPressed == true;
			bool noclipOn = vrNoclip || pcNoclip;

			if (noclipOn != noclipWasOn)
			{
				if (noclipOn)
				{
					originalColliderStates.Clear();

					foreach (MeshCollider collider in meshColliders)
					{
						if (collider != null)
							originalColliderStates[collider] = collider.enabled;
					}
				}
				else
				{
					foreach (KeyValuePair<MeshCollider, bool> entry
							 in originalColliderStates)
					{
						if (entry.Key != null)
							entry.Key.enabled = entry.Value;
					}

					originalColliderStates.Clear();
				}

				noclipWasOn = noclipOn;
			}

			if (!noclipOn)
				return;

			foreach (MeshCollider collider in meshColliders)
			{
				if (collider != null)
					collider.enabled = false;
			}
		}

		// issue: ts js dont work - may have fixed??
		public static void AirJump()
		{
			if (GTPlayer.Instance == null ||
				GorillaTagger.Instance == null ||
				GorillaTagger.Instance.rigidbody == null ||
				ControllerInputPoller.instance == null)
			{
				airJumpWasPressed = false;
				return;
			}

			bool pressed =
				ControllerInputPoller.instance.rightControllerPrimaryButton;

			bool grounded = IsGrounded();

			if (grounded)
				airJumpsLeft = 1;

			if (pressed &&
				!airJumpWasPressed &&
				!grounded &&
				airJumpsLeft > 0)
			{
				Rigidbody body = GorillaTagger.Instance.rigidbody;

				Vector3 velocity = body.linearVelocity;
				velocity.y = Mathf.Max(velocity.y, 0f) + 7f;

				body.linearVelocity = velocity;

				airJumpsLeft--;
			}

			airJumpWasPressed = pressed;
		}


		private static bool IsGrounded()
		{
			if (GorillaTagger.Instance == null ||
				GorillaTagger.Instance.bodyCollider == null)
				return false;

			Vector3 origin =
				GorillaTagger.Instance
							 .bodyCollider
							 .transform
							 .position +
				Vector3.up * 0.05f;

			return Physics.Raycast(
				origin,
				Vector3.down,
				0.25f,
				Physics.DefaultRaycastLayers,
				QueryTriggerInteraction.Ignore);
		}

		// gravity just don't fucking work T-T
		public static void EnableLowGravity()
		{
			if (!gravityCaptured)
			{
				defaultGravity = Physics.gravity;
				gravityCaptured = true;
			}

			Physics.gravity =
				new Vector3(0f, -3.5f, 0f);
		}

		public static void DisableLowGravity()
		{
			Physics.gravity =
				gravityCaptured
					? defaultGravity
					: new Vector3(0f, -9.81f, 0f);

			gravityCaptured = false;
		}

		// works - but funky (ehh)
		public static void WallClimb()
		{
			if (GorillaTagger.Instance == null ||
				GorillaTagger.Instance.rigidbody == null ||
				ControllerInputPoller.instance == null)
				return;

			bool leftGrip =
				ControllerInputPoller.instance.leftGrab;

			bool rightGrip =
				ControllerInputPoller.instance.rightGrab;

			if (!leftGrip && !rightGrip)
				return;

			Transform hand =
				leftGrip
					? GorillaTagger.Instance.leftHandTransform
					: GorillaTagger.Instance.rightHandTransform;

			if (hand == null)
				return;

			Vector3[] directions =
			{
				hand.forward,
				-hand.up,
				hand.up,
			};

			foreach (Vector3 direction in directions)
			{
				if (!Physics.Raycast(
						hand.position,
						direction,
						out RaycastHit hit,
						0.4f,
						Physics.DefaultRaycastLayers,
						QueryTriggerInteraction.Ignore))
					continue;

				if (Mathf.Abs(hit.normal.y) > 0.6f)
					continue;

				Rigidbody body =
					GorillaTagger.Instance.rigidbody;

				Vector3 velocity =
					body.linearVelocity;

				velocity.y =
					Mathf.Max(velocity.y, 4.5f);

				body.linearVelocity = velocity;

				break;
			}
		}

		// works!! 
		public static void PlatformGun()
		{
			if (GTPlayer.Instance == null ||
				GorillaTagger.Instance == null ||
				ControllerInputPoller.instance == null)
				return;

			var gunData = RenderGun();
			GameObject pointer = gunData.NewPointer;

			if (pointer == null)
			{
				platformGunWasPressed = false;

				return;
			}

			bool pressed =
				ControllerInputPoller.TriggerFloat(
					XRNode.RightHand) > 0.5f;

			if (pressed && !platformGunWasPressed)
			{
				SpawnGunPlatform(
					pointer.transform.position);
			}

			platformGunWasPressed = pressed;
		}

		private static void SpawnGunPlatform(Vector3 position)
		{
			GameObject platform =
				GameObject.CreatePrimitive(
					PrimitiveType.Cube);

			platform.name = "NMC Platform";

			platform.transform.position =
				position + Vector3.up * 0.05f;

			platform.transform.rotation =
				Quaternion.identity;

			platform.transform.localScale =
				new Vector3(0.6f, 0.05f, 0.6f);

			try
			{
				ColorChanger changer =
					platform.AddComponent<ColorChanger>();

				changer.colors =
					Menu.Settings.backgroundColor;
			}
			catch
			{
			}

			gunPlatforms.Add(platform);

			while (gunPlatforms.Count > 25)
			{
				GameObject oldest = gunPlatforms[0];

				gunPlatforms.RemoveAt(0);

				if (oldest != null)
					Object.Destroy(oldest);
			}
		}

		public static void ClearGunPlatforms()
		{
			foreach (GameObject platform in gunPlatforms)
			{
				if (platform != null)
					Object.Destroy(platform);
			}

			gunPlatforms.Clear();
		}
	}
}