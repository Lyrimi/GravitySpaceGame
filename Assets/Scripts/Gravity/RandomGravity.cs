using UnityEngine;

public class RandomGravity : MonoBehaviour
{
    float nextChange = 1;
    [SerializeField] float maxTime = 0;
    [SerializeField] float minTime = 1;
    [SerializeField] float maxStrength = 9.8f;
    [SerializeField] float minStrength = 9.8f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (nextChange < 0)
        {
            Physics2D.gravity = Random.onUnitCircle * Random.Range(minStrength, maxStrength);
            nextChange = Random.Range(minTime, maxTime);
        }
        else
        {
            nextChange -= Time.deltaTime;
        }
    }
}
