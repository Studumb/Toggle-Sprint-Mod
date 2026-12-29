using System;
using HarmonyLib;
using InControl;

namespace ToggleSprintMod;

[HarmonyPatch(typeof(PlayerInputBinder))]
internal class PlayerInputBinderPatch
{
    [HarmonyPatch("FindAction")]
    [HarmonyPostfix]
    private static void FindAction_Postfix(ref ActionSetType actionSetType, ref string actionName, ref PlayerAction __result)
    {
        if (actionSetType == ActionSetType.Gameplay && actionName == "ToggleSprint")
            __result = ToggleSprintActionSet.action.GetPlayerActionByName("ToggleSprint");
    }

    [HarmonyPatch("SetDevice")]
    [HarmonyPostfix]
    private static void SetDevice_Postfix(InputDevice device)
    {
        ToggleSprintActionSet.action.Device = device;
    }

    [HarmonyPatch("BindingControl")]
    [HarmonyPostfix]
    private static void BindingControl_Postfix()
    {
        if (ToggleSprintActionSet.action == null)
            ToggleSprintActionSet.Initialize();
    }
}