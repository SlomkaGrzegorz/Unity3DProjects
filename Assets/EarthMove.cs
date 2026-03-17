using UnityEngine;

public class EarthMove : MonoBehaviour
{

    public float speedRotate = 45.0f;
    public float speedOrbit = 25.0f;

    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(Vector3.up, speedRotate * Time.deltaTime);
        transform.RotateAround(new Vector3(0,0,0), Vector3.up, speedOrbit * Time.deltaTime);
    }
}
