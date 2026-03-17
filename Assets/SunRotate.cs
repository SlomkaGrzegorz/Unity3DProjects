using UnityEngine;

public class SunRotate : MonoBehaviour
{
    public float speedRotate = 3.0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, speedRotate * Time.deltaTime);
    }
}
