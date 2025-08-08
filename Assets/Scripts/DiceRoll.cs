using UnityEngine;
using System.Collections;

public class DiceRoll : MonoBehaviour
{
    [Header("Dice Sprites")]
    [SerializeField] private Sprite[] diceFaceSprites;

    [Header("Sprite Renderers")]
    [SerializeField] private SpriteRenderer resultSpriteRenderer;
    [SerializeField] private SpriteRenderer rollingAnimationRenderer;

    [Header("Rolling Settings")]
    [SerializeField] private float rollAnimationTime = 0.8f;
    [SerializeField] private AudioSource diceRollSound;

    [SerializeField] private GameManager gameManager;

    [HideInInspector] public int lastRolledNumber = 0;

    private bool isRolling = false;
    private bool isInteractable = true;

    private Collider diceCollider;

    private void Awake()
    {
        diceCollider = GetComponent<Collider>();

        // Add a BoxCollider if one isn't attached
        if (diceCollider == null)
        {
            diceCollider = gameObject.AddComponent<BoxCollider>();
        }
    }

    private void Update()
    {
        // Mobile touch input support
        if (Input.touchCount > 0 && !isRolling && isInteractable)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Ended)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider == diceCollider)
                    {
                        OnDiceClicked();
                    }
                }
            }
        }
    }

    private void OnDiceClicked()
    {
        if (isRolling || !isInteractable) return;

        isRolling = true;
        isInteractable = false;

        if (diceCollider != null)
            diceCollider.enabled = false;

        StartCoroutine(RollDice());
    }

    private void OnMouseDown()
    {
        OnDiceClicked();
    }

    public void SetDiceInteractable(bool value)
    {
        isInteractable = value;

        if (diceCollider != null)
            diceCollider.enabled = value;
    }

    private IEnumerator RollDice()
    {
        if (diceRollSound != null)
            diceRollSound.Play();

        resultSpriteRenderer.gameObject.SetActive(false);
        rollingAnimationRenderer.gameObject.SetActive(true);

        yield return new WaitForSeconds(rollAnimationTime);

        int diceValue = Random.Range(1, 7);
        lastRolledNumber = diceValue;

        resultSpriteRenderer.sprite = diceFaceSprites[diceValue - 1];
        resultSpriteRenderer.gameObject.SetActive(true);
        rollingAnimationRenderer.gameObject.SetActive(false);

        isRolling = false;

        gameManager.OnDiceRolled(diceValue);
    }
}
