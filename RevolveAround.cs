using UnityEngine;

// Enables planets to orbit the sun
public class RevolveAround : MonoBehaviour
{
    public GameObject sun;
    public float orbitSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!sun)
        {
            sun = GameObject.FindGameObjectWithTag("Sun"); // find the object tagged "Sun"

            if (!sun)
            {
                Debug.LogWarning("Either change the Sun's tag or assign it in the inspector!");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!sun)
            return; // don't do anything

        // rotate the object around the sun using the given degrees/second
        transform.RotateAround(sun.transform.position, Vector3.up, orbitSpeed * Time.deltaTime);
    }
}
