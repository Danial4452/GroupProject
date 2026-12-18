using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class GameplayLocks
{
    static readonly HashSet<string> Reasons = new HashSet<string>();

    public static bool IsPaused { get; private set; }

    public static bool Blocked => IsPaused || Reasons.Count > 0;

    public static void Set(string reason, bool held)
    {
        if (string.IsNullOrEmpty(reason)) return;

        if (held) Reasons.Add(reason);
        else Reasons.Remove(reason);
    }

    public static void Set(Object owner, bool held)
    {
        if (owner == null) return;
        Set("object:" + owner.GetEntityId().GetHashCode(), held);
    }

    public static void ClearAll()
    {
        Reasons.Clear();
        IsPaused = false;
        Time.timeScale = 1f;
    }

    public static bool IsBlockedExcept(string reason)
    {
        if (IsPaused) return true;

        foreach (string held in Reasons)
        {
            if (held != reason) return true;
        }

        return false;
    }

    public static bool IsBlockedExcept(Object owner)
    {
        return owner == null || IsBlockedExcept("object:" + owner.GetEntityId().GetHashCode());
    }

    public static void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }
}

public static class GameplayInput
{
    public static float MoveAxis()
    {
        float keyboard = 0f;
        Keyboard keys = Keyboard.current;
        if (keys != null)
        {
            if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) keyboard -= 1f;
            if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) keyboard += 1f;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null)
        {
            float stick = pad.leftStick.x.ReadValue();
            if (Mathf.Abs(stick) > 0.2f) return Mathf.Clamp(stick, -1f, 1f);
        }

        return Mathf.Clamp(keyboard, -1f, 1f);
    }

    public static bool JumpPressed()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) return true;
        Gamepad pad = Gamepad.current;
        return pad != null && pad.buttonSouth.wasPressedThisFrame;
    }

    public static bool InteractPressed()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) return true;
        Gamepad pad = Gamepad.current;
        return pad != null && pad.buttonWest.wasPressedThisFrame;
    }

    public static bool ShopPressed()
    {
        if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame) return true;
        Gamepad pad = Gamepad.current;
        return pad != null && pad.buttonNorth.wasPressedThisFrame;
    }

    public static bool PausePressed()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) return true;
        Gamepad pad = Gamepad.current;
        return pad != null && pad.startButton.wasPressedThisFrame;
    }
}

public static class InteractPrompt
{
    static readonly HashSet<int> Nearby = new HashSet<int>();

    public static bool Visible => Nearby.Count > 0;

    public static void Report(Object owner, bool isNearby)
    {
        if (owner == null) return;

        int id = owner.GetEntityId().GetHashCode();
        if (isNearby) Nearby.Add(id);
        else Nearby.Remove(id);
    }

    public static void Clear(Object owner)
    {
        if (owner == null) return;
        Nearby.Remove(owner.GetEntityId().GetHashCode());
    }
}
