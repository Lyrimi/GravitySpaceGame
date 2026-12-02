using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class Lerp : MonoBehaviour
{

    [SerializeField] Transform target;
    [SerializeField] private float smoothTime;
    private Vector3 velocity = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = Vector3.SmoothDamp(transform.position, target.position, ref velocity, smoothTime);
        pos.z = transform.position.z;
        transform.position = pos;
    }
}
