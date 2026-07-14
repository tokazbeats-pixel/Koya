using UnityEngine;

public class WaterScroll : MonoBehaviour
{
    public float speed = 0.02f;

    private Renderer rend;
    private Vector2 offset;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        offset += new Vector2(speed, speed) * Time.deltaTime;
        rend.material.mainTextureOffset = offset;
    }
}