using UnityEngine;

public abstract class Signal : MonoBehaviour
{
    [SerializeField] Activatable[] objs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void SendSignals(bool active)
    {
        if (active)
        {
            foreach (var item in objs)
            {
                item.Activate();
            }
        }
        else
        {
            foreach (var item in objs)
            {
                item.DeActivate();
            }
        }
    }

    void OnDrawGizmos()
    {
        if (UnityEditor.Selection.activeGameObject == gameObject)
        {
            Gizmos.color = Color.green;
        }
        else
        {
            Gizmos.color = Color.red;
        }

        foreach (var item in objs)
        {
            Gizmos.DrawLine(transform.position, item.transform.position);
        }
    }
}
