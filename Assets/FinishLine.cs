using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // ONLY REAL PLAYER
        if(other.GetComponent<PlayerMovement>() != null)
        {
            if(!PlayerCheck.playerDead)
            {
                Debug.Log("YOU WIN");

                UIManager.instance.ShowWin();

                Time.timeScale = 0f;
            }
        }
    }
}