using UnityEngine;

public class ChickenClass : MonoBehaviour
{
    Rigidbody2D rigidbody;
    SpriteRenderer sprite;
    Animator animator;
    public AudioClip efectoEnemigoMuerte;
    bool visible;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (sprite.isVisible)
        {
            rigidbody.linearVelocity = new Vector2(-10, 0);
            sprite.flipX = false;
        }
    }

    public void gotoEnd()
    {
        GameObject sonido = new GameObject("SonidoEnemigoMuerte");
        DontDestroyOnLoad(sonido);
        sonido.AddComponent<AudioSource>().PlayOneShot(efectoEnemigoMuerte);
        Destroy(gameObject);
    }
}