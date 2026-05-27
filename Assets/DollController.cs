using UnityEngine;

public class DollController : MonoBehaviour
{
    public void LookBack()
    {
        transform.rotation = Quaternion.Euler(-90, 180, 0);
    }

    public void LookFront()
    {
        transform.rotation = Quaternion.Euler(-90, 0, 0);
    }
}