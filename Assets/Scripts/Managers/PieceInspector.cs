using UnityEngine;
using TMPro;
public class PieceInspector : MonoBehaviour
{
    public static PieceInspector instance;

    [SerializeField] private BoardPiece selectedPiece;
    private PieceMoraleAgent pieceMoraleAgent;

    private Team pieceFaction;
    private int pieceHP;
    private int pieceATK;
    private int pieceMorale;

    private TextMeshProUGUI displayText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        displayText = GetComponentInChildren<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if(selectedPiece ==  null) return;

        pieceFaction = selectedPiece.control;
        pieceHP = selectedPiece.health;
        pieceATK = selectedPiece.dmg;

        if (pieceMoraleAgent == null) return;
        pieceMorale = pieceMoraleAgent.Morale;

        Display();
    }
    private void Display()
    {
        if(displayText == null) return;

        displayText.text = $"Selected Piece:\r\n{selectedPiece.className}\r\n\r\nFaction:{pieceFaction.ToString()} \r\n\r\nHP:{pieceHP}\r\n\r\nATK:{pieceATK}\r\n\r\nMorale:{pieceMorale}";
    }
    public void SelectPiece(BoardPiece piece)
    {
        selectedPiece = piece;
        pieceMoraleAgent = piece.GetComponent<PieceMoraleAgent>();
    }

    public void CommandSelected()
    {
        Debug.Log("Commanding");
        GameManager.instance.IssueOrder(selectedPiece);
    }
}
