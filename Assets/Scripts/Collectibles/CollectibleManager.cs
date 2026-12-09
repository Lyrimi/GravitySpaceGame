using UnityEngine;

public class CollectibleManager : MonoBehaviour
{
	[SerializeField] string collectibleTag;

    public int Collected { get; protected set; }
    public int Total { get; protected set; }

	void Awake()
		{
		Collected = 0;
		for (int i = 0; i < transform.childCount; i++)
		{
			if (transform.GetChild(i).TryGetComponent(out Collectible collectible))
			{
				Total += collectible.Value;
			}
		}
	}

	public void CollectibleCollected(int value)
	{
		Collected += value;
	}
}
