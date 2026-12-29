using HarmonyLib;
using System.Reflection;
using System.Reflection.Emit;
using System.Collections.Generic;

namespace ToggleSprintMod;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch {
    static readonly MethodInfo get_actions = AccessTools.Method(typeof(Player), "get_actions");
    static readonly FieldInfo Dodge = AccessTools.Field(typeof(PlayerGamePlayActionSet), "Dodge");
    static readonly MethodInfo get_IsPressed = AccessTools.Method(typeof(InControl.OneAxisInputControl), "get_IsPressed");
    static readonly MethodInfo extraSprintHandler = AccessTools.Method(typeof(PlayerPatch), "ExtraSprintHandler");

    static bool ExtraSprintHandler(InControl.OneAxisInputControl arg)
    {
        return arg.IsPressed || ToggleSprintActionSet.sprintToggled;
    }

    [HarmonyPatch("RunningCheck")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> RunningCheck_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codeMatcher = new CodeMatcher(instructions);
        codeMatcher.MatchForward(true, [
            new CodeMatch(OpCodes.Call, get_actions),
            new CodeMatch(OpCodes.Ldfld, Dodge),
            new CodeMatch(OpCodes.Callvirt, get_IsPressed)])
        .ThrowIfInvalid("Could not find the given instructions")
        .Repeat(
            matcher => matcher.SetAndAdvance(OpCodes.Call, extraSprintHandler)
        );
        
        return codeMatcher.InstructionEnumeration();
    }
}