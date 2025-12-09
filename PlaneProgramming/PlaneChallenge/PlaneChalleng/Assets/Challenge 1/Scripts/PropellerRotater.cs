using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    // Speed of rotation (degrees per second)
    public float rotationSpeed = 500f;

    void Update()
    {
        // Rotate around the local Z-axis (adjust axis depending on your model)
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }
}
