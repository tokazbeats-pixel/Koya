using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    [Header("Glisse l'objet 'Panel' ici :")]
    public GameObject inventoryPanel;

    void Update()
    {
        // On vérifie que la touche TAB est pressée
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            // Sécurité : évite de faire planter le jeu si la case est vide dans l'inspecteur
            if (inventoryPanel == null)
            {
                Debug.LogError("Oups ! Tu as oublié de glisser le 'Panel' dans la case 'Inventory Panel' sur l'inspecteur de cet objet !");
                return;
            }

            // Alterne l'affichage de l'inventaire
            bool isCurrentlyActive = inventoryPanel.activeSelf;
            inventoryPanel.SetActive(!isCurrentlyActive);

            // Gère la souris pour pouvoir cliquer sur les objets de l'inventaire
            if (!isCurrentlyActive) // On vient d'ouvrir l'inventaire
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else // On vient de fermer l'inventaire
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}