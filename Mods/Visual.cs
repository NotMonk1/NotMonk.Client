/*
 * NotMonk Client - Visual.cs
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

using System.Collections.Generic;
using NotMonk_Client.Classes;
using UnityEngine;
using UnityEngine.Rendering;

namespace NotMonk_Client.Mods
{
	public abstract class Visual
	{
		private sealed class EspBox
		{
			public GameObject Object;
			public Renderer Renderer;
		}

		private static readonly Dictionary<VRRig, EspBox> espBoxes =
			new Dictionary<VRRig, EspBox>();

		private static readonly Dictionary<VRRig, LineRenderer> tracerLines =
			new Dictionary<VRRig, LineRenderer>();

		private static readonly Dictionary<VRRig, TextMesh> nameTags =
			new Dictionary<VRRig, TextMesh>();

		private static float nextEspRefresh;

		private static bool ambientCaptured;
		private static AmbientMode previousAmbientMode;
		private static Color previousAmbientLight;
		private static bool previousFog;

		private static bool fovCaptured;
		private static float previousFov = 60f;

		private static bool performanceCaptured;
		private static ShadowQuality previousShadows;
		private static int previousAntiAliasing;
		private static int previousPixelLightCount;
		private static bool previousPerformanceFog;

		private static bool skyCaptured;
		private static bool previousSkyFog;
		private static Color previousSkyFogColor;
		private static float previousSkyFogDensity;
		private static AmbientMode previousSkyAmbientMode;
		private static Color previousSkyAmbientLight;
		private static CameraClearFlags previousCameraClearFlags;
		private static Color previousCameraBackground;
		private static bool pendingSkyTint;

		private static readonly string[] skyTintNames =
		{
			"Default",
			"Blue",
			"Purple",
			"Sunset",
			"Green",
			"Red",
			"Black",
		};

		private static readonly Color[] skyTintColors =
		{
			Color.clear,
			new Color(0.16f, 0.34f, 0.62f),
			new Color(0.30f, 0.16f, 0.55f),
			new Color(0.62f, 0.27f, 0.18f),
			new Color(0.18f, 0.44f, 0.24f),
			new Color(0.52f, 0.14f, 0.16f),
			new Color(0.03f, 0.03f, 0.05f),
		};

		[SavedSetting(OnLoaded = nameof(ApplySavedSkyTint))]
		public static int skyTintIndex;

		public static string SkyTintName =>
			skyTintNames[
				Mathf.Clamp(
					skyTintIndex,
					0,
					skyTintNames.Length - 1)];

		public static void Tick()
		{
			if (pendingSkyTint && Camera.main != null)
				ApplySkyTint();

			Fun.UpdateSize();
		}

		private static HashSet<VRRig> GetActiveRigs()
		{
			HashSet<VRRig> rigs = new HashSet<VRRig>();

			foreach (VRRig rig in VRRigCache.ActiveRigs)
			{
				if (rig != null)
					rigs.Add(rig);
			}

			return rigs;
		}

		private static bool IsLocalRig(VRRig rig)
		{
			if (rig == null || rig == VRRig.LocalRig)
				return true;

			return GorillaTagger.Instance != null &&
				   rig == GorillaTagger.Instance.offlineVRRig;
		}

		private static bool IsTagged(VRRig rig)
		{
			return rig != null &&
				   rig.mainSkin != null &&
				   rig.mainSkin.material != null &&
				   rig.mainSkin.material.name.Contains("fected");
		}

		public static void BoxESP()
		{
			if (VRRigCache.ActiveRigs == null)
				return;

			float now = Time.unscaledTime;
			bool refresh = now >= nextEspRefresh;

			if (refresh)
				nextEspRefresh = now + 0.1f;

			HashSet<VRRig> active = GetActiveRigs();

			foreach (VRRig rig in active)
			{
				if (IsLocalRig(rig))
					continue;

				if (!espBoxes.TryGetValue(rig, out EspBox box) ||
					box.Object == null)
				{
					GameObject boxObject =
						GameObject.CreatePrimitive(
							PrimitiveType.Cube);

					Object.Destroy(
						boxObject.GetComponent<Collider>());

					boxObject.transform.localScale =
						Vector3.one * 0.25f;

					Renderer renderer =
						boxObject.GetComponent<Renderer>();

					renderer.material =
						new Material(
							Shader.Find("GUI/Text Shader"));

					box = new EspBox
					{
						Object = boxObject,
						Renderer = renderer,
					};

					espBoxes[rig] = box;
				}

				box.Object.SetActive(true);

				// Keep the box glued to the player every frame so it
				// does not lag behind fast movement.
				box.Object.transform.position =
					rig.transform.position +
					Vector3.up * 0.35f;

				if (!refresh)
					continue;

				box.Renderer.material.color =
					IsTagged(rig)
						? Color.orange
						: rig.playerColor;
			}

			List<VRRig> stale = null;

			foreach (KeyValuePair<VRRig, EspBox> pair in espBoxes)
			{
				if (pair.Key != null &&
					active.Contains(pair.Key) &&
					!IsLocalRig(pair.Key))
					continue;

				if (pair.Value != null &&
					pair.Value.Object != null)
				{
					Object.Destroy(pair.Value.Object);
				}

				if (stale == null)
					stale = new List<VRRig>();

				stale.Add(pair.Key);
			}

			if (stale != null)
			{
				foreach (VRRig rig in stale)
					espBoxes.Remove(rig);
			}
		}

		public static void DisableBoxESP()
		{
			foreach (KeyValuePair<VRRig, EspBox> pair in espBoxes)
			{
				if (pair.Value != null &&
					pair.Value.Object != null)
				{
					Object.Destroy(pair.Value.Object);
				}
			}

			espBoxes.Clear();
		}

		public static void Tracers()
		{
			if (GorillaTagger.Instance == null ||
				GorillaTagger.Instance.rightHandTransform == null)
				return;

			HashSet<VRRig> active = GetActiveRigs();

			Vector3 start =
				GorillaTagger.Instance
							 .rightHandTransform
							 .position;

			foreach (VRRig rig in active)
			{
				if (IsLocalRig(rig))
					continue;

				if (!tracerLines.TryGetValue(rig, out LineRenderer line) ||
					line == null)
				{
					GameObject lineObject =
						new GameObject("NotMonk Tracer");

					line =
						lineObject.AddComponent<LineRenderer>();

					line.useWorldSpace = true;
					line.positionCount = 2;
					line.numCapVertices = 2;
					line.numCornerVertices = 2;
					line.startWidth = 0.008f;
					line.endWidth = 0.008f;
					line.material =
						new Material(
							Shader.Find("GUI/Text Shader"));

					tracerLines[rig] = line;
				}

				Color color =
					IsTagged(rig)
						? Color.orange
						: rig.playerColor;

				line.startColor = color;
				line.endColor = color;
				line.SetPosition(0, start);
				line.SetPosition(
					1,
					rig.transform.position +
					Vector3.up * 0.35f);
			}

			List<VRRig> stale = null;

			foreach (KeyValuePair<VRRig, LineRenderer> pair in tracerLines)
			{
				if (pair.Key != null &&
					active.Contains(pair.Key) &&
					!IsLocalRig(pair.Key))
					continue;

				if (pair.Value != null)
					Object.Destroy(pair.Value.gameObject);

				if (stale == null)
					stale = new List<VRRig>();

				stale.Add(pair.Key);
			}

			if (stale != null)
			{
				foreach (VRRig rig in stale)
					tracerLines.Remove(rig);
			}
		}

		public static void DisableTracers()
		{
			foreach (KeyValuePair<VRRig, LineRenderer> pair in tracerLines)
			{
				if (pair.Value != null)
					Object.Destroy(pair.Value.gameObject);
			}

			tracerLines.Clear();
		}

		public static void NameESP()
		{
			Camera camera = Camera.main;

			if (camera == null)
				return;

			HashSet<VRRig> active = GetActiveRigs();

			Vector3 cameraPosition =
				camera.transform.position;

			foreach (VRRig rig in active)
			{
				if (IsLocalRig(rig))
					continue;

				if (!nameTags.TryGetValue(rig, out TextMesh tag) ||
					tag == null)
				{
					GameObject tagObject =
						new GameObject("NotMonk NameTag");

					tag =
						tagObject.AddComponent<TextMesh>();

					tag.fontSize = 64;
					tag.characterSize = 0.035f;
					tag.anchor = TextAnchor.MiddleCenter;
					tag.alignment = TextAlignment.Center;
					tag.color = Color.white;

					Font font =
						Resources.GetBuiltinResource(
							typeof(Font),
							"LegacyRuntime.ttf") as Font;

					if (font != null)
						tag.font = font;

					nameTags[rig] = tag;
				}

				string playerName =
					rig.Creator != null &&
					!string.IsNullOrEmpty(
						rig.Creator.NickName)
						? rig.Creator.NickName
						: "Player";

				float distance =
					Vector3.Distance(
						cameraPosition,
						rig.transform.position);

				tag.text =
					playerName +
					"\n" +
					distance.ToString("F0") +
					"m";

				tag.transform.position =
					rig.transform.position +
					Vector3.up * 2.15f;

				tag.transform.rotation =
					Quaternion.LookRotation(
						tag.transform.position -
						cameraPosition);
			}

			List<VRRig> stale = null;

			foreach (KeyValuePair<VRRig, TextMesh> pair in nameTags)
			{
				if (pair.Key != null &&
					active.Contains(pair.Key) &&
					!IsLocalRig(pair.Key))
					continue;

				if (pair.Value != null)
					Object.Destroy(pair.Value.gameObject);

				if (stale == null)
					stale = new List<VRRig>();

				stale.Add(pair.Key);
			}

			if (stale != null)
			{
				foreach (VRRig rig in stale)
					nameTags.Remove(rig);
			}
		}

		public static void DisableNameESP()
		{
			foreach (KeyValuePair<VRRig, TextMesh> pair in nameTags)
			{
				if (pair.Value != null)
					Object.Destroy(pair.Value.gameObject);
			}

			nameTags.Clear();
		}

		public static void EnableFullbright()
		{
			if (!ambientCaptured)
			{
				previousAmbientMode =
					RenderSettings.ambientMode;

				previousAmbientLight =
					RenderSettings.ambientLight;

				previousFog =
					RenderSettings.fog;

				ambientCaptured = true;
			}

			RenderSettings.ambientMode =
				AmbientMode.Flat;

			RenderSettings.ambientLight =
				Color.white;

			RenderSettings.fog = false;
		}

		public static void DisableFullbright()
		{
			if (!ambientCaptured)
				return;

			RenderSettings.ambientMode =
				previousAmbientMode;

			RenderSettings.ambientLight =
				previousAmbientLight;

			RenderSettings.fog =
				previousFog;

			ambientCaptured = false;
		}

		public static void ApplyFOV()
		{
			Camera camera = Camera.main;

			if (camera == null)
				return;

			if (!fovCaptured)
			{
				previousFov = camera.fieldOfView;
				fovCaptured = true;
			}

			camera.fieldOfView =
				Settings.Visual.fov;
		}

		public static void FOV()
		{
			if (!fovCaptured)
				return;

			Camera camera = Camera.main;

			if (camera != null &&
				!Mathf.Approximately(
					camera.fieldOfView,
					Settings.Visual.fov))
			{
				camera.fieldOfView =
					Settings.Visual.fov;
			}
		}

		public static void RestoreFOV()
		{
			if (fovCaptured && Camera.main != null)
				Camera.main.fieldOfView = previousFov;

			fovCaptured = false;
		}

		public static void EnablePerformanceMode()
		{
			if (!performanceCaptured)
			{
				previousShadows =
					QualitySettings.shadows;

				previousAntiAliasing =
					QualitySettings.antiAliasing;

				previousPixelLightCount =
					QualitySettings.pixelLightCount;

				previousPerformanceFog =
					RenderSettings.fog;

				performanceCaptured = true;
			}

			QualitySettings.shadows =
				ShadowQuality.Disable;

			QualitySettings.antiAliasing = 0;
			QualitySettings.pixelLightCount = 0;

			RenderSettings.fog = false;
		}

		public static void DisablePerformanceMode()
		{
			if (!performanceCaptured)
				return;

			QualitySettings.shadows =
				previousShadows;

			QualitySettings.antiAliasing =
				previousAntiAliasing;

			QualitySettings.pixelLightCount =
				previousPixelLightCount;

			RenderSettings.fog = previousPerformanceFog;

			performanceCaptured = false;
		}

		public static void ChangeSkyTint(bool increment)
		{
			skyTintIndex += increment ? 1 : -1;

			if (skyTintIndex >= skyTintNames.Length)
				skyTintIndex = 0;
			else if (skyTintIndex < 0)
				skyTintIndex = skyTintNames.Length - 1;

			ApplySkyTint();
		}

		public static void ApplySavedSkyTint()
		{
			skyTintIndex =
				Mathf.Clamp(
					skyTintIndex,
					0,
					skyTintNames.Length - 1);

			pendingSkyTint = skyTintIndex > 0;
		}

		public static void ApplySkyTint()
		{
			if (skyTintIndex <= 0)
			{
				ResetSkyTint();

				return;
			}

			Camera camera = Camera.main;

			if (camera == null)
			{
				pendingSkyTint = true;

				return;
			}

			if (!skyCaptured)
			{
				previousSkyFog = RenderSettings.fog;
				previousSkyFogColor = RenderSettings.fogColor;
				previousSkyFogDensity = RenderSettings.fogDensity;
				previousSkyAmbientMode = RenderSettings.ambientMode;
				previousSkyAmbientLight = RenderSettings.ambientLight;
				previousCameraClearFlags = camera.clearFlags;
				previousCameraBackground = camera.backgroundColor;

				skyCaptured = true;
			}

			Color tint =
				skyTintColors[
					Mathf.Clamp(
						skyTintIndex,
						0,
						skyTintColors.Length - 1)];

			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.ExponentialSquared;
			RenderSettings.fogColor = tint;
			RenderSettings.fogDensity = 0.008f;
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight =
				Color.Lerp(tint, Color.white, 0.35f);

			camera.clearFlags = CameraClearFlags.SolidColor;
			camera.backgroundColor = tint;

			pendingSkyTint = false;
		}

		public static void ResetSkyTint()
		{
			if (!skyCaptured)
			{
				pendingSkyTint = false;

				return;
			}

			RenderSettings.fog = previousSkyFog;
			RenderSettings.fogColor = previousSkyFogColor;
			RenderSettings.fogDensity = previousSkyFogDensity;
			RenderSettings.ambientMode = previousSkyAmbientMode;
			RenderSettings.ambientLight = previousSkyAmbientLight;

			Camera camera = Camera.main;

			if (camera != null)
			{
				camera.clearFlags = previousCameraClearFlags;
				camera.backgroundColor = previousCameraBackground;
			}

			skyCaptured = false;
			pendingSkyTint = false;
		}
	}
}