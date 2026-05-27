using UnityEngine;
using System.Collections;

public class PlayerCheck : MonoBehaviour
{
    public AudioClip gunShot;

    public ParticleSystem bloodEffect;

    public Transform playerModel;

    AudioSource audioSource;

    Rigidbody rb;

    bool isDead = false;

    // DEAD STATUS
    public static bool playerDead = false;

    CameraShake cameraShake;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        rb = GetComponent<Rigidbody>();

        // safer camera shake reference
        cameraShake = FindObjectOfType<CameraShake>();
    }

    void Update()
    {
        if(isDead)
            return;

        // RED LIGHT CHECK
        if(!GameManager.canMove)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");

            // ONLY IF PLAYER PRESSES KEY
            if(h != 0 || v != 0)
            {
                Die();
            }
        }
    }

    void Die()
    {
        isDead = true;

        playerDead = true;

        // STOP PLAYER MOVEMENT
        GetComponent<PlayerMovement>().enabled = false;

        // STOP PLAYER
        rb.linearVelocity = Vector3.zero;

        // GUN SOUND
        if(gunShot != null)
        {
            audioSource.PlayOneShot(gunShot);
        }

        // BLOOD EFFECT
        if(bloodEffect != null)
        {
            bloodEffect.Play();
        }

        // CAMERA SHAKE
        if(cameraShake != null)
        {
            StartCoroutine(cameraShake.Shake(0.3f, 0.2f));
        }

        // FALL AFTER 1 SECOND
        Invoke("FallDown", 1f);

        Debug.Log("GAME OVER");
    }

    void FallDown()
    {
        // STOP ALL PHYSICS
        rb.useGravity = false;

        rb.isKinematic = true;

        // ROTATE ONLY MODEL
        if(playerModel != null)
        {
            playerModel.rotation = Quaternion.Euler(0f, 0f, 90f);
        }

        // SHOW GAME OVER
        if(UIManager.instance != null)
        {
            UIManager.instance.ShowGameOver();
        }
    }
}