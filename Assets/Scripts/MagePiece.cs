using UnityEngine;

public class MagePiece : BoardPiece
{
    public override string className { get; set; } = "Mage Piece";
    public int range = 3;
    public float distance = 0;
    private MageAgent mageAgent;

    protected override void Awake()
    {
        base.Awake();
        mageAgent = GetComponent<MageAgent>();
    }
    public override void Logic() { }

    public override void Advance()
    {
        if (Manager != null && Manager.ActingPiece != this) { Manager.IssueOrder(this); return; }
        if (mageAgent != null) mageAgent.TakeTurn();
    }
}
