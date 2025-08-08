using UnityEngine;
using System.Collections;

public class GreenPlayer : MonoBehaviour
{
    public PlayerToken token1;
    public PlayerToken token2;
    public GameManager gameManager;

    private PlayerToken selectedToken;
    private bool isAnyTokenMoving => token1.IsMoving || token2.IsMoving;

    private void Start()
    {
        token1.gameManager = gameManager;
        token2.gameManager = gameManager;

        token1.OnTokenSelected += OnTokenSelected;
        token2.OnTokenSelected += OnTokenSelected;
    }

    private void OnDestroy()
    {
        token1.OnTokenSelected -= OnTokenSelected;
        token2.OnTokenSelected -= OnTokenSelected;
    }

    private void OnTokenSelected(PlayerToken token)
    {
        if (isAnyTokenMoving) return;

        if (gameManager.IsWaitingForTokenSelection && gameManager.currentTurn == GameManager.PlayerTurn.Green)
        {
            selectedToken = token;
            gameManager.OnTokenSelected(token);
        }
    }

    public void RequestMove(int steps)
    {
        if (isAnyTokenMoving || steps == 0)
        {
            gameManager.OnPlayerMovementFinished(steps);
            return;
        }

        bool token1CanMove = CanTokenMove(token1, steps);
        bool token2CanMove = CanTokenMove(token2, steps);

        if (token1CanMove && !token2CanMove)
        {
            StartCoroutine(MoveToken(token1, steps));
        }
        else if (!token1CanMove && token2CanMove)
        {
            StartCoroutine(MoveToken(token2, steps));
        }
        else if (token1CanMove && token2CanMove)
        {
            gameManager.WaitForTokenSelection();
        }
        else
        {
            gameManager.OnPlayerMovementFinished(steps);
        }
    }

    private bool CanTokenMove(PlayerToken token, int steps)
    {
        if (!token.HasEnteredBoard)
            return steps == 6;

        return token.CurrentPositionIndex + steps < token.pathPoints.Count;
    }

    public void MoveSelectedToken(int steps)
    {
        if (selectedToken != null)
        {
            StartCoroutine(MoveToken(selectedToken, steps));
            selectedToken = null;
        }
    }

    private IEnumerator MoveToken(PlayerToken token, int steps)
    {
        yield return token.MoveSteps(steps);
        gameManager.OnPlayerMovementFinished(steps);
    }
}
