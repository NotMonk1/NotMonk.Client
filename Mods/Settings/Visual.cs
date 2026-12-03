using NotMonk_Client.Classes;
using UnityEngine;

namespace NotMonk_Client.Mods.Settings;

public class Visual
{
	private static readonly string[] fovNames =
	[
		"60",
		"70",
		"80",
		"90",
		"100",
		"110",
	];

	private static readonly float[] fovValues =
	[
		60f,
		70f,
		80f,
		90f,
		100f,
		110f,
	];

	[SavedSetting(OnLoaded = nameof(ApplySavedFOV))]
	public static int fovIndex = 0;

	public static float fov = 60f;

	public static string FOVName =>
		fovNames[
			Mathf.Clamp(
				fovIndex,
				0,
				fovNames.Length - 1)];

	public static void ChangeFOV(
		bool increment)
	{
		fovIndex +=
			increment
				? 1
				: -1;

		if (fovIndex >= fovNames.Length)
			fovIndex = 0;
		else if (fovIndex < 0)
			fovIndex = fovNames.Length - 1;

		ApplySavedFOV();
	}

	public static void ApplySavedFOV()
	{
		fovIndex =
			Mathf.Clamp(
				fovIndex,
				0,
				fovValues.Length - 1);

		fov =
			fovValues[fovIndex];
	}
}
