using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// A mettre sur le GameObject du coffre (rpgpp_lt_box_wood_01)
// Necessite un Collider en mode "Is Trigger" pour detecter le joueur
// Utilise le nouveau Input System (Keyboard.current) - compatible avec Player Input
[RequireComponent(typeof(Collider))]
public class ChestInteractable : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float holdDuration = 1.5f;
    [SerializeField] private float releaseDrainSpeed = 2f;

    [Header("Ouverture")]
    [SerializeField] private bool playOpenAnimation = true;
    [SerializeField] private float openScaleBounce = 1.15f;
    [SerializeField] private float openDuration = 0.25f;

    [Header("Audio")]
    [SerializeField] private AudioClip openSound;
    [SerializeField][Range(0f, 1f)] private float openSoundVolume = 0.5f;

    [Header("Ramassage")]
    [SerializeField] private bool destroyAfterOpen = false;
    [SerializeField] private int goldReward = 10;

    [Header("UI")]
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private Image fillImage;

    private bool playerInRange = false;
    private bool isOpen = false;
    private float holdTimer = 0f;
    private Vector3 initialScale;

    private AudioSource audioSource;

    private void Awake()
    {
        initialScale = transform.localScale;

        // Force le collider en trigger
        GetComponent<Collider>().isTrigger = true;

        // Création automatique de l'AudioSource
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        if (fillImage != null)
            fillImage.fillAmount = 0f;
    }

    private void Update()
    {
        if (!playerInRange || isOpen) return;

        bool holding = Keyboard.current != null && Keyboard.current.eKey.isPressed;

        if (holding)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
            {
                OpenChest();
                return;
            }
        }
        else
        {
            holdTimer -= Time.deltaTime * releaseDrainSpeed;
            holdTimer = Mathf.Max(0f, holdTimer);
        }

        if (fillImage != null)
            fillImage.fillAmount = holdTimer / holdDuration;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag) && !isOpen)
        {
            playerInRange = true;

            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
            holdTimer = 0f;

            if (fillImage != null)
                fillImage.fillAmount = 0f;

            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }

    private void OpenChest()
    {
        isOpen = true;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        // Son d'ouverture
        if (openSound != null)
        {
            audioSource.PlayOneShot(openSound, openSoundVolume);
        }

        // --- ENVOI DE L'OR AU JOUEUR (Recherche directe du script) ---
        PlayerInventory playerInventory = FindFirstObjectByType<PlayerInventory>();
        if (playerInventory != null)
        {
            playerInventory.AddGold(goldReward);
        }
        else
        {
            Debug.LogError("[ERREUR COFFRE] Impossible de trouver le script 'PlayerInventory' dans la scène !");
        }

        // Récompense dans la console
        Debug.Log($"Coffre ouvert ! +{goldReward} or");

        if (playOpenAnimation)
            StartCoroutine(BounceOpen());
        else if (destroyAfterOpen)
            Destroy(gameObject);
    }

    private System.Collections.IEnumerator BounceOpen()
    {
        float elapsed = 0f;
        Vector3 targetScale = initialScale * openScaleBounce;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(initialScale, targetScale, elapsed / openDuration);
            yield return null;
        }

        elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(targetScale, initialScale, elapsed / openDuration);
            yield return null;
        }

        transform.localScale = initialScale;

        if (destroyAfterOpen)
            Destroy(gameObject);
    }
}