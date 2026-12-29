using HarmonyLib;
using UnityEngine;
using I2.Loc;
using System.Reflection;

namespace ToggleSprintMod;

[HarmonyPatch(typeof(PlayerControlBindingPanel))]
internal class PlayerControlBindingPanelPatch
{
    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    static private void Start_Postfix(PlayerControlBindingPanel __instance)
    {
        var baseButton = __instance.transform.Find("Layout/Table/Col1/Right Remap Control ActionBindingUI (10)");
        if (baseButton != null) {
            var toggleSprintButton = GameObject.Instantiate(baseButton, baseButton.parent);
            AutoAttributeManager.AutoReferenceAllChildren(toggleSprintButton.GetComponentInParent<PlayerControlBindingPanel>().gameObject);

            toggleSprintButton.name = "Toggle Sprint Remap Control ActionBindingUI (" + (baseButton.GetSiblingIndex() + 1).ToString() + ")";
            toggleSprintButton.SetSiblingIndex(baseButton.GetSiblingIndex() + 1);
            toggleSprintButton.GetComponentInChildren<Localize>().Term = "ToggleSprintLocalization";

            var bindingProvider = toggleSprintButton.GetComponent<ActionBindingProvider>();
            bindingProvider.ActionData.actionSetType = ActionSetType.Gameplay;
            bindingProvider.ActionData = ScriptableObject.CreateInstance<PlayerInputActionData>();

            FieldInfo _myName_ref = AccessTools.Field(typeof(PlayerInputActionData), "_myName");
            _myName_ref.SetValue(bindingProvider.ActionData, "ToggleSprint");
        }
    }

    [HarmonyPatch("ResetToDefaultKeyboardMouseBinding")]
    [HarmonyPostfix]
    static private void ResetToDefaultKeyboardMouseBinding_Postfix()
    {
        ToggleSprintActionSet.ResetToDefault();
    }


    [HarmonyPatch("ResetToDefaultControllerBinding")]
    [HarmonyPostfix]
    static private void ResetToDefaultControllerBinding_Postfix()
    {
        ToggleSprintActionSet.ResetToDefault();
    }
}
