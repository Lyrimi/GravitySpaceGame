using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] int _value = 1;

    public int Value { get { return _value; }}

	void OnTriggerEnter2D(Collider2D collision)
	{
		transform.parent.GetComponent<CollectibleManager>().CollectibleCollected(Value);
		Destroy(gameObject);
	}
}
