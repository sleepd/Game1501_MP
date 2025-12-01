using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput
{
    readonly InputSystem_Actions actions;
    InputAction moveAction;

    public PlayerInput(InputSystem_Actions injectedActions = null, string mapName = "player1")
    {
        actions = injectedActions ?? new InputSystem_Actions();
        UseActionMap(mapName);
    }

    /// <summary>
    /// Switches to the given action map and caches the move action.
    /// </summary>
    public void UseActionMap(string mapName)
    {
        var map = actions.asset.FindActionMap(mapName, throwIfNotFound: true);
        moveAction?.Disable();
        moveAction = map.FindAction("move", throwIfNotFound: true);
        map.Enable();
    }

    public Vector2 Move => moveAction?.ReadValue<Vector2>() ?? Vector2.zero;

    public void Enable()
    {
        moveAction?.Enable();
    }

    public void Disable()
    {
        moveAction?.Disable();
    }

    public void Dispose()
    {
        actions.Dispose();
    }
}
