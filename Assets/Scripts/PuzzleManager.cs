using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public GameObject puzzlePanel;
    public PuzzlePiece[] pieces;

    private bool completed = false;

    public bool PuzzleCompleted => completed;

    public void CheckPuzzle()
    {
        if (completed)
            return;

        foreach (PuzzlePiece piece in pieces)
        {
            if (!piece.IsPlaced)
                return;
        }

        completed = true;

        foreach (PuzzlePiece piece in pieces)
        {
            piece.DisableDrag();
        }

        Invoke(nameof(PanelClose), 2f);
    }

    void PanelClose()
    {
        puzzlePanel.SetActive(false);
    }
}