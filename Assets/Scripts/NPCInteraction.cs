using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class NPCInteraction : MonoBehaviour
{
    public string dialogue = "Bonjour voyageur !";

    public GameObject interactionText;
    public TextMeshProUGUI textUI;

    private bool playerNear;

    void Start()
    {
        interactionText.SetActive(false);
    }

    void Update()
    {
        if (playerNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log(dialogue);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            interactionText.SetActive(true);
            textUI.text = "Appuyez sur E pour parler";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            interactionText.SetActive(false);
        }
    }
}