using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPiece : BoardPiece
{
    public override string className { get; set; } = "Player Controller";

    protected override void OnEndTurn(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (control == Team.Player && Manager != null && Manager.player == this) Manager.EndPlayerTurn();
    }

    // Comment this function if we want to have each of the player's piece movements controllable using WASD; Having both uncommented would be redundant
    /*
    private void Awake()
    {
        moveAction = new UnityEngine.InputSystem.InputAction("Board Move", UnityEngine.InputSystem.InputActionType.Value, expectedControlType: "Vector2");
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        endTurnAction = new UnityEngine.InputSystem.InputAction("End Turn", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/e");
        moveAction.performed += OnMove;
        endTurnAction.performed += OnEndTurn;
    }
    */
    public override void Logic() { }
}
