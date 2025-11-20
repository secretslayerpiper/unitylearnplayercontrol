using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 9.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Move the vechicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}
