using HarmonyLib;

namespace ToggleSprintMod;

[HarmonyPatch(typeof(SaveManager))]
internal class SaveManagerPatch
{
    [HarmonyPatch("SaveInputBinding")]
    [HarmonyPostfix]
    private static void SaveInputBinding_Postfix()
    {
        ToggleSprintActionSet.SavePrefs();
    }
}