using UnityEngine;

// All planets and the Sun rotate at a continuous and smooth speed
public class SpinBehavior : MonoBehaviour
{
    public Vector3 rotationSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime); // rotates per second
    }
}
