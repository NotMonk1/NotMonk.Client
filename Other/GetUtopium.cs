using BepInEx.Logging;
using UnityEngine;

public static class GetUtopium
{
    public static Font Utopium { get; private set; }
    internal static ManualLogSource Logger;

    public static void Load()
    {
        foreach (Font font in Resources.FindObjectsOfTypeAll<Font>())
        {
            if (font.name.Contains("Utopium",
                    System.StringComparison.OrdinalIgnoreCase))
            {
                Utopium = font;
                Logger?.LogInfo("Found font: " + font.name);
                break;
            }
        }
    }
}