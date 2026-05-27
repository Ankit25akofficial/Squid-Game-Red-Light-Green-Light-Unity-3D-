using UnityEngine;

public class AIPlayer : MonoBehaviour
{
    public float moveSpeed = 2f;

    bool isDead = false;

    void Update()
    {
        if(isDead)
            return;

        // MOVE FORWARD
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

        // RED LIGHT CHECK
        if(!GameManager.canMove)
        {
            if(Random.Range(0, 1000) < 2)
            {
                Die();
            }
        }
    }

    void Die()
    {
        isDead = true;

        // disable collider
        GetComponent<Collider>().enabled = false;

        // fake fall
        transform.rotation = Quaternion.Euler(0, 0, 90);

        Debug.Log(gameObject.name + " DEAD");
    }
}