using InControl;
using UnityEngine;

namespace ToggleSprintMod;

internal class ToggleSprintActionSet : PlayerActionSet
{
    public static bool sprintToggled;
    public static ToggleSprintActionSet action;
    public PlayerAction toggleSprint;
    
    private ToggleSprintActionSet()
    {
        toggleSprint = CreatePlayerAction("ToggleSprint");
        toggleSprint.AddDefaultBinding(Key.V);
        toggleSprint.AddDefaultBinding(InputControlType.LeftStickButton);
    }

    public static void Initialize()
    {
        action ??= new ToggleSprintActionSet();
        sprintToggled = false;
        LoadPrefs();

        InputManager.OnUpdate -= Update;
        InputManager.OnUpdate += Update;
    }

    private static void Update(ulong updateTick, float deltaTime)
    {
        if (action.toggleSprint.WasPressed)
            sprintToggled = !sprintToggled;
    }

    private static void LoadPrefs()
    {
        var data = PlayerPrefs.GetString("ToggleSprintKey");
        if (data != null)
            action.Load(data);
    }
    public static void SavePrefs()
    {
        var data = action.Save();
        PlayerPrefs.SetString("ToggleSprintKey", data);
    }

    public static void ResetToDefault()
    {
        action.Reset();
        SavePrefs();
    }
}