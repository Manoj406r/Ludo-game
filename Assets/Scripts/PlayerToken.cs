using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerToken : MonoBehaviour
{
    public enum Team { Blue, Green }
    public Team tokenTeam;

    public List<Transform> pathPoints;
    public int startIndex = 0;
    public Transform homePosition;

    public float moveSpeed = 2f;
    public float returnSpeed = 10f;
    public float delayBetweenSteps = 0.2f;

    // Audio sources for different sounds
    public AudioSource moveSound;          // Sound for each movement step
    public AudioSource captureSound;       // Sound when capturing an opponent token
    public AudioSource enterBoardSound;    // Sound when entering the board (on 6)
    public AudioSource reachedEndSound;    // New sound for reaching last point

    private int currentRelativeIndex = -1;
    private bool isMoving = false;
    private bool hasEnteredBoard = false;

    public bool IsMoving => isMoving;
    public bool HasEnteredBoard => hasEnteredBoard;
    public int CurrentPositionIndex => currentRelativeIndex;

    public delegate void TokenSelectedDelegate(PlayerToken token);
    public event TokenSelectedDelegate OnTokenSelected;

    public GameManager gameManager;

    private Camera mainCamera;

    private void Awake()
    {
        if (GetComponent<Collider>() == null)
            gameObject.AddComponent<BoxCollider>();
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        // Mobile touch input support
        if (Input.touchCount > 0 && !isMoving)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Ended)
            {
                Ray ray = mainCamera.ScreenPointToRay(touch.position);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider == GetComponent<Collider>())
                    {
                        OnTokenClicked();
                    }
                }
            }
        }
    }

    private void OnTokenClicked()
    {
        if (!isMoving)
        {
            OnTokenSelected?.Invoke(this);
        }
    }

    private void OnMouseDown()
    {
        OnTokenClicked();
    }

    private int GetAbsoluteIndex(int relativeIndex)
    {
        int totalPoints = pathPoints.Count;
        return (startIndex + relativeIndex) % totalPoints;
    }

    private Vector3 GetPositionAtRelativeIndex(int relativeIndex)
    {
        int absIndex = GetAbsoluteIndex(relativeIndex);
        return pathPoints[absIndex].position;
    }

    public IEnumerator MoveSteps(int steps)
    {
        if (isMoving) yield break;

        // Handle entering the board
        if (!hasEnteredBoard)
        {
            if (steps == 6)
            {
                currentRelativeIndex = 0;
                transform.position = GetPositionAtRelativeIndex(currentRelativeIndex);
                hasEnteredBoard = true;

                // Play enter board sound
                if (enterBoardSound != null)
                    enterBoardSound.Play();

                CheckForCapture();
            }
            yield break;
        }

        isMoving = true;

        for (int i = 0; i < steps; i++)
        {
            currentRelativeIndex++;
            if (currentRelativeIndex >= pathPoints.Count)
                currentRelativeIndex = 0;

            Vector3 nextPos = GetPositionAtRelativeIndex(currentRelativeIndex);

            // Play move sound
            if (moveSound != null)
                moveSound.Play();

            yield return MoveToPosition(nextPos);
            yield return new WaitForSeconds(delayBetweenSteps);
        }

        isMoving = false;

        CheckForCapture();

        // Play reached end sound and notify game manager if last point reached
        if (currentRelativeIndex >= pathPoints.Count - 1)
        {
            if (reachedEndSound != null)
                reachedEndSound.Play();

            gameManager.OnTokenReachedEnd(this);
        }
    }

    private IEnumerator MoveToPosition(Vector3 target, float speed)
    {
        target.z = transform.position.z;

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * speed);
            yield return null;
        }
        transform.position = target;
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
        return MoveToPosition(target, moveSpeed);
    }

    public IEnumerator ReturnToHomeRoutine()
    {
        if (!hasEnteredBoard) yield break;

        isMoving = true;
        gameManager?.SetDiceInteractable(false);

        while (currentRelativeIndex > 0)
        {
            currentRelativeIndex--;
            Vector3 targetPos = GetPositionAtRelativeIndex(currentRelativeIndex);

            yield return MoveToPosition(targetPos, returnSpeed);
            yield return new WaitForSeconds(delayBetweenSteps / 2f);
        }

        if (homePosition != null)
        {
            yield return MoveToPosition(homePosition.position, returnSpeed);
        }

        currentRelativeIndex = -1;
        hasEnteredBoard = false;
        isMoving = false;

        gameManager?.SetDiceInteractable(true);

        
    }

    public void ResetToken()
    {
        currentRelativeIndex = -1;
        hasEnteredBoard = false;

        if (homePosition != null)
        {
            transform.position = homePosition.position;
        }
    }

    private void CheckForCapture()
    {
        PlayerToken[] allTokens = FindObjectsOfType<PlayerToken>();
        float captureThreshold = 0.1f;

        foreach (PlayerToken other in allTokens)
        {
            if (other == this || !other.HasEnteredBoard || other.IsMoving) continue;
            if (other.tokenTeam == this.tokenTeam) continue;

            if (Vector3.Distance(transform.position, other.transform.position) < captureThreshold)
            {
                // Start sending the captured token back home
                other.StartCoroutine(other.ReturnToHomeRoutine());

                // Play capture sound on capturing an opponent token
                if (captureSound != null)
                    captureSound.Play();
            }
        }
    }

    public bool CanMove(int steps)
    {
        if (!hasEnteredBoard)
            return steps == 6;

        return true;
    }
}
