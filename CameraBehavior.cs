using UnityEngine;

public class CameraBehavior : MonoBehaviour
{
    public GameObject sun;
    public float revolutionSpeed;
    public float minDistance;
    public float movementSpeed;

    private Vector3 startPosition; // keep track of the start pos of the camera
    private Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition;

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
        if (!sun)
            return;

        transform.LookAt(sun.transform);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (targetPosition == startPosition)
            {
                targetPosition = sun.transform.position;
            }
            else
            {
                targetPosition = startPosition;

            }
            transform.RotateAround(sun.transform.position, Vector3.up, revolutionSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPosition) > minDistance)
        {
            if(targetPosition == sun.transform.position)
            {
                transform.RotateAround(sun.transform.position, Vector3.up, revolutionSpeed * Time.deltaTime);
            }
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);
        }
    }
}
