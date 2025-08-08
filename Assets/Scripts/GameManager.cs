using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public enum PlayerTurn { Blue, Green }
    public PlayerTurn currentTurn = PlayerTurn.Blue;

    public DiceRoll blueDice;
    public DiceRoll greenDice;
    public BluePlayer bluePlayer;
    public GreenPlayer greenPlayer;

    public GameObject winPanel;
    public TextMeshProUGUI winText;

    public GameObject blueArrow;  // Blue turn indicator arrow
    public GameObject greenArrow; // Green turn indicator arrow

    public GameObject RollingDiceblue;
    public GameObject RollingDicegreen;

    private int lastRolledNumber = 0;
    private int stepsToMove;

    private int blueTokensFinished = 0;
    private int greenTokensFinished = 0;

    public bool IsWaitingForTokenSelection { get; private set; } = false;

    private void Start()
    {
        SetTurn(PlayerTurn.Blue);
        winPanel.SetActive(false);
    }

    public void SetTurn(PlayerTurn turn)
    {
        currentTurn = turn;
        IsWaitingForTokenSelection = false;
        SetDiceInteractable(true);
        UpdateTurnIndicator();
    }

    private void UpdateTurnIndicator()
    {
        blueArrow.SetActive(currentTurn == PlayerTurn.Blue);
        greenArrow.SetActive(currentTurn == PlayerTurn.Green);
    }

    public void OnDiceRolled(int rolledNumber)
    {
        lastRolledNumber = rolledNumber;
        stepsToMove = rolledNumber;

        if (currentTurn == PlayerTurn.Blue)
        {
            bluePlayer.RequestMove(rolledNumber);
        }
        else
        {
            greenPlayer.RequestMove(rolledNumber);
        }
    }

    public void WaitForTokenSelection()
    {
        IsWaitingForTokenSelection = true;
        SetDiceInteractable(false);
    }

    public void OnTokenSelected(PlayerToken selectedToken)
    {
        if (!IsWaitingForTokenSelection) return;

        IsWaitingForTokenSelection = false;

        if (currentTurn == PlayerTurn.Blue)
        {
            bluePlayer.MoveSelectedToken(stepsToMove);
        }
        else
        {
            greenPlayer.MoveSelectedToken(stepsToMove);
        }
    }

    public void OnPlayerMovementFinished(int lastRolled)
    {
        if (lastRolled == 6)
        {
            StartCoroutine(EnableDiceAfterShortDelay());
        }
        else
        {
            SetTurn(currentTurn == PlayerTurn.Blue ? PlayerTurn.Green : PlayerTurn.Blue);
        }
    }

    private IEnumerator EnableDiceAfterShortDelay()
    {
        yield return new WaitForSeconds(0.5f);
        SetDiceInteractable(true);
    }

    public void SetDiceInteractable(bool interactable)
    {
        blueDice.SetDiceInteractable(interactable && currentTurn == PlayerTurn.Blue);
        greenDice.SetDiceInteractable(interactable && currentTurn == PlayerTurn.Green);
    }

    public void OnTokenReachedEnd(PlayerToken token)
    {
        if (token.tokenTeam == PlayerToken.Team.Blue)
        {
            blueTokensFinished++;
            if (blueTokensFinished >= 2)
            {
                ShowWin("Blue Wins!");
            }
        }
        else if (token.tokenTeam == PlayerToken.Team.Green)
        {
            greenTokensFinished++;
            if (greenTokensFinished >= 2)
            {
                ShowWin("Green Wins!");
            }
        }
    }

    private void ShowWin(string message)
    {
        winText.text = message;
        winPanel.SetActive(true);
        SetDiceInteractable(false);
        blueArrow.SetActive(false);
        greenArrow.SetActive(false);
        RollingDiceblue.SetActive(false);
        RollingDicegreen.SetActive(false);
    }
}
