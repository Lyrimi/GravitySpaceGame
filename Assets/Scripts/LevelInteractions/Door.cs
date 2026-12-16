using UnityEngine;

public class Door : Reciver
{
    SpriteRenderer spRend;
    Collider2D collider2D;
    void Start()
    {
        spRend = GetComponent<SpriteRenderer>();
        collider2D = GetComponent<Collider2D>();
    }
    public override void Activate()
    {
        spRend.color = Color.gray;
        collider2D.enabled = false;
        Debug.Log("Door Open");
    }

    public override void DeActivate()
    {
        spRend.color = Color.white;
        collider2D.enabled = true;

        Debug.Log("Door Close");
    }
}
