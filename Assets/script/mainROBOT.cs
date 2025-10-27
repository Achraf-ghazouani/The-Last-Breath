using UnityEngine;

public class mainROBOT : MonoBehaviour
{
    public float floatAmplitude = 0.5f; // Amplitude of the floating motion
    public float floatFrequency = 1f; // Frequency of the floating motion

    private Vector3 startPosition;

    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position; // Store the initial position
    }

    // Update is called once per frame
    void Update()
    {
        Float();
    }

    void Float()
    {
        // Calculate the new Y position using a sine wave
        float newY = startPosition.y + Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;

        // Apply the new position to the object
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
}