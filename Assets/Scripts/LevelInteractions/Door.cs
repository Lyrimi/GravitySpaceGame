using UnityEngine;

public class Door : Reciver
{
    public override void Activate()
    {
        Debug.Log("Door Open");
    }

    public override void DeActivate()
    {
        Debug.Log("Door Close");
    }
}
