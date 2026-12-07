using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Selectable))]
[Serializable]
//base class that each piece can inherit from
public abstract class BoardPiece : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    
    public static List<BoardPiece> AllPieces = new List<BoardPiece>();

    // Uncomment this function if we want to be able to issue movements to each piece using WASD; consuming their action, rather than moving on their own using the Command Button
    //
    protected virtual void Awake()
    {
        moveAction = new UnityEngine.InputSystem.InputAction("Board Move", UnityEngine.InputSystem.InputActionType.Value, expectedControlType: "Vector2");
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        endTurnAction = new UnityEngine.InputSystem.InputAction("End Turn", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/e");
        moveAction.performed += OnMove;
        endTurnAction.performed += OnEndTurn;
    }
    //

    protected virtual void OnMove(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (control != Team.Player || health <= 0 || !isSelected) return;
        Vector2 direction = context.ReadValue<Vector2>();
        if (direction.sqrMagnitude < 0.1f) return;
        int x = xLoc + System.Math.Sign(direction.x);
        int y = yLoc - System.Math.Sign(direction.y);
        if (Manager != null) Manager.IssueMove(this, x, y);
        else Move(x, y);
    }
    protected virtual void OnEndTurn(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {

    }
    protected virtual void OnEnable()
    {
    if (!AllPieces.Contains(this))

    {
        AllPieces.Add(this);
    }

        moveAction?.Enable();
        endTurnAction?.Enable();
    }

    protected virtual void OnDisable()
    {
        moveAction?.Disable();
        endTurnAction?.Disable();
        AllPieces.Remove(this);
    }
    //
    private void OnDestroy()
    {
        moveAction?.Dispose();
        endTurnAction?.Dispose();
    }
    public BoardPos GetPos()
    {
        return (GetX()-1, GetY()-1, control);
    }

    protected UnityEngine.InputSystem.InputAction moveAction;
    protected UnityEngine.InputSystem.InputAction endTurnAction;

    [Header("Piece Stats")]
    public int health = 10;
    public int dmg = 1;
    public abstract string className { get; set; }

    [Header("Piece Settings")]
    public Team control = Team.None;
    public BoardPiece targetPiece = null;
    public int xLoc = 0;
    public int yLoc = 0;
    public bool isSelected;

    private RectTransform rect;
    private int unitSize = 25;
    private Selectable selectable;
    [SerializeField] private string pieceId;
    private Image pieceColor;
    
    public string PieceId => string.IsNullOrEmpty(pieceId) ? GetEntityId().ToString() : pieceId;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rect = GetComponent<RectTransform>();
        selectable = GetComponent<Selectable>();

        pieceColor = GetComponentInChildren<Image>();
        selectable.targetGraphic = pieceColor;

    }

    // Update is called once per frame
    void Update()
    {
        if (rect != null)
            rect.anchoredPosition = new Vector2((xLoc - 1) * unitSize, -((yLoc - 1) * unitSize));
        if (Manager == null) Logic();
        xLoc = Mathf.Clamp(xLoc, 1, 8);
        yLoc = Mathf.Clamp(yLoc, 1, 8);

        switch (control)
        {
            case Team.None:
                pieceColor.color = GameManager.instance.defaultColor;
                break;
            case Team.Player:
                pieceColor.color = GameManager.instance.playerColor;
                break;
            case Team.AI:
                pieceColor.color = GameManager.instance.enemyColor;
                break;
            case Team.Rogue:
                pieceColor.color = GameManager.instance.rogueColor;
                break;
        }
    }


    public void OnSelect(BaseEventData eventData)
    {
        isSelected = true;
        PieceInspector.instance.SelectPiece(this);
    }
    public void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
    }
    public GameManager Manager => GameManager.instance != null &&
        GameManager.instance.gameObject.scene == gameObject.scene &&
        GameManager.instance.pieces.Contains(this) ? GameManager.instance : null;

    public bool CanMove(int x, int y)
    {
        if (x < 1 || x > 8 || y < 1 || y > 8) return false;
        if (Manager != null) return Manager.GetBoard().IsLegal(new BoardPos(x - 1, y - 1, Team.None));
        foreach (BoardPiece piece in AllPieces)
            if (piece != null && piece != this && piece.gameObject.activeInHierarchy && piece.health > 0 &&
                piece.xLoc == x && piece.yLoc == y) return false;
        return true;
    }
    public virtual void Logic() { }
    public virtual void Attack(BoardPiece enemy)
    {
        if (enemy == null || enemy.health <= 0 || enemy.control == control) return;
        if (Manager != null) { Manager.TryDamage(this, enemy, dmg); return; }
        enemy.health = Mathf.Max(0, enemy.health - dmg);

        if (enemy.health == 0)
        {
            PieceMoraleAgent.PublishCapture(new CaptureEvent(0, enemy, control));
            enemy.gameObject.SetActive(false);
            Destroy(enemy.gameObject);
        }
    }

    public void Move(int x, int y)
    {
        if (Manager != null) { Manager.TryMove(this, x, y); return; }
        if (!CanMove(x, y)) return;
        xLoc = x;
        yLoc = y;
    }
    public int GetX() { return xLoc; }
    public int GetY() { return yLoc; }
    public virtual void Advance()
    {
        if (Manager != null && !Manager.IsDispatching) { Manager.IssueOrder(this); return; }
        if (targetPiece == null) return;
        int nextX = xLoc + System.Math.Sign(targetPiece.GetX() - xLoc);
        int nextY = yLoc + System.Math.Sign(targetPiece.GetY() - yLoc);
        Move(nextX, nextY);
    }
}
