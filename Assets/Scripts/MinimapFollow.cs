using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [Header("Glisse ton joueur Koya ici :")]
    public Transform player;
    public float height = 20f;

    void LateUpdate()
    {
        if (player != null)
        {
            // Suit la position du joueur mais garde une rotation fixe vers le bas
            transform.position = new Vector3(player.position.x, player.position.y + height, player.position.z);
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }
}