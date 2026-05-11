using UnityEngine;

public class ColorEffect : MonoBehaviour
{
    public Color color1;
    public Color color2;
    public float speed;
    private Renderer meshRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float step = Mathf.PingPong(Time.time * speed, 1);
        meshRenderer.material.color = Color.Lerp(color1, color2, step);
    }
}
