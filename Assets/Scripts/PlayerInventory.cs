using UnityEngine;
using TMPro; // Obligatoire pour utiliser TextMeshPro

public class PlayerInventory : MonoBehaviour
{
    public int goldCount = 0;
    
    [Header("Glisse le 'Text (TMP)' ici :")]
    public TextMeshProUGUI goldText;

    void Start()
    {
        UpdateGoldUI();
    }

    // On utilise Update pour s'assurer que l'UI affiche TOUJOURS la bonne valeur en temps réel
    void Update()
    {
        UpdateGoldUI();
    }

    public void AddGold(int amount)
    {
        goldCount += amount;
        // Ce message va nous dire précisément quel objet reçoit l'or dans la console !
        Debug.Log($"[INVENTAIRE] L'objet '{gameObject.name}' vient de recevoir {amount} or. Nouveau total : {goldCount}");
        UpdateGoldUI();
    }

    private void UpdateGoldUI()
    {
        if (goldText != null)
        {
            goldText.text = goldCount.ToString();
        }
    }
}